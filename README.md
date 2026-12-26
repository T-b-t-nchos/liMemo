# liMemo

> A one **li**ner, **li**ghtweight, **li**ttle memo app for Windows 11.

[English](/README.md) | [日本語](/README.ja.md)

## Overview

liMemo is a lightweight desktop memo application for Windows 11.

Designed to be simple and unobtrusive, liMemo provides a convenient way to create and manage quick notes directly on your desktop.

## Features

- Customizable fonts and colors
- Light and dark UI themes
- Configurable global keyboard shortcuts
- System tray integration with quick access to the memo window and settings
- Automatic startup with Windows
- Multi-monitor support
- Configurable window layout
- Customizable text input behavior
- Persistent application settings

## Screenshots

| Light | Dark |
| --- | --- |
| ![Main Window (Light)](./docs/assets/main-light.png) | ![Main Window (Dark)](./docs/assets/main-dark.png) |

## Requirements

- Windows 11 22H2 or later
- .Net 10 Runtime

## Installation

### Download

1. Go to the [Releases](../../releases) page.
2. Download the latest release.
3. Extract the archive to your preferred location.
4. Run `liMemo.exe`.

### Build from Source

1. Clone the repository.

    ```bash
    git clone https://github.com/T-b-t-nchos/liMemo.git
    ```

2. Open `liMemo.slnx` in Visual Studio.
3. Restore NuGet packages.
4. Build the solution.
5. Run the application.

## Usage

### Basic Operations

1. Launch liMemo.
2. Enter your notes in the memo window.
3. Press `Enter` to copy the text to the clipboard.
4. Press `Esc` to close the window. The next memo opens with your saved default text.

### Keyboard Shortcuts

| Action | Shortcut |
| --- | --- |
| Open memo window | `Ctrl + Shift + Space` |
| Close memo window | `Esc` |
| Copy text | `Enter` |
| Set the current memo as default text | `Ctrl + S` |
| Save the current memo as a file | `Ctrl + Shift + S` |

## Settings

### Appearance

| Name | Description |
| --- | --- |
| `Font` | Change the font family of the memo text |
| `Font size` | Change the font size of the memo text |
| `Background` | Change the background color of the memo window |
| `Foreground` | Change the foreground color of the memo text |
| `UI theme` | Change the UI theme of the Settings window and its controls |

### Layout

| Name | Description |
| --- | --- |
| `Margin X` | Set the horizontal margin of the memo window |
| `Margin Y` | Set the vertical margin of the memo window |
| `Default width` | Set the default width of the memo window |
| `Title bar` | Show or hide the title bar of the memo window |
| `Start position` | Set the initial position of the memo window |
| `Display` | Select the display on which the memo window appears |

### Behavior

| Name | Description |
| --- | --- |
| `Message display` | Select how messages are displayed (Dialog, Notification, or title bar) |
| `Right-to-left text` | Use right-to-left paragraph direction for memo text, for example when writing in Arabic or Hebrew. |
| `Multi-line paste` | Select how line breaks are handled when pasting multi-line text (Remove line breaks, Keep first line only, or Replace line breaks with spaces) |
| `Shortcut key` | Click the field and press a key combination to change the global shortcut for opening the memo window |
| `Default text` | Edit the text shown when opening a memo. Clear the field and click `Apply` to start with a blank memo |
| `Automatically save memo as default text` | Save edits, including clearing the memo, after 0.5 seconds of inactivity or on close. Off by default |

### Startup

| Name | Description |
| --- | --- |
| `Enable startup` | Enable or disable automatic startup with Windows |
| `Executable path` | Specify the executable path or browse for an executable file |
| `Status` | Display the current startup registration status |

## Configuration

liMemo stores application settings in a JSON file.

The configuration file is created and managed automatically by the application. You can also edit it manually if needed.

> [!NOTE]
> Configuration file: `%AppData%\liMemo\settings.json`

The default text is stored separately in `%AppData%\liMemo\default.txt` as UTF-8.

### Default Configuration

```json
{
    "Appearance": {
        "FontFamily": "Yu Gothic UI",
        "FontSize": 11,
        "Theme": "Light",
        "BackgroundColor": "#FFFFFF",
        "ForegroundColor": "#000000"
    },
    "Display": {
        "MarginX": 16,
        "MarginY": 16,
        "DefaultWidth": 535,
        "HideTitleBar": false,
        "StartPosition": "BottomLeft",
        "DisplayDeviceName": "",
        "MessageDisplayMode": "WindowsNotification"
    },
    "Input": {
        "RightToLeftText": false,
        "MultilinePasteMode": "ReplaceLineBreaksWithSpaces",
        "AutoSaveDefaultText": false
    },
    "Hotkey": {
        "Key": 32,
        "Modifiers": "Control, Shift"
    },
    "Startup": {
        "Enabled": false,
        "ExecutablePath": "<current executable path>"
    }
}
```

## Development

### Technologies

- C#
- .NET
- Windows Forms
- Win32 API

### Project Structure

```text
liMemo/
│
├── liMemo.slnx         # Solution file
│
└── liMemo/
    ├── AppColors.cs    # Application-wide color definitions
    ├── AppContext.cs   # Application context and shared state
    ├── liMemo.csproj   # Project file
    ├── Program.cs      # Application entry point
    │
    ├── Controls/       # Custom UI controls
    ├── Forms/          # Application windows and dialogs
    ├── Models/         # Data models and application settings
    │   └── Settings/   # Settings models
    │
    ├── Native/         # Native Windows API declarations
    └── Services/       # Application services and business logic
```

### Build

The project can be built using Visual Studio or the .NET CLI.

```bash
dotnet restore
dotnet build
```

## About AI Usage

This project was created with the full support of AI.

## License

This project is licensed under the [MIT License](LICENSE).

