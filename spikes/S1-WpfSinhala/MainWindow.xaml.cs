using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Media;

namespace S1WpfSinhala;

public partial class MainWindow : Window
{
    private int _touchCount;

    public MainWindow()
    {
        InitializeComponent();

        for (var index = 1; index <= 16; index++)
        {
            var button = new Button
            {
                Content = index.ToString(CultureInfo.InvariantCulture),
                Width = 48,
                Height = 48,
                MinWidth = 48,
                MinHeight = 48,
                Margin = new Thickness(4),
                FontSize = 16
            };
            AutomationProperties.SetName(button, index.ToString(CultureInfo.InvariantCulture));
            button.Click += TouchTargetButton_Click;
            TouchTargetGrid.Children.Add(button);
        }
    }

    private void Window_Loaded(object sender, RoutedEventArgs e)
    {
        DisplayMeasurements();
        WriteStartupLog();
    }

    private void LanguageSelector_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (!IsInitialized || LanguageSelector.SelectedItem is not ComboBoxItem { Tag: string language })
        {
            return;
        }

        var dictionaryPath = language == "si"
            ? "Resources/Strings.si.xaml"
            : "Resources/Strings.en.xaml";
        var dictionary = new ResourceDictionary
        {
            Source = new Uri(dictionaryPath, UriKind.Relative)
        };
        var dictionaries = Application.Current.Resources.MergedDictionaries;
        dictionaries.Clear();
        dictionaries.Add(dictionary);

        if (IsLoaded)
        {
            DisplayMeasurements();
            DisplayTouchFeedback();
        }
    }

    private void TouchTargetButton_Click(object sender, RoutedEventArgs e)
    {
        _touchCount++;
        DisplayTouchFeedback();
    }

    private void DisplayMeasurements()
    {
        var dpi = VisualTreeHelper.GetDpi(this);
        var width = (int)Math.Round(SystemParameters.PrimaryScreenWidth * dpi.DpiScaleX);
        var height = (int)Math.Round(SystemParameters.PrimaryScreenHeight * dpi.DpiScaleY);
        using var process = Process.GetCurrentProcess();
        var format = (string)FindResource("MetricsFormat");
        MetricsText.Text = string.Format(
            CultureInfo.CurrentUICulture,
            format,
            App.StartupTimer.Elapsed.TotalMilliseconds,
            process.WorkingSet64 / (1024d * 1024d),
            width,
            height,
            dpi.DpiScaleX,
            dpi.DpiScaleY);
    }

    private void DisplayTouchFeedback()
    {
        var format = (string)FindResource("TouchFeedbackFormat");
        TouchFeedbackText.Text = string.Format(CultureInfo.CurrentUICulture, format, _touchCount);
    }

    private void WriteStartupLog()
    {
        var logDirectory = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "POS",
            "S1-WpfSinhala");
        var logPath = Path.Combine(logDirectory, "startup.log");
        var dpi = VisualTreeHelper.GetDpi(this);
        var width = (int)Math.Round(SystemParameters.PrimaryScreenWidth * dpi.DpiScaleX);
        var height = (int)Math.Round(SystemParameters.PrimaryScreenHeight * dpi.DpiScaleY);

        try
        {
            Directory.CreateDirectory(logDirectory);
            using var process = Process.GetCurrentProcess();
            var logEntry = string.Format(
                CultureInfo.InvariantCulture,
                "startup_ms={0:F1};working_set_bytes={1};primary_display_px={2}x{3};scale_x={4:P0};scale_y={5:P0}",
                App.StartupTimer.Elapsed.TotalMilliseconds,
                process.WorkingSet64,
                width,
                height,
                dpi.DpiScaleX,
                dpi.DpiScaleY);
            File.AppendAllText(logPath, logEntry + Environment.NewLine, new UTF8Encoding(false));
            LogText.Text = string.Format(
                CultureInfo.CurrentUICulture,
                (string)FindResource("LogPathFormat"),
                logPath);
        }
        catch (IOException exception)
        {
            ShowLogError(exception);
        }
        catch (UnauthorizedAccessException exception)
        {
            ShowLogError(exception);
        }
    }

    private void ShowLogError(Exception exception)
    {
        LogText.Text = string.Format(
            CultureInfo.CurrentUICulture,
            (string)FindResource("LogFailureFormat"),
            exception.Message);
    }
}
