using System.Text.RegularExpressions;
using System.Xml.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Pos.Architecture.Tests;

public sealed class ArchitectureRulesTests
{
    private static readonly string[] NetworkBannedSymbols =
    [
        "T:System.Net.Http.HttpClient",
        "T:System.Net.WebClient",
        "T:System.Net.Sockets.Socket",
        "T:System.Net.Sockets.TcpClient",
        "T:System.Net.Sockets.TcpListener",
        "T:System.Net.Sockets.UdpClient",
        "T:System.Net.Sockets.NetworkStream",
        "T:System.Net.Sockets.SocketAsyncEventArgs"
    ];

    private static readonly string[] ClockBannedSymbols =
    [
        "P:System.DateTime.Now",
        "P:System.DateTime.UtcNow",
        "P:System.DateTimeOffset.Now",
        "P:System.DateTimeOffset.UtcNow"
    ];

    private static readonly string[] FloatingPointBannedSymbols =
    [
        "T:System.Single",
        "T:System.Double"
    ];

    private static readonly string[] PostedTables =
    [
        "receipts",
        "receipt_lines",
        "stock_movements",
        "sales",
        "sale_lines",
        "returns",
        "return_lines",
        "repayments",
        "customer_ledger",
        "cash_entries",
        "audit_log",
        "price_history"
    ];

    private static readonly Regex PostedTableMutation = CreatePostedTableMutationRegex();

    [Fact]
    public void Domain_has_no_project_references()
    {
        AssertProjectReferences("Pos.Domain");
    }

    [Fact]
    public void Application_references_only_Domain()
    {
        AssertProjectReferences("Pos.Application", "Pos.Domain");
    }

    [Theory]
    [InlineData("Pos.Infrastructure.Sqlite")]
    [InlineData("Pos.Infrastructure.Printing")]
    [InlineData("Pos.Infrastructure.Backup")]
    [InlineData("Pos.Infrastructure.Hardware")]
    public void Infrastructure_projects_reference_only_Application_and_Domain(string projectName)
    {
        AssertProjectReferences(projectName, "Pos.Application", "Pos.Domain");
    }

    [Fact]
    public void Ui_references_only_Application_and_Domain()
    {
        AssertProjectReferences("Pos.UI", "Pos.Application", "Pos.Domain");
    }

    [Fact]
    public void No_project_references_Ui()
    {
        var referencingProjects = LoadProjectReferences()
            .Where(project => project.Value.Contains("Pos.UI", StringComparer.Ordinal))
            .Select(project => project.Key)
            .ToArray();

        Assert.True(
            referencingProjects.Length == 0,
            $"Projects must not reference Pos.UI: {string.Join(", ", referencingProjects)}");
    }

    [Fact]
    public void Sqlite_package_is_referenced_only_by_infrastructure_sqlite()
    {
        var violations = GetProjectFiles()
            .SelectMany(projectFile => GetPackageReferences(projectFile)
                .Where(IsSqlitePackage)
                .Where(_ => Path.GetFileNameWithoutExtension(projectFile) != "Pos.Infrastructure.Sqlite")
                .Select(package => $"{Path.GetFileNameWithoutExtension(projectFile)} references {package}"))
            .ToArray();

        Assert.True(violations.Length == 0, string.Join(Environment.NewLine, violations));
    }

    [Fact]
    public void Banned_api_analyzer_is_enabled_for_all_projects()
    {
        var root = FindRepositoryRoot();
        var buildProps = XDocument.Load(Path.Combine(root, "Directory.Build.props"));
        var hasAnalyzerReference = buildProps.Descendants("PackageReference")
            .Any(reference => (string?)reference.Attribute("Include") == "Microsoft.CodeAnalysis.BannedApiAnalyzers");
        var includesProjectBanList = buildProps.Descendants("AdditionalFiles")
            .Any(file => ((string?)file.Attribute("Include"))?.EndsWith("BannedSymbols.txt", StringComparison.Ordinal) == true);
        var treatsDiagnosticAsError = File.ReadLines(Path.Combine(root, ".editorconfig"))
            .Any(line => line.Trim().Equals("dotnet_diagnostic.RS0030.severity = error", StringComparison.Ordinal));

        Assert.True(
            hasAnalyzerReference && includesProjectBanList && treatsDiagnosticAsError,
            "RS0030 must be enabled as an error with per-project BannedSymbols.txt files.");
    }

    [Fact]
    public void Every_project_bans_network_apis()
    {
        var violations = GetProjectFiles()
            .SelectMany(projectFile => MissingBannedSymbols(projectFile, NetworkBannedSymbols))
            .ToArray();

        Assert.True(
            violations.Length == 0,
            $"Every project must ban network APIs:{Environment.NewLine}{string.Join(Environment.NewLine, violations)}");
    }

    [Theory]
    [InlineData("Pos.Domain")]
    [InlineData("Pos.Application")]
    [InlineData("Pos.UI")]
    public void Clock_apis_are_banned_in_domain_application_and_ui(string projectName)
    {
        AssertProjectBannedSymbols(projectName, ClockBannedSymbols);
    }

    [Theory]
    [InlineData("Pos.Domain")]
    [InlineData("Pos.Application")]
    public void Floating_point_apis_are_banned_in_domain_and_application(string projectName)
    {
        AssertProjectBannedSymbols(projectName, FloatingPointBannedSymbols);
    }

    [Fact]
    public void Domain_and_application_do_not_use_floating_point_types_or_literals()
    {
        var root = FindRepositoryRoot();
        var sourceDirectories = new[]
        {
            Path.Combine(root, "src", "Pos.Domain"),
            Path.Combine(root, "src", "Pos.Application")
        };
        var violations = sourceDirectories
            .SelectMany(directory => Directory.EnumerateFiles(directory, "*.cs", SearchOption.AllDirectories))
            .Where(path => !IsBuildOutputPath(root, path))
            .SelectMany(path => FindFloatingPointUsages(root, path))
            .ToArray();

        Assert.True(
            violations.Length == 0,
            $"Floating-point types and literals are banned in Domain and Application:{Environment.NewLine}{string.Join(Environment.NewLine, violations)}");
    }

    [Fact]
    public void Posted_table_mutations_are_limited_to_allowlisted_migration_files()
    {
        var root = FindRepositoryRoot();
        var allowlistedPaths = ReadPostedTableSqlAllowList(root)
            .Select(entry => entry.Path)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        var violations = FindPostedTableMutations(root)
            .Where(mutation => !allowlistedPaths.Contains(mutation.Path))
            .Select(mutation => $"{mutation.Path}: {mutation.Text.Trim()}")
            .ToArray();

        Assert.True(
            violations.Length == 0,
            $"Posted-table UPDATE/DELETE SQL is only allowed in approved migration trigger files:{Environment.NewLine}{string.Join(Environment.NewLine, violations)}");
    }

    [Fact]
    public void Posted_table_sql_allowlist_contains_only_existing_migration_trigger_files()
    {
        var root = FindRepositoryRoot();
        var entries = ReadPostedTableSqlAllowList(root);
        var sourcePaths = GetProductionSourceFiles(root)
            .Select(path => Path.GetRelativePath(root, path).Replace('\\', '/'))
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        foreach (var entry in entries)
        {
            var fullPath = Path.GetFullPath(Path.Combine(root, entry.Path.Replace('/', Path.DirectorySeparatorChar)));
            var relativePath = Path.GetRelativePath(root, fullPath).Replace('\\', '/');

            Assert.True(
                !Path.IsPathRooted(entry.Path) && relativePath.StartsWith("src/", StringComparison.OrdinalIgnoreCase),
                $"Allow-list path must be repository-relative under src/: {entry.Path}");
            Assert.True(
                relativePath.Contains("/Migrations/", StringComparison.OrdinalIgnoreCase),
                $"Allow-list path must be within a Migrations directory: {entry.Path}");
            Assert.False(string.IsNullOrWhiteSpace(entry.Reason), $"Allow-list entry needs a reason: {entry.Path}");
            Assert.True(File.Exists(fullPath), $"Allow-listed migration file does not exist: {entry.Path}");
            Assert.Contains(relativePath, sourcePaths);
            Assert.NotEmpty(FindPostedTableMutations(fullPath, relativePath));
        }
    }

    private static void AssertProjectReferences(string projectName, params string[] expectedReferences)
    {
        var actualReferences = LoadProjectReferences()[projectName];

        Assert.Equal(
            expectedReferences.OrderBy(reference => reference, StringComparer.Ordinal),
            actualReferences.OrderBy(reference => reference, StringComparer.Ordinal));
    }

    private static void AssertProjectBannedSymbols(string projectName, string[] expectedSymbols)
    {
        var projectFile = GetProjectFiles()
            .Single(path => Path.GetFileNameWithoutExtension(path) == projectName);
        var missingSymbols = MissingBannedSymbols(projectFile, expectedSymbols).ToArray();

        Assert.True(
            missingSymbols.Length == 0,
            $"{projectName} is missing banned symbols: {string.Join(", ", missingSymbols)}");
    }

    private static IEnumerable<string> MissingBannedSymbols(string projectFile, IEnumerable<string> expectedSymbols)
    {
        var bannedSymbolsPath = Path.Combine(Path.GetDirectoryName(projectFile)!, "BannedSymbols.txt");
        var actualSymbols = File.Exists(bannedSymbolsPath)
            ? File.ReadLines(bannedSymbolsPath)
                .Where(line => !string.IsNullOrWhiteSpace(line))
                .Select(line => line.Split(';', 2)[0].Trim())
                .ToHashSet(StringComparer.Ordinal)
            : new HashSet<string>(StringComparer.Ordinal);

        return expectedSymbols
            .Where(symbol => !actualSymbols.Contains(symbol))
            .Select(symbol => $"{Path.GetFileNameWithoutExtension(projectFile)}: {symbol}");
    }

    private static Dictionary<string, string[]> LoadProjectReferences()
    {
        return GetProjectFiles().ToDictionary(
            projectFile => Path.GetFileNameWithoutExtension(projectFile),
            projectFile =>
            {
                var projectDirectory = Path.GetDirectoryName(projectFile)!;
                return XDocument.Load(projectFile)
                    .Descendants("ProjectReference")
                    .Select(reference => (string?)reference.Attribute("Include"))
                    .Where(include => !string.IsNullOrWhiteSpace(include))
                    .Select(include => Path.GetFileNameWithoutExtension(Path.GetFullPath(Path.Combine(projectDirectory, include!)))!)
                    .ToArray();
            },
            StringComparer.Ordinal);
    }

    private static string[] GetPackageReferences(string projectFile)
    {
        return XDocument.Load(projectFile)
            .Descendants("PackageReference")
            .Select(reference => (string?)reference.Attribute("Include") ?? (string?)reference.Attribute("Update"))
            .Where(include => !string.IsNullOrWhiteSpace(include))
            .Select(include => include!)
            .ToArray();
    }

    private static string[] FindFloatingPointUsages(string root, string path)
    {
        var syntaxTree = CSharpSyntaxTree.ParseText(File.ReadAllText(path), path: path);
        var violations = new List<string>();
        foreach (var node in syntaxTree.GetRoot().DescendantNodesAndSelf())
        {
            var line = node.GetLocation().GetLineSpan().StartLinePosition.Line + 1;
            var relativePath = Path.GetRelativePath(root, path).Replace('\\', '/');

            if (node is PredefinedTypeSyntax predefinedType
                && (predefinedType.Keyword.IsKind(SyntaxKind.FloatKeyword)
                    || predefinedType.Keyword.IsKind(SyntaxKind.DoubleKeyword)))
            {
                violations.Add($"{relativePath}:{line}: {predefinedType.Keyword.ValueText} type");
            }

            if (node is LiteralExpressionSyntax literal
                && literal.IsKind(SyntaxKind.NumericLiteralExpression)
                && literal.Token.Value is float or double)
            {
                violations.Add($"{relativePath}:{line}: floating-point literal");
            }
        }

        return violations.ToArray();
    }

    private static bool IsSqlitePackage(string packageName)
    {
        return packageName.Equals("Microsoft.Data.Sqlite", StringComparison.OrdinalIgnoreCase)
            || packageName.StartsWith("Microsoft.Data.Sqlite.", StringComparison.OrdinalIgnoreCase)
            || packageName.Equals("Microsoft.EntityFrameworkCore.Sqlite", StringComparison.OrdinalIgnoreCase)
            || packageName.StartsWith("Microsoft.EntityFrameworkCore.Sqlite.", StringComparison.OrdinalIgnoreCase)
            || packageName.StartsWith("SQLitePCLRaw.", StringComparison.OrdinalIgnoreCase);
    }

    private static string[] GetProjectFiles()
    {
        var root = FindRepositoryRoot();
        return Directory.EnumerateFiles(root, "*.csproj", SearchOption.AllDirectories)
            .Where(projectFile => !IsBuildOutputPath(root, projectFile))
            .ToArray();
    }

    private static bool IsBuildOutputPath(string root, string path)
    {
        return Path.GetRelativePath(root, path)
            .Split(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar)
            .Any(segment => segment.Equals("bin", StringComparison.OrdinalIgnoreCase)
                || segment.Equals("obj", StringComparison.OrdinalIgnoreCase));
    }

    private static IEnumerable<string> GetProductionSourceFiles(string root)
    {
        var sourceRoot = Path.Combine(root, "src");
        return Directory.EnumerateFiles(sourceRoot, "*", SearchOption.AllDirectories)
            .Where(path => !IsBuildOutputPath(root, path))
            .Where(path => Path.GetExtension(path).Equals(".cs", StringComparison.OrdinalIgnoreCase)
                || Path.GetExtension(path).Equals(".sql", StringComparison.OrdinalIgnoreCase));
    }

    private static SourceMutation[] FindPostedTableMutations(string root)
    {
        return GetProductionSourceFiles(root)
            .SelectMany(path => FindPostedTableMutations(
                path,
                Path.GetRelativePath(root, path).Replace('\\', '/')))
            .ToArray();
    }

    private static SourceMutation[] FindPostedTableMutations(string path, string relativePath)
    {
        return PostedTableMutation.Matches(File.ReadAllText(path))
            .Select(match => new SourceMutation(relativePath, match.Value))
            .ToArray();
    }

    private static AllowListEntry[] ReadPostedTableSqlAllowList(string root)
    {
        var allowListPath = Path.Combine(root, "tests", "Pos.Architecture.Tests", "PostedTableSqlAllowList.txt");
        var entries = new List<AllowListEntry>();
        var lineNumber = 0;

        foreach (var line in File.ReadLines(allowListPath))
        {
            lineNumber++;
            var trimmedLine = line.Trim();
            if (trimmedLine.Length == 0 || trimmedLine.StartsWith("#", StringComparison.Ordinal))
            {
                continue;
            }

            var fields = trimmedLine.Split('|', 2, StringSplitOptions.TrimEntries);
            if (fields.Length != 2 || fields.Any(string.IsNullOrWhiteSpace))
            {
                throw new InvalidDataException(
                    $"Allow-list line {lineNumber} must contain a migration path and reason separated by '|'.");
            }

            entries.Add(new AllowListEntry(fields[0].Replace('\\', '/'), fields[1]));
        }

        return entries.ToArray();
    }

    private static Regex CreatePostedTableMutationRegex()
    {
        var tableNames = string.Join("|", PostedTables.Select(Regex.Escape));
        var pattern = $"""
            \b(?:UPDATE(?:\s+OR\s+\w+)?\s+(?:ON\s+)?|DELETE\s+(?:FROM\s+|ON\s+)?)
            ["`\[]?(?:["`\[]?\w+["`\]]?\.)?(?<table>{tableNames})(?!\w)
            """;

        return new Regex(
            pattern,
            RegexOptions.IgnoreCase | RegexOptions.IgnorePatternWhitespace | RegexOptions.CultureInvariant);
    }

    private static string FindRepositoryRoot()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory is not null)
        {
            if (File.Exists(Path.Combine(directory.FullName, "Pos.sln")))
            {
                return directory.FullName;
            }

            directory = directory.Parent;
        }

        throw new DirectoryNotFoundException("Could not locate Pos.sln from the architecture test output directory.");
    }

    private sealed record AllowListEntry(string Path, string Reason);

    private sealed record SourceMutation(string Path, string Text);
}
