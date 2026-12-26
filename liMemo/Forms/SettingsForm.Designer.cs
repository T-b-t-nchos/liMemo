namespace liMemo.Forms
{
    partial class SettingsForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            rootLayout = new TableLayoutPanel();
            contentLayout = new TableLayoutPanel();
            appearanceGroupBox = new GroupBox();
            appearanceLayout = new TableLayoutPanel();
            fontLabel = new Label();
            fontButton = new Button();
            fontSizeLabel = new Label();
            fontSizeNumeric = new NumericUpDown();
            backgroundColorLabel = new Label();
            backgroundColorButton = new Button();
            foregroundColorLabel = new Label();
            foregroundColorButton = new Button();
            themeLabel = new Label();
            themeComboBox = new ComboBox();
            layoutGroupBox = new GroupBox();
            layoutTable = new TableLayoutPanel();
            marginXLabel = new Label();
            marginXNumeric = new NumericUpDown();
            marginYLabel = new Label();
            marginYNumeric = new NumericUpDown();
            defaultWidthLabel = new Label();
            defaultWidthNumeric = new NumericUpDown();
            hideTitleBarLabel = new Label();
            hideTitleBarCheckBox = new CheckBox();
            startPositionLabel = new Label();
            startPositionComboBox = new ComboBox();
            displayLabel = new Label();
            displayComboBox = new ComboBox();
            behaviorGroupBox = new GroupBox();
            behaviorTable = new TableLayoutPanel();
            messageDisplayLabel = new Label();
            messagePanel = new FlowLayoutPanel();
            messageDialogCheckBox = new CheckBox();
            messageNotificationCheckBox = new CheckBox();
            messageTitleBarCheckBox = new CheckBox();
            multilinePasteModeLabel = new Label();
            multilinePasteModeComboBox = new ComboBox();
            defaultTextLabel = new Label();
            defaultTextBox = new liMemo.Controls.CustomTextBox();
            autoSaveDefaultCheckBox = new CheckBox();
            hotkeyLabel = new Label();
            rightToLeftCheckBox = new CheckBox();
            hotkeyTextBox = new TextBox();
            startupGroupBox = new GroupBox();
            startupTable = new TableLayoutPanel();
            startupEnabledCheckBox = new CheckBox();
            startupPathLabel = new Label();
            startupPathTextBox = new TextBox();
            startupBrowseButton = new Button();
            startupStatusLabel = new Label();
            buttonPanel = new FlowLayoutPanel();
            cancelButton = new Button();
            applyButton = new Button();
            okButton = new Button();
            rootLayout.SuspendLayout();
            contentLayout.SuspendLayout();
            appearanceGroupBox.SuspendLayout();
            appearanceLayout.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)fontSizeNumeric).BeginInit();
            layoutGroupBox.SuspendLayout();
            layoutTable.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)marginXNumeric).BeginInit();
            ((System.ComponentModel.ISupportInitialize)marginYNumeric).BeginInit();
            ((System.ComponentModel.ISupportInitialize)defaultWidthNumeric).BeginInit();
            behaviorGroupBox.SuspendLayout();
            behaviorTable.SuspendLayout();
            messagePanel.SuspendLayout();
            startupGroupBox.SuspendLayout();
            startupTable.SuspendLayout();
            buttonPanel.SuspendLayout();
            SuspendLayout();
            // 
            // rootLayout
            // 
            rootLayout.ColumnCount = 1;
            rootLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            rootLayout.Controls.Add(contentLayout, 0, 0);
            rootLayout.Controls.Add(buttonPanel, 0, 1);
            rootLayout.Dock = DockStyle.Fill;
            rootLayout.Location = new Point(0, 0);
            rootLayout.Margin = new Padding(0);
            rootLayout.Name = "rootLayout";
            rootLayout.RowCount = 2;
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            rootLayout.Size = new Size(560, 752);
            rootLayout.TabIndex = 0;
            // 
            // contentLayout
            // 
            contentLayout.AutoScroll = true;
            contentLayout.ColumnCount = 1;
            contentLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            contentLayout.Controls.Add(appearanceGroupBox, 0, 0);
            contentLayout.Controls.Add(layoutGroupBox, 0, 1);
            contentLayout.Controls.Add(behaviorGroupBox, 0, 2);
            contentLayout.Controls.Add(startupGroupBox, 0, 3);
            contentLayout.Dock = DockStyle.Fill;
            contentLayout.Location = new Point(0, 0);
            contentLayout.Margin = new Padding(0);
            contentLayout.Name = "contentLayout";
            contentLayout.Padding = new Padding(6);
            contentLayout.RowCount = 4;
            contentLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 178F));
            contentLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 206F));
            contentLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 228F));
            contentLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 136F));
            contentLayout.Size = new Size(560, 696);
            contentLayout.TabIndex = 0;
            // 
            // appearanceGroupBox
            // 
            appearanceGroupBox.Controls.Add(appearanceLayout);
            appearanceGroupBox.Dock = DockStyle.Fill;
            appearanceGroupBox.Location = new Point(8, 8);
            appearanceGroupBox.Margin = new Padding(2, 2, 2, 4);
            appearanceGroupBox.Name = "appearanceGroupBox";
            appearanceGroupBox.Padding = new Padding(8);
            appearanceGroupBox.Size = new Size(544, 172);
            appearanceGroupBox.TabIndex = 0;
            appearanceGroupBox.TabStop = false;
            appearanceGroupBox.Text = "Appearance";
            // 
            // appearanceLayout
            // 
            appearanceLayout.ColumnCount = 2;
            appearanceLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130F));
            appearanceLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            appearanceLayout.Controls.Add(fontLabel, 0, 0);
            appearanceLayout.Controls.Add(fontButton, 1, 0);
            appearanceLayout.Controls.Add(fontSizeLabel, 0, 1);
            appearanceLayout.Controls.Add(fontSizeNumeric, 1, 1);
            appearanceLayout.Controls.Add(backgroundColorLabel, 0, 2);
            appearanceLayout.Controls.Add(backgroundColorButton, 1, 2);
            appearanceLayout.Controls.Add(foregroundColorLabel, 0, 3);
            appearanceLayout.Controls.Add(foregroundColorButton, 1, 3);
            appearanceLayout.Controls.Add(themeLabel, 0, 4);
            appearanceLayout.Controls.Add(themeComboBox, 1, 4);
            appearanceLayout.Dock = DockStyle.Fill;
            appearanceLayout.Location = new Point(8, 24);
            appearanceLayout.Margin = new Padding(0);
            appearanceLayout.Name = "appearanceLayout";
            appearanceLayout.RowCount = 5;
            appearanceLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
            appearanceLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
            appearanceLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
            appearanceLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
            appearanceLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
            appearanceLayout.Size = new Size(528, 140);
            appearanceLayout.TabIndex = 0;
            // 
            // fontLabel
            // 
            fontLabel.Dock = DockStyle.Fill;
            fontLabel.Location = new Point(3, 0);
            fontLabel.Name = "fontLabel";
            fontLabel.Size = new Size(124, 28);
            fontLabel.TabIndex = 0;
            fontLabel.Text = "Font";
            fontLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // fontButton
            // 
            fontButton.Dock = DockStyle.Fill;
            fontButton.Location = new Point(133, 3);
            fontButton.Name = "fontButton";
            fontButton.Size = new Size(392, 22);
            fontButton.TabIndex = 1;
            fontButton.Text = "Select font...";
            fontButton.Click += FontButton_Click;
            // 
            // fontSizeLabel
            // 
            fontSizeLabel.Dock = DockStyle.Fill;
            fontSizeLabel.Location = new Point(3, 28);
            fontSizeLabel.Name = "fontSizeLabel";
            fontSizeLabel.Size = new Size(124, 28);
            fontSizeLabel.TabIndex = 2;
            fontSizeLabel.Text = "Font size";
            fontSizeLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // fontSizeNumeric
            // 
            fontSizeNumeric.DecimalPlaces = 1;
            fontSizeNumeric.Dock = DockStyle.Left;
            fontSizeNumeric.Location = new Point(133, 31);
            fontSizeNumeric.Maximum = new decimal(new int[] { 200, 0, 0, 0 });
            fontSizeNumeric.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            fontSizeNumeric.Name = "fontSizeNumeric";
            fontSizeNumeric.Size = new Size(120, 23);
            fontSizeNumeric.TabIndex = 3;
            fontSizeNumeric.Value = new decimal(new int[] { 1, 0, 0, 0 });
            fontSizeNumeric.ValueChanged += SettingControl_ValueChanged;
            // 
            // backgroundColorLabel
            // 
            backgroundColorLabel.Dock = DockStyle.Fill;
            backgroundColorLabel.Location = new Point(3, 56);
            backgroundColorLabel.Name = "backgroundColorLabel";
            backgroundColorLabel.Size = new Size(124, 28);
            backgroundColorLabel.TabIndex = 4;
            backgroundColorLabel.Text = "Background";
            backgroundColorLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // backgroundColorButton
            // 
            backgroundColorButton.Anchor = AnchorStyles.Left;
            backgroundColorButton.Location = new Point(133, 59);
            backgroundColorButton.Name = "backgroundColorButton";
            backgroundColorButton.Size = new Size(150, 22);
            backgroundColorButton.TabIndex = 5;
            backgroundColorButton.Text = "Select color...";
            backgroundColorButton.Click += BackgroundColorButton_Click;
            // 
            // foregroundColorLabel
            // 
            foregroundColorLabel.Dock = DockStyle.Fill;
            foregroundColorLabel.Location = new Point(3, 84);
            foregroundColorLabel.Name = "foregroundColorLabel";
            foregroundColorLabel.Size = new Size(124, 28);
            foregroundColorLabel.TabIndex = 6;
            foregroundColorLabel.Text = "Foreground";
            foregroundColorLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // foregroundColorButton
            // 
            foregroundColorButton.Anchor = AnchorStyles.Left;
            foregroundColorButton.Location = new Point(133, 87);
            foregroundColorButton.Name = "foregroundColorButton";
            foregroundColorButton.Size = new Size(150, 22);
            foregroundColorButton.TabIndex = 7;
            foregroundColorButton.Text = "Select color...";
            foregroundColorButton.Click += ForegroundColorButton_Click;
            // 
            // themeLabel
            // 
            themeLabel.Dock = DockStyle.Fill;
            themeLabel.Location = new Point(3, 112);
            themeLabel.Name = "themeLabel";
            themeLabel.Size = new Size(124, 28);
            themeLabel.TabIndex = 8;
            themeLabel.Text = "UI theme";
            themeLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // themeComboBox
            // 
            themeComboBox.Dock = DockStyle.Fill;
            themeComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            themeComboBox.Location = new Point(133, 115);
            themeComboBox.Name = "themeComboBox";
            themeComboBox.Size = new Size(392, 23);
            themeComboBox.TabIndex = 9;
            themeComboBox.SelectedIndexChanged += SettingControl_ValueChanged;
            // 
            // layoutGroupBox
            // 
            layoutGroupBox.Controls.Add(layoutTable);
            layoutGroupBox.Dock = DockStyle.Fill;
            layoutGroupBox.Location = new Point(8, 186);
            layoutGroupBox.Margin = new Padding(2, 2, 2, 4);
            layoutGroupBox.Name = "layoutGroupBox";
            layoutGroupBox.Padding = new Padding(8);
            layoutGroupBox.Size = new Size(544, 200);
            layoutGroupBox.TabIndex = 1;
            layoutGroupBox.TabStop = false;
            layoutGroupBox.Text = "Layout";
            // 
            // layoutTable
            // 
            layoutTable.ColumnCount = 2;
            layoutTable.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130F));
            layoutTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layoutTable.Controls.Add(marginXLabel, 0, 0);
            layoutTable.Controls.Add(marginXNumeric, 1, 0);
            layoutTable.Controls.Add(marginYLabel, 0, 1);
            layoutTable.Controls.Add(marginYNumeric, 1, 1);
            layoutTable.Controls.Add(defaultWidthLabel, 0, 2);
            layoutTable.Controls.Add(defaultWidthNumeric, 1, 2);
            layoutTable.Controls.Add(hideTitleBarLabel, 0, 3);
            layoutTable.Controls.Add(hideTitleBarCheckBox, 1, 3);
            layoutTable.Controls.Add(startPositionLabel, 0, 4);
            layoutTable.Controls.Add(startPositionComboBox, 1, 4);
            layoutTable.Controls.Add(displayLabel, 0, 5);
            layoutTable.Controls.Add(displayComboBox, 1, 5);
            layoutTable.Dock = DockStyle.Fill;
            layoutTable.Location = new Point(8, 24);
            layoutTable.Margin = new Padding(0);
            layoutTable.Name = "layoutTable";
            layoutTable.RowCount = 6;
            layoutTable.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
            layoutTable.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
            layoutTable.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
            layoutTable.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
            layoutTable.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
            layoutTable.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
            layoutTable.Size = new Size(528, 168);
            layoutTable.TabIndex = 0;
            // 
            // marginXLabel
            // 
            marginXLabel.Dock = DockStyle.Fill;
            marginXLabel.Location = new Point(3, 0);
            marginXLabel.Name = "marginXLabel";
            marginXLabel.Size = new Size(124, 28);
            marginXLabel.TabIndex = 0;
            marginXLabel.Text = "Margin X";
            marginXLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // marginXNumeric
            // 
            marginXNumeric.Dock = DockStyle.Left;
            marginXNumeric.Location = new Point(133, 3);
            marginXNumeric.Maximum = new decimal(new int[] { int.MaxValue, 0, 0, 0 });
            marginXNumeric.Name = "marginXNumeric";
            marginXNumeric.Size = new Size(120, 23);
            marginXNumeric.TabIndex = 1;
            marginXNumeric.ValueChanged += SettingControl_ValueChanged;
            // 
            // marginYLabel
            // 
            marginYLabel.Dock = DockStyle.Fill;
            marginYLabel.Location = new Point(3, 28);
            marginYLabel.Name = "marginYLabel";
            marginYLabel.Size = new Size(124, 28);
            marginYLabel.TabIndex = 2;
            marginYLabel.Text = "Margin Y";
            marginYLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // marginYNumeric
            // 
            marginYNumeric.Dock = DockStyle.Left;
            marginYNumeric.Location = new Point(133, 31);
            marginYNumeric.Maximum = new decimal(new int[] { int.MaxValue, 0, 0, 0 });
            marginYNumeric.Name = "marginYNumeric";
            marginYNumeric.Size = new Size(120, 23);
            marginYNumeric.TabIndex = 3;
            marginYNumeric.ValueChanged += SettingControl_ValueChanged;
            // 
            // defaultWidthLabel
            // 
            defaultWidthLabel.Dock = DockStyle.Fill;
            defaultWidthLabel.Location = new Point(3, 56);
            defaultWidthLabel.Name = "defaultWidthLabel";
            defaultWidthLabel.Size = new Size(124, 28);
            defaultWidthLabel.TabIndex = 4;
            defaultWidthLabel.Text = "Default width";
            defaultWidthLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // defaultWidthNumeric
            // 
            defaultWidthNumeric.Dock = DockStyle.Left;
            defaultWidthNumeric.Location = new Point(133, 59);
            defaultWidthNumeric.Maximum = new decimal(new int[] { 8000, 0, 0, 0 });
            defaultWidthNumeric.Minimum = new decimal(new int[] { 400, 0, 0, 0 });
            defaultWidthNumeric.Name = "defaultWidthNumeric";
            defaultWidthNumeric.Size = new Size(120, 23);
            defaultWidthNumeric.TabIndex = 5;
            defaultWidthNumeric.Value = new decimal(new int[] { 400, 0, 0, 0 });
            defaultWidthNumeric.ValueChanged += SettingControl_ValueChanged;
            // 
            // hideTitleBarLabel
            // 
            hideTitleBarLabel.Dock = DockStyle.Fill;
            hideTitleBarLabel.Location = new Point(3, 84);
            hideTitleBarLabel.Name = "hideTitleBarLabel";
            hideTitleBarLabel.Size = new Size(124, 28);
            hideTitleBarLabel.TabIndex = 6;
            hideTitleBarLabel.Text = "Title bar";
            hideTitleBarLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // hideTitleBarCheckBox
            // 
            hideTitleBarCheckBox.Anchor = AnchorStyles.Left;
            hideTitleBarCheckBox.AutoSize = true;
            hideTitleBarCheckBox.Location = new Point(133, 88);
            hideTitleBarCheckBox.Name = "hideTitleBarCheckBox";
            hideTitleBarCheckBox.Size = new Size(94, 19);
            hideTitleBarCheckBox.TabIndex = 7;
            hideTitleBarCheckBox.Text = "Hide title bar";
            hideTitleBarCheckBox.CheckedChanged += SettingControl_ValueChanged;
            // 
            // startPositionLabel
            // 
            startPositionLabel.Dock = DockStyle.Fill;
            startPositionLabel.Location = new Point(3, 112);
            startPositionLabel.Name = "startPositionLabel";
            startPositionLabel.Size = new Size(124, 28);
            startPositionLabel.TabIndex = 8;
            startPositionLabel.Text = "Start position";
            startPositionLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // startPositionComboBox
            // 
            startPositionComboBox.Dock = DockStyle.Fill;
            startPositionComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            startPositionComboBox.Location = new Point(133, 115);
            startPositionComboBox.Name = "startPositionComboBox";
            startPositionComboBox.Size = new Size(392, 23);
            startPositionComboBox.TabIndex = 9;
            startPositionComboBox.SelectedIndexChanged += SettingControl_ValueChanged;
            // 
            // displayLabel
            // 
            displayLabel.Dock = DockStyle.Fill;
            displayLabel.Location = new Point(3, 140);
            displayLabel.Name = "displayLabel";
            displayLabel.Size = new Size(124, 28);
            displayLabel.TabIndex = 10;
            displayLabel.Text = "Display";
            displayLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // displayComboBox
            // 
            displayComboBox.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            displayComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            displayComboBox.Location = new Point(133, 143);
            displayComboBox.Name = "displayComboBox";
            displayComboBox.Size = new Size(392, 23);
            displayComboBox.TabIndex = 11;
            displayComboBox.SelectedIndexChanged += SettingControl_ValueChanged;
            // 
            // behaviorGroupBox
            // 
            behaviorGroupBox.Controls.Add(behaviorTable);
            behaviorGroupBox.Dock = DockStyle.Fill;
            behaviorGroupBox.Location = new Point(8, 392);
            behaviorGroupBox.Margin = new Padding(2);
            behaviorGroupBox.Name = "behaviorGroupBox";
            behaviorGroupBox.Padding = new Padding(8);
            behaviorGroupBox.Size = new Size(544, 224);
            behaviorGroupBox.TabIndex = 2;
            behaviorGroupBox.TabStop = false;
            behaviorGroupBox.Text = "Behavior";
            // 
            // behaviorTable
            // 
            behaviorTable.ColumnCount = 2;
            behaviorTable.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130F));
            behaviorTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            behaviorTable.Controls.Add(messageDisplayLabel, 0, 0);
            behaviorTable.Controls.Add(messagePanel, 1, 0);
            behaviorTable.Controls.Add(multilinePasteModeLabel, 0, 1);
            behaviorTable.Controls.Add(multilinePasteModeComboBox, 1, 1);
            behaviorTable.Controls.Add(hotkeyLabel, 0, 2);
            behaviorTable.Controls.Add(hotkeyTextBox, 1, 2);
            behaviorTable.Controls.Add(rightToLeftCheckBox, 1, 3);
            behaviorTable.Controls.Add(defaultTextLabel, 0, 4);
            behaviorTable.Controls.Add(defaultTextBox, 1, 4);
            behaviorTable.Controls.Add(autoSaveDefaultCheckBox, 1, 5);
            behaviorTable.Dock = DockStyle.Top;
            behaviorTable.Location = new Point(8, 24);
            behaviorTable.Margin = new Padding(0);
            behaviorTable.Name = "behaviorTable";
            behaviorTable.RowCount = 6;
            behaviorTable.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
            behaviorTable.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
            behaviorTable.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
            behaviorTable.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
            behaviorTable.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
            behaviorTable.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
            behaviorTable.Size = new Size(528, 192);
            behaviorTable.TabIndex = 0;
            // 
            // messageDisplayLabel
            // 
            messageDisplayLabel.Dock = DockStyle.Fill;
            messageDisplayLabel.Location = new Point(3, 0);
            messageDisplayLabel.Name = "messageDisplayLabel";
            messageDisplayLabel.Size = new Size(124, 32);
            messageDisplayLabel.TabIndex = 0;
            messageDisplayLabel.Text = "Message display";
            messageDisplayLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // messagePanel
            // 
            messagePanel.Controls.Add(messageDialogCheckBox);
            messagePanel.Controls.Add(messageNotificationCheckBox);
            messagePanel.Controls.Add(messageTitleBarCheckBox);
            messagePanel.Dock = DockStyle.Fill;
            messagePanel.Location = new Point(130, 0);
            messagePanel.Margin = new Padding(0);
            messagePanel.Name = "messagePanel";
            messagePanel.Size = new Size(398, 32);
            messagePanel.TabIndex = 1;
            messagePanel.WrapContents = false;
            // 
            // messageDialogCheckBox
            // 
            messageDialogCheckBox.AutoSize = true;
            messageDialogCheckBox.Location = new Point(3, 7);
            messageDialogCheckBox.Margin = new Padding(3, 7, 12, 3);
            messageDialogCheckBox.Name = "messageDialogCheckBox";
            messageDialogCheckBox.Size = new Size(60, 19);
            messageDialogCheckBox.TabIndex = 0;
            messageDialogCheckBox.Text = "Dialog";
            messageDialogCheckBox.CheckedChanged += SettingControl_ValueChanged;
            // 
            // messageNotificationCheckBox
            // 
            messageNotificationCheckBox.AutoSize = true;
            messageNotificationCheckBox.Location = new Point(78, 7);
            messageNotificationCheckBox.Margin = new Padding(3, 7, 12, 3);
            messageNotificationCheckBox.Name = "messageNotificationCheckBox";
            messageNotificationCheckBox.Size = new Size(88, 19);
            messageNotificationCheckBox.TabIndex = 1;
            messageNotificationCheckBox.Text = "Notification";
            messageNotificationCheckBox.CheckedChanged += SettingControl_ValueChanged;
            // 
            // messageTitleBarCheckBox
            // 
            messageTitleBarCheckBox.AutoSize = true;
            messageTitleBarCheckBox.Location = new Point(181, 7);
            messageTitleBarCheckBox.Margin = new Padding(3, 7, 3, 3);
            messageTitleBarCheckBox.Name = "messageTitleBarCheckBox";
            messageTitleBarCheckBox.Size = new Size(68, 19);
            messageTitleBarCheckBox.TabIndex = 2;
            messageTitleBarCheckBox.Text = "Title bar";
            messageTitleBarCheckBox.CheckedChanged += SettingControl_ValueChanged;
            // 
            // multilinePasteModeLabel
            // 
            multilinePasteModeLabel.Dock = DockStyle.Fill;
            multilinePasteModeLabel.Location = new Point(3, 32);
            multilinePasteModeLabel.Name = "multilinePasteModeLabel";
            multilinePasteModeLabel.Size = new Size(124, 32);
            multilinePasteModeLabel.TabIndex = 2;
            multilinePasteModeLabel.Text = "Multiline paste";
            multilinePasteModeLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // multilinePasteModeComboBox
            // 
            multilinePasteModeComboBox.Dock = DockStyle.Fill;
            multilinePasteModeComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            multilinePasteModeComboBox.Location = new Point(133, 35);
            multilinePasteModeComboBox.Name = "multilinePasteModeComboBox";
            multilinePasteModeComboBox.Size = new Size(392, 23);
            multilinePasteModeComboBox.TabIndex = 3;
            multilinePasteModeComboBox.SelectedIndexChanged += SettingControl_ValueChanged;
            // 
            // hotkeyLabel
            // 
            hotkeyLabel.Dock = DockStyle.Fill;
            hotkeyLabel.Location = new Point(3, 64);
            hotkeyLabel.Name = "hotkeyLabel";
            hotkeyLabel.Size = new Size(124, 32);
            hotkeyLabel.TabIndex = 4;
            hotkeyLabel.Text = "Shortcut key";
            hotkeyLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // hotkeyTextBox
            // 
            hotkeyTextBox.Dock = DockStyle.Fill;
            hotkeyTextBox.Location = new Point(133, 68);
            hotkeyTextBox.Margin = new Padding(3, 4, 3, 4);
            hotkeyTextBox.Name = "hotkeyTextBox";
            hotkeyTextBox.ReadOnly = true;
            hotkeyTextBox.Size = new Size(392, 23);
            hotkeyTextBox.TabIndex = 5;
            hotkeyTextBox.Enter += HotkeyTextBox_Enter;
            hotkeyTextBox.KeyDown += HotkeyTextBox_KeyDown;
            //
            // rightToLeftCheckBox
            //
            rightToLeftCheckBox.Anchor = AnchorStyles.Left;
            rightToLeftCheckBox.AutoSize = true;
            rightToLeftCheckBox.Name = "rightToLeftCheckBox";
            rightToLeftCheckBox.TabIndex = 6;
            rightToLeftCheckBox.Text = "Right-to-left text";
            rightToLeftCheckBox.CheckedChanged += SettingControl_ValueChanged;
            //
            // defaultTextLabel
            //
            defaultTextLabel.Dock = DockStyle.Fill;
            defaultTextLabel.Name = "defaultTextLabel";
            defaultTextLabel.TabIndex = 7;
            defaultTextLabel.Text = "Default text";
            defaultTextLabel.TextAlign = ContentAlignment.MiddleLeft;
            //
            // defaultTextBox
            //
            defaultTextBox.Dock = DockStyle.Fill;
            defaultTextBox.Name = "defaultTextBox";
            defaultTextBox.TabIndex = 8;
            defaultTextBox.TextChanged += SettingControl_ValueChanged;
            //
            // autoSaveDefaultCheckBox
            //
            autoSaveDefaultCheckBox.Anchor = AnchorStyles.Left;
            autoSaveDefaultCheckBox.AutoSize = true;
            autoSaveDefaultCheckBox.Name = "autoSaveDefaultCheckBox";
            autoSaveDefaultCheckBox.TabIndex = 9;
            autoSaveDefaultCheckBox.Text = "Automatically save memo as default text";
            autoSaveDefaultCheckBox.CheckedChanged += SettingControl_ValueChanged;
            // 
            // startupGroupBox
            // 
            startupGroupBox.Controls.Add(startupTable);
            startupGroupBox.Dock = DockStyle.Fill;
            startupGroupBox.Location = new Point(8, 620);
            startupGroupBox.Margin = new Padding(2);
            startupGroupBox.Name = "startupGroupBox";
            startupGroupBox.Padding = new Padding(8);
            startupGroupBox.Size = new Size(544, 132);
            startupGroupBox.TabIndex = 3;
            startupGroupBox.TabStop = false;
            startupGroupBox.Text = "Startup";
            // 
            // startupTable
            // 
            startupTable.ColumnCount = 3;
            startupTable.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130F));
            startupTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            startupTable.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 84F));
            startupTable.Controls.Add(startupEnabledCheckBox, 0, 0);
            startupTable.Controls.Add(startupPathLabel, 0, 1);
            startupTable.Controls.Add(startupPathTextBox, 1, 1);
            startupTable.Controls.Add(startupBrowseButton, 2, 1);
            startupTable.Controls.Add(startupStatusLabel, 0, 2);
            startupTable.Dock = DockStyle.Fill;
            startupTable.Location = new Point(8, 24);
            startupTable.Margin = new Padding(0);
            startupTable.Name = "startupTable";
            startupTable.RowCount = 3;
            startupTable.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
            startupTable.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
            startupTable.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
            startupTable.Size = new Size(528, 100);
            startupTable.TabIndex = 0;
            // 
            // startupEnabledCheckBox
            // 
            startupEnabledCheckBox.Anchor = AnchorStyles.Left;
            startupEnabledCheckBox.AutoSize = true;
            startupTable.SetColumnSpan(startupEnabledCheckBox, 2);
            startupEnabledCheckBox.Location = new Point(3, 4);
            startupEnabledCheckBox.Name = "startupEnabledCheckBox";
            startupEnabledCheckBox.Size = new Size(101, 19);
            startupEnabledCheckBox.TabIndex = 0;
            startupEnabledCheckBox.Text = "Enable startup";
            startupEnabledCheckBox.CheckedChanged += StartupEnabledCheckBox_CheckedChanged;
            // 
            // startupPathLabel
            // 
            startupPathLabel.Dock = DockStyle.Fill;
            startupPathLabel.Location = new Point(3, 28);
            startupPathLabel.Name = "startupPathLabel";
            startupPathLabel.Size = new Size(124, 28);
            startupPathLabel.TabIndex = 1;
            startupPathLabel.Text = "Executable path";
            startupPathLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // startupPathTextBox
            // 
            startupPathTextBox.Dock = DockStyle.Fill;
            startupPathTextBox.Location = new Point(133, 31);
            startupPathTextBox.Name = "startupPathTextBox";
            startupPathTextBox.Size = new Size(308, 23);
            startupPathTextBox.TabIndex = 2;
            startupPathTextBox.TextChanged += StartupPathTextBox_TextChanged;
            // 
            // startupBrowseButton
            // 
            startupBrowseButton.Dock = DockStyle.Fill;
            startupBrowseButton.Location = new Point(447, 31);
            startupBrowseButton.Name = "startupBrowseButton";
            startupBrowseButton.Size = new Size(78, 22);
            startupBrowseButton.TabIndex = 3;
            startupBrowseButton.Text = "Browse...";
            startupBrowseButton.UseVisualStyleBackColor = true;
            startupBrowseButton.Click += StartupBrowseButton_Click;
            // 
            // startupStatusLabel
            // 
            startupStatusLabel.AutoEllipsis = true;
            startupTable.SetColumnSpan(startupStatusLabel, 3);
            startupStatusLabel.Dock = DockStyle.Fill;
            startupStatusLabel.Location = new Point(3, 56);
            startupStatusLabel.Name = "startupStatusLabel";
            startupStatusLabel.Size = new Size(522, 44);
            startupStatusLabel.TabIndex = 4;
            startupStatusLabel.Text = "Status: Not registered";
            startupStatusLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // buttonPanel
            // 
            buttonPanel.Controls.Add(cancelButton);
            buttonPanel.Controls.Add(applyButton);
            buttonPanel.Controls.Add(okButton);
            buttonPanel.Dock = DockStyle.Fill;
            buttonPanel.FlowDirection = FlowDirection.RightToLeft;
            buttonPanel.Location = new Point(0, 696);
            buttonPanel.Margin = new Padding(0);
            buttonPanel.Name = "buttonPanel";
            buttonPanel.Padding = new Padding(8, 10, 0, 8);
            buttonPanel.Size = new Size(560, 56);
            buttonPanel.TabIndex = 1;
            buttonPanel.WrapContents = false;
            // 
            // cancelButton
            // 
            cancelButton.Location = new Point(467, 14);
            cancelButton.Margin = new Padding(4, 4, 0, 4);
            cancelButton.Name = "cancelButton";
            cancelButton.Size = new Size(85, 28);
            cancelButton.TabIndex = 0;
            cancelButton.Text = "Cancel";
            cancelButton.Click += CancelButton_Click;
            // 
            // applyButton
            // 
            applyButton.Enabled = false;
            applyButton.Location = new Point(374, 14);
            applyButton.Margin = new Padding(4);
            applyButton.Name = "applyButton";
            applyButton.Size = new Size(85, 28);
            applyButton.TabIndex = 1;
            applyButton.Text = "Apply";
            applyButton.Click += ApplyButton_Click;
            // 
            // okButton
            // 
            okButton.Location = new Point(281, 14);
            okButton.Margin = new Padding(4);
            okButton.Name = "okButton";
            okButton.Size = new Size(85, 28);
            okButton.TabIndex = 2;
            okButton.Text = "OK";
            okButton.Click += OkButton_Click;
            // 
            // SettingsForm
            // 
            AcceptButton = okButton;
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = SystemColors.Window;
            CancelButton = cancelButton;
            ClientSize = new Size(560, 752);
            Controls.Add(rootLayout);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "SettingsForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Settings";
            rootLayout.ResumeLayout(false);
            contentLayout.ResumeLayout(false);
            appearanceGroupBox.ResumeLayout(false);
            appearanceLayout.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)fontSizeNumeric).EndInit();
            layoutGroupBox.ResumeLayout(false);
            layoutTable.ResumeLayout(false);
            layoutTable.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)marginXNumeric).EndInit();
            ((System.ComponentModel.ISupportInitialize)marginYNumeric).EndInit();
            ((System.ComponentModel.ISupportInitialize)defaultWidthNumeric).EndInit();
            behaviorGroupBox.ResumeLayout(false);
            behaviorTable.ResumeLayout(false);
            behaviorTable.PerformLayout();
            messagePanel.ResumeLayout(false);
            messagePanel.PerformLayout();
            startupGroupBox.ResumeLayout(false);
            startupTable.ResumeLayout(false);
            startupTable.PerformLayout();
            buttonPanel.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel rootLayout;
        private TableLayoutPanel contentLayout;

        private GroupBox appearanceGroupBox;
        private TableLayoutPanel appearanceLayout;

        private Label fontLabel;
        private Button fontButton;
        private Label fontSizeLabel;
        private NumericUpDown fontSizeNumeric;
        private Label backgroundColorLabel;
        private Button backgroundColorButton;
        private Label foregroundColorLabel;
        private Button foregroundColorButton;
        private Label themeLabel;
        private ComboBox themeComboBox;

        private GroupBox layoutGroupBox;
        private TableLayoutPanel layoutTable;

        private Label marginXLabel;
        private NumericUpDown marginXNumeric;
        private Label marginYLabel;
        private NumericUpDown marginYNumeric;
        private Label defaultWidthLabel;
        private NumericUpDown defaultWidthNumeric;
        private Label hideTitleBarLabel;
        private CheckBox hideTitleBarCheckBox;
        private Label startPositionLabel;
        private ComboBox startPositionComboBox;
        private Label displayLabel;
        private ComboBox displayComboBox;

        private GroupBox behaviorGroupBox;
        private TableLayoutPanel behaviorTable;

        private Label messageDisplayLabel;
        private FlowLayoutPanel messagePanel;
        private CheckBox messageDialogCheckBox;
        private CheckBox messageNotificationCheckBox;
        private CheckBox messageTitleBarCheckBox;

        private Label multilinePasteModeLabel;
        private ComboBox multilinePasteModeComboBox;
        private Label defaultTextLabel;
        private liMemo.Controls.CustomTextBox defaultTextBox;
        private CheckBox autoSaveDefaultCheckBox;
        private Label hotkeyLabel;
        private TextBox hotkeyTextBox;
        private CheckBox rightToLeftCheckBox;
        private GroupBox startupGroupBox;
        private TableLayoutPanel startupTable;
        private CheckBox startupEnabledCheckBox;
        private Label startupPathLabel;
        private TextBox startupPathTextBox;
        private Button startupBrowseButton;
        private Label startupStatusLabel;

        private FlowLayoutPanel buttonPanel;

        private Button okButton;
        private Button applyButton;
        private Button cancelButton;
    }
}
