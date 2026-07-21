# YAML JSON Converter

A very simple WPF desktop app (.NET 10) for converting between YAML and JSON.

## Features

- Side-by-side YAML and JSON text panes — both editable, with standard cut/copy/paste
- Convert YAML → JSON or JSON → YAML with a single click
- Drag and drop a `.yaml`/`.yml` or `.json` file directly onto the matching pane
- **Open**/**Save** toolbar buttons with an explicit YAML/JSON choice — no guessing based on file extension
- JSON is automatically pretty-printed when loaded
- Status bar reports conversion and file errors inline

> **Note:** YAML and JSON text is plain, unformatted text in this release — there is no syntax highlighting or color coding.

## Requirements

- Windows
- [.NET 10 SDK](https://dotnet.microsoft.com/)
- Visual Studio 2026 (or any editor that supports .NET 10 / WPF)

## Building and running

Open `YAMLJson.slnx` in Visual Studio 2026 and run, or from the command line:

```powershell
dotnet run --project YAMLJson\YAMLJson.csproj
```

## Tech stack

- WPF (`net10.0-windows`)
- [YamlDotNet](https://github.com/aaubry/YamlDotNet) for YAML parsing/serialization
- `System.Text.Json` for JSON parsing/serialization
