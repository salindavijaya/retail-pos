# S-1 WPF Sinhala spike

This standalone .NET 10 WPF app is intentionally not included in `Pos.sln` or CI.
It compares the bundled Noto Sans Sinhala font with Windows Nirmala UI, provides
Sinhala keyboard input and 48 px touch targets, and records startup diagnostics.

From the repository root, build and run it with:

```powershell
dotnet run --project spikes\S1-WpfSinhala\S1-WpfSinhala.csproj
```

The app appends startup time, working-set memory, primary-display resolution and
scaling to `%LOCALAPPDATA%\POS\S1-WpfSinhala\startup.log`. It does not record
typed text. For the shop-laptop protocol and measurements, see
[`docs/spikes/S-1.md`](../../docs/spikes/S-1.md).

Before recording a pass, use the shop laptop to test both Sinhala keyboards,
check the conjuncts at all displayed sizes in both fonts, and physically tap
the target grid.
