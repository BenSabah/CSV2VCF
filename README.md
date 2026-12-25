<p align="center">
  <img src="Assets/app.png" alt="CSV2VCF Icon" width="256" height="256" />
</p>

<h1 align="center">CSV2VCF</h1>

<p align="center">
  A lightweight Windows desktop utility (WinForms, .NET Framework 4.8) for converting CSV contact lists into <strong>vCard 3.0 (<code>.vcf</code>)</strong> files—either merged into a single file or exported as one <code>.vcf</code> per contact.
</p>

## Features

- **Load CSV files or paste from clipboard** — Open any `.csv` file or launch the app with CSV data on your clipboard to trigger an auto-import prompt.
- **Automatic encoding detection** — Handles UTF-8 (with or without BOM), UTF-16 LE/BE, and falls back to **Windows-1255** for legacy Hebrew ANSI CSV files.
- **RFC-style CSV parsing** — Correctly parses quoted fields, escaped quotes (`""`), CRLF/LF line endings, and skips empty rows.
- **Interactive column mapping** — Pick which columns represent **Name** and **Phone Number** (automatically swaps if you select the same column in both dropdowns) with a live preview grid.
- **Header row support** — Uses the first row as column labels and lets you toggle **Ignore First Line** before exporting.
- **Flexible export modes**
  - **Merged VCF** (default): combines all contacts into a single `.vcf` file.
  - **Individual VCFs**: creates one `<Name>.vcf` file per contact in a folder, sanitizing invalid filename characters and auto-numbering duplicate names (`_2`, `_3`, ...).
- **Standards-compliant vCard 3.0 output** — Escapes special characters (`\`, `;`, `,`, newlines) and sanitizes phone numbers.
- **Smart output paths** — Saves alongside the source CSV automatically, or prompts with a Save/Folder dialog when importing from the clipboard.

## Requirements

- **OS:** Windows
- **Runtime:** [.NET Framework 4.8](https://dotnet.microsoft.com/download/dotnet-framework/net48) (pre-installed on modern Windows 10/11)

## Download & Run

1. Go to the [Releases](https://github.com/BenSabah/CSV2VCF/releases) page and download the latest `CSV2VCF.exe`.
2. Run `CSV2VCF.exe`.

## Usage

1. Launch `CSV2VCF.exe`.
   - If tabular CSV data is already in your clipboard, you will be asked whether to import it automatically.
   - Otherwise, click **Load CSV file** and select a `.csv` file.
2. Select the columns for **full name** and **phone number**.
3. Check **Ignore First Line** if the first row contains headers.
4. Keep **Merge to a single VCard** checked to produce one `.vcf` file, or uncheck it to generate one `.vcf` file per contact.
5. Check the live preview table, then click **Create VCF File(s)**.
6. Use **Clear** at any time to reset the form.

## Building from Source

### Visual Studio

1. Open `CSV2VCF.sln` in Visual Studio (2017 or newer with the **.NET desktop development** workload).
2. Set the configuration to **Release** and platform to **Any CPU**.
3. Build the solution (`Ctrl+Shift+B`). The executable is written to `CSV2VCF\bin\Release\CSV2VCF.exe`.

### Command Line (MSBuild)

```powershell
msbuild CSV2VCF.sln /p:Configuration=Release /p:Platform="Any CPU"
```

## Releases (CI/CD)

This repository uses GitHub Actions ([`.github/workflows/release.yml`](.github/workflows/release.yml)):

- Triggering the workflow manually via **workflow_dispatch** builds `CSV2VCF.exe` in **Release** mode and uploads it as a workflow artifact.
- Pushing an annotated version tag matching `v*` (for example `v1.0.0`) automatically builds `CSV2VCF.exe` and publishes a GitHub Release with generated release notes:

```powershell
git tag -a v1.0.0 -m "v1.0.0: Initial release"
git push github v1.0.0
```

## License

Licensed under the [MIT License](LICENSE).
