# liMemo

> A one **li**ner, **li**ghtweight, **li**ttle memo app for Windows 11.

[English](/README.md) | [日本語](/README.ja.md)

## 概要

liMemo は、Windows 11 向けの軽量なデスクトップメモアプリケーションです。

シンプルで邪魔にならない設計を目指し、デスクトップ上で手軽にメモを作成・管理可能です。

## 機能

- フォントや文字色・背景色のカスタマイズ
- ライト・ダークの UI テーマ
- グローバルキーボードショートカットのカスタマイズ
- メモウィンドウ、設定へのアクセスが可能なシステムトレイ統合機能
- Windows 起動時の自動起動
- マルチモニター対応
- ウィンドウレイアウトのカスタマイズ
- テキスト入力動作のカスタマイズ
- アプリケーション設定の永続化

## スクリーンショット

| Light | Dark |
| --- | --- |
| ![Main Window (Light)](./docs/assets/main-light.png) | ![Main Window (Dark)](./docs/assets/main-dark.png) |

## 動作要件

- Windows 11 22H2 以降
- .Net 10 Runtime

## インストール

### ダウンロード

1. [Releases](../../releases) ページにアクセスします。
2. 最新のリリースをダウンロードします。
3. アーカイブを任意の場所に展開します。
4. `liMemo.exe` を実行します。

### ソースコードからビルド

1. リポジトリをクローンします。

    ```bash
    git clone https://github.com/T-b-t-nchos/liMemo.git
    ```

2. Visual Studio で `liMemo.slnx` を開きます。
3. NuGet パッケージを復元します。
4. ソリューションをビルドします。
5. アプリケーションを実行します。

## 使い方

### 基本操作

1. liMemo を起動します。
2. メモウィンドウにテキストを入力します。
3. `Enter` キーを押すと、テキストがクリップボードにコピーされます。
4. `Esc` キーで閉じます。次に開くと、保存したデフォルトテキストが表示されます。

### キーボードショートカット

| 操作 | ショートカット |
| --- | --- |
| メモウィンドウを開く | `Ctrl + Shift + Space` |
| メモウィンドウを閉じる | `Esc` |
| テキストをコピー | `Enter` |
| 現在のメモをデフォルトテキストに設定 | `Ctrl + S` |
| 現在のメモに名前を付けて保存 | `Ctrl + Shift + S` |

## 設定

### 外観

| 項目 | 説明 |
| --- | --- |
| `Font` | メモのフォントを変更します |
| `Font size` | メモのフォントサイズを変更します |
| `Background` | メモウィンドウの背景色を変更します |
| `Foreground` | メモの文字色を変更します |
| `UI theme` | 設定ウィンドウおよびそのコントロールのUIテーマを変更します |

### レイアウト

| 項目 | 説明 |
| --- | --- |
| `Margin X` | メモウィンドウの左右方向の余白を設定します |
| `Margin Y` | メモウィンドウの上下方向の余白を設定します |
| `Default width` | メモウィンドウの初期幅を設定します |
| `Title bar` | メモウィンドウのタイトルバーの表示・非表示を切り替えます |
| `Start position` | メモウィンドウの初期表示位置を設定します |
| `Display` | メモウィンドウを表示するディスプレイを選択します |

### 動作

| 項目 | 説明 |
| --- | --- |
| `Message display` | メッセージの表示方法を選択します（ダイアログ、通知、タイトルバー） |
| `Right-to-left text` | メモの書字方向を右から左にします（アラビア語やヘブライ語など）。 |
| `Multi-line paste` | 他のアプリケーションから複数行のテキストを貼り付ける際の改行処理を選択します（改行を削除、先頭行のみ保持、改行をスペースに置換） |
| `Shortcut key` | テキストボックスをクリックしてキーの組み合わせを入力し、メモウィンドウを開くためのグローバルショートカットを変更します |
| `Default text` | メモを開いたときの本文を編集します。空欄で `Apply` を押すと解除できます |
| `Automatically save memo as default text` | 入力が止まってから0.5秒後、または閉じるときに、空欄も含めて変更を保存します。初期状態はオフです |

### スタートアップ

| 項目 | 説明 |
| --- | --- |
| `Enable startup` | Windows 起動時の自動起動を有効・無効にします |
| `Executable path` | 起動する実行ファイルのパスを指定するか、ファイルを参照して選択します |
| `Status` | スタートアップへの登録状態を表示します |

## 設定ファイル

liMemo は、アプリケーションの設定を JSON ファイルに保存します。

設定ファイルはアプリケーションによって自動的に作成・管理されます。また、必要に応じて手動で編集することも可能です。

> [!NOTE]
> 設定ファイルの保存先: `%AppData%\liMemo\settings.json`

デフォルトテキストの本文は `%AppData%\liMemo\default.txt` に UTF-8 で保存されます。

### デフォルト設定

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

## 開発

### 使用技術

- C#
- .NET
- Windows Forms
- Win32 API

### プロジェクト構成

```text
liMemo/
│
├── liMemo.slnx         # ソリューションファイル
│
└── liMemo/
    ├── AppColors.cs    # アプリケーション共通の色定義
    ├── AppContext.cs   # アプリケーションコンテキストと共有状態
    ├── liMemo.csproj   # プロジェクトファイル
    ├── Program.cs      # アプリケーションのエントリーポイント
    │
    ├── Controls/       # カスタム UI コントロール
    ├── Forms/          # アプリケーションのウィンドウとダイアログ
    ├── Models/         # データモデルとアプリケーション設定
    │   └── Settings/   # 設定モデル
    │
    ├── Native/         # Windows ネイティブ API の宣言
    └── Services/       # アプリケーションのサービスとビジネスロジック
```

### ビルド

Visual Studio または .NET CLI を使用してビルド可能です。

```bash
dotnet restore
dotnet build
```

## AI使用について

本プロジェクトは、AIの全面的支援によって作成されています。

## ライセンス

このプロジェクトは [MIT License](LICENSE) の下で公開されています。

