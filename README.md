# SwAddinReference

A minimal, working SOLIDWORKS COM add-in written in C# / .NET Framework 4.8. It demonstrates the full add-in lifecycle, a WPF task pane embedded in the SolidWorks task pane, dimension automation, and Pack and Go — using a generic parametric box example so the add-in patterns are the focus, not any specific product.

## What it does

Open a sample part (`Box.SLDPRT` — a single extruded rectangle with three named dimensions). Enter length, width, and height in millimetres in the task pane, click **Resize**, and the add-in:

1. Captures the current dimension values.
2. Applies the new values via `Dimension.SetSystemValue3`.
3. Forces a rebuild.
4. (Optional) Runs Pack and Go to a configured output folder, with a dimension-derived suffix.
5. Restores the template part to its original dimensions.

## What it demonstrates

- `ISwAddin` lifecycle: `ConnectToSW`, `DisconnectFromSW`, `SetAddinCallbackInfo2`
- COM registration via `[ComRegisterFunction]` / `[ComUnregisterFunction]` writing to `HKLM` and `HKCU\SOFTWARE\SolidWorks\AddIns`
- `[ComVisible]`, `[Guid]`, `[ProgId]` attributes on the add-in class
- A WPF task pane hosted in the WinForms-based SolidWorks task pane via `ElementHost`
- The `ElementHost` keyboard-forwarding workaround (otherwise hosted `TextBox` controls don't receive Backspace, Delete, digits, etc.)
- A per-user-writable task-pane icon (avoids `%ProgramFiles%` permission issues)
- `Dimension.GetSystemValue3` / `SetSystemValue3` with `swInConfigurationOpts_e`
- `ModelDoc2.ForceRebuild3` after dimension changes
- `Extension.GetPackAndGo`, `SetSaveToName`, `AddSuffix`, `SavePackAndGo`
- Restoring template dimensions after Pack and Go so the source part stays clean
- Config-driven paths via the standard .NET Framework `App.config` / `ConfigurationManager`

## Prerequisites

- Windows 10 or 11
- SOLIDWORKS 2024 (works with adjacent versions; Interop assemblies pinned to 32.1.0)
- Visual Studio 2022 with the .NET Framework 4.8 targeting pack
- Administrator PowerShell for COM registration

## Build

```
msbuild SwAddinReference.sln /p:Configuration=Debug
```

Output: `SwAddinReference\bin\Debug\SwAddinReference.dll`. NuGet restores the SolidWorks Interop packages on first build.

## Configure paths (optional)

By default the add-in auto-detects:

- **TemplatePath** = `<repo-root>\samples\Box.SLDPRT`
- **OutputPath**   = `<repo-root>\out\`

…where `<repo-root>` is the nearest ancestor of the DLL that contains a `samples` folder. Drop your `Box.SLDPRT` into the repo's `samples\` folder and nothing else needs configuring.

To override, edit `SwAddinReference\bin\Debug\SwAddinReference.dll.config` (MSBuild copies `App.config` there on build):

```xml
<appSettings>
  <add key="TemplatePath" value="C:\path\to\Box.SLDPRT"/>
  <add key="OutputPath"   value="C:\path\to\output"/>
</appSettings>
```

Environment variables are expanded — e.g. `%USERPROFILE%\Documents\Box.SLDPRT`.

## Create the sample part

See [samples/README.md](samples/README.md). Short version: in SOLIDWORKS, create a part with one rectangular sketch (dimensions named `D1`, `D2`) extruded to depth `D3`. Save as `Box.SLDPRT`.

## Register

Run from an administrator PowerShell:

```
.\register.ps1
```

The script unregisters any previous version, cleans up registry entries, and re-registers the freshly built DLL with `RegAsm /codebase`.

## Run

1. Launch SOLIDWORKS.
2. **Tools → Add-Ins** — tick **SwAddinReference**.
3. The task pane appears on the right with a **B** icon.
4. Open `Box.SLDPRT`, enter dimensions, click **Resize**.

## Screenshot

![Box Resizer task pane in SOLIDWORKS](docs/screenshots/Add-in%20Screenshot.png)

## Project layout

```
SwAddinReference/
├── SwAddinReference.sln
├── register.ps1                         COM registration helper (paths derived from $PSScriptRoot)
├── register.bat                         One-line wrapper
├── samples/
│   └── README.md                        How to create Box.SLDPRT
├── docs/screenshots/                    README screenshots live here
└── SwAddinReference/
    ├── BoxAddIn.cs                      ISwAddin entry point + COM registration + task pane
    ├── BoxResizerService.cs             Dimension manipulation + Pack and Go
    ├── Config.cs                        Reads App.config appSettings
    ├── TaskPaneControl.xaml(.cs)        WPF task pane UI
    ├── App.config                       Path settings (becomes SwAddinReference.dll.config after build)
    └── Properties/AssemblyInfo.cs
```

## License

MIT — see [LICENSE](LICENSE).
