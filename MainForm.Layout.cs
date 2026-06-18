namespace KeepAwake;

internal sealed partial class MainForm
{
    private void BuildLayout()
    {
        var scrollHost = new Panel
        {
            Dock = DockStyle.Fill,
            AutoScroll = true,
            Margin = Padding.Empty,
            Padding = Padding.Empty
        };

        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = false,
            Padding = new Padding(22, 16, 22, 14),
            ColumnCount = 1,
            RowCount = 5,
            Margin = Padding.Empty
        };
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        for (var i = 0; i < 5; i++)
        {
            root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        }

        void ResizeRootToViewport()
        {
            var width = Math.Max(1, scrollHost.ClientSize.Width);
            root.MinimumSize = new Size(width, 0);
            root.MaximumSize = new Size(width, 0);
            root.Width = width;
            var preferred = root.GetPreferredSize(new Size(width, 0));
            root.Height = Math.Max(preferred.Height, scrollHost.ClientSize.Height);
            root.PerformLayout();
        }

        scrollHost.HandleCreated += (_, _) => ResizeRootToViewport();
        scrollHost.Resize += (_, _) => ResizeRootToViewport();
        root.SizeChanged += (_, _) => scrollHost.AutoScrollMinSize = new Size(0, root.Height);
        scrollHost.Controls.Add(root);
        Controls.Add(scrollHost);
        Controls.Add(new Panel { Dock = DockStyle.Top, Height = 3, Tag = "accent" });

        var title = new Label
        {
            Text = "Keep Awake",
            AutoSize = true,
            Tag = "primary",
            Font = AppFonts.Create(AppFonts.NunitoExtraBold, 21F),
            Margin = new Padding(0, 0, 0, 1)
        };
        var subtitle = new Label
        {
            Text = T("Windows 保持唤醒工具：手动、定时、按进程自动保持唤醒。", "Windows keep-awake utility for manual, timed, and process-based sessions."),
            AutoSize = true,
            Margin = new Padding(1, 0, 0, 12)
        };
        var header = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.TopDown,
            AutoSize = true,
            WrapContents = false
        };
        header.Controls.Add(title);
        header.Controls.Add(subtitle);
        root.Controls.Add(header, 0, 0);

        root.Controls.Add(BuildHeroPanel(), 0, 1);
        root.Controls.Add(BuildSessionPanel(), 0, 2);
        root.Controls.Add(BuildLowerColumns(), 0, 3);
        root.Controls.Add(BuildOptionsPanel(), 0, 4);
    }

    private Control BuildHeroPanel()
    {
        _statusDot.Size = new Size(16, 16);
        _statusDot.Anchor = AnchorStyles.None;
        _statusDot.Margin = new Padding(2, 0, 14, 0);

        _statusTitle.AutoSize = true;
        _statusTitle.Tag = "primary";
        _statusTitle.Font = AppFonts.Create(AppFonts.Chinese, 15F);
        _statusTitle.Margin = new Padding(0, 0, 0, 1);

        _statusDetails.AutoSize = true;
        _statusDetails.Margin = Padding.Empty;

        var textCol = new FlowLayoutPanel
        {
            FlowDirection = FlowDirection.TopDown,
            AutoSize = true,
            WrapContents = false,
            Anchor = AnchorStyles.Left,
            Margin = Padding.Empty
        };
        textCol.Controls.Add(_statusTitle);
        textCol.Controls.Add(_statusDetails);

        _startButton.Text = T("开始", "Start");
        _startButton.Size = new Size(132, 44);
        _startButton.Margin = new Padding(8, 0, 0, 0);
        _startButton.Click += (_, _) => StartSession();

        _stopButton.Text = T("停止", "Stop");
        _stopButton.Size = new Size(112, 44);
        _stopButton.Margin = new Padding(8, 0, 0, 0);
        _stopButton.Enabled = false;
        _stopButton.Click += (_, _) => StopSession();

        var trayButton = new FlatButton
        {
            Text = T("隐藏到托盘", "Hide to tray"),
            Variant = FlatButtonVariant.Ghost,
            AutoSize = true,
            Margin = Padding.Empty
        };
        trayButton.Click += (_, _) => HideToTray();

        var actions = new FlowLayoutPanel
        {
            FlowDirection = FlowDirection.LeftToRight,
            AutoSize = true,
            WrapContents = false,
            Anchor = AnchorStyles.Right,
            Margin = Padding.Empty
        };
        actions.Controls.Add(trayButton);
        actions.Controls.Add(_stopButton);
        actions.Controls.Add(_startButton);

        var grid = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            ColumnCount = 3,
            RowCount = 1,
            Margin = Padding.Empty
        };
        grid.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        grid.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        grid.Controls.Add(_statusDot, 0, 0);
        grid.Controls.Add(textCol, 1, 0);
        grid.Controls.Add(actions, 2, 0);

        var card = new Card
        {
            Dock = DockStyle.Fill,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Padding = new Padding(20, 14, 20, 14),
            Margin = new Padding(0, 0, 0, 12)
        };
        card.Controls.Add(grid);
        return card;
    }

    private Control BuildSessionPanel()
    {
        _indefiniteRadio.Text = T("无限期", "Indefinite");
        _indefiniteRadio.AutoSize = true;
        _indefiniteRadio.Checked = true;
        _indefiniteRadio.Margin = new Padding(0, 0, 8, 0);

        _durationRadio.Text = T("持续时间", "Duration");
        _durationRadio.AutoSize = true;
        _durationRadio.Margin = new Padding(0, 0, 8, 0);

        _untilTimeRadio.Text = T("直到时间", "Until time");
        _untilTimeRadio.AutoSize = true;
        _untilTimeRadio.Margin = new Padding(0, 0, 8, 0);

        _processRadio.Text = T("当进程运行时", "While process runs");
        _processRadio.AutoSize = true;
        _processRadio.Margin = new Padding(0, 0, 8, 0);

        var seg = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            FlowDirection = FlowDirection.LeftToRight,
            AutoSize = true,
            WrapContents = true,
            Margin = new Padding(0, 0, 0, 12)
        };
        seg.Controls.Add(_indefiniteRadio);
        seg.Controls.Add(_durationRadio);
        seg.Controls.Add(_untilTimeRadio);
        seg.Controls.Add(_processRadio);

        _durationMinutes.Minimum = 1;
        _durationMinutes.Maximum = 7 * 24 * 60;
        _durationMinutes.Value = 30;
        _durationMinutes.Width = 90;
        var durationRow = new FlowLayoutPanel { Dock = DockStyle.Top, FlowDirection = FlowDirection.LeftToRight, AutoSize = true, WrapContents = false, Margin = Padding.Empty };
        durationRow.Controls.Add(new Label { Text = T("保持", "Keep awake for"), AutoSize = true, Margin = new Padding(0, 6, 8, 0) });
        durationRow.Controls.Add(_durationMinutes);
        durationRow.Controls.Add(new Label { Text = T("分钟", "min"), AutoSize = true, Margin = new Padding(6, 6, 0, 0) });

        _untilTimePicker.Format = DateTimePickerFormat.Time;
        _untilTimePicker.ShowUpDown = true;
        _untilTimePicker.Width = 120;
        var untilRow = new FlowLayoutPanel { Dock = DockStyle.Top, FlowDirection = FlowDirection.LeftToRight, AutoSize = true, WrapContents = false, Margin = Padding.Empty };
        untilRow.Controls.Add(new Label { Text = T("保持到", "Keep awake until"), AutoSize = true, Margin = new Padding(0, 7, 8, 0) });
        untilRow.Controls.Add(_untilTimePicker);

        _processComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        _processComboBox.Width = 320;
        var refreshButton = MakeButton(T("刷新", "Refresh"), FlatButtonVariant.Secondary, (_, _) => RefreshProcessList());
        refreshButton.Margin = new Padding(8, 0, 0, 0);
        var processRow = new FlowLayoutPanel { Dock = DockStyle.Top, FlowDirection = FlowDirection.LeftToRight, AutoSize = true, WrapContents = false, Margin = Padding.Empty };
        processRow.Controls.Add(new Label { Text = T("进程", "Process"), AutoSize = true, Margin = new Padding(0, 7, 8, 0) });
        processRow.Controls.Add(_processComboBox);
        processRow.Controls.Add(refreshButton);

        var hint = new Label { Text = T("无限期保持唤醒，直到你手动停止。", "Stays awake until you stop it manually."), AutoSize = true, Tag = "hint", Margin = new Padding(0, 6, 0, 4) };

        var inputHost = new Panel { Dock = DockStyle.Top, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, Margin = Padding.Empty };
        inputHost.Controls.Add(durationRow);
        inputHost.Controls.Add(untilRow);
        inputHost.Controls.Add(processRow);
        inputHost.Controls.Add(hint);

        void UpdateInput()
        {
            durationRow.Visible = _durationRadio.Checked;
            untilRow.Visible = _untilTimeRadio.Checked;
            processRow.Visible = _processRadio.Checked;
            hint.Visible = _indefiniteRadio.Checked;
        }

        _indefiniteRadio.CheckedChanged += (_, _) => UpdateInput();
        _durationRadio.CheckedChanged += (_, _) => UpdateInput();
        _untilTimeRadio.CheckedChanged += (_, _) => UpdateInput();
        _processRadio.CheckedChanged += (_, _) => UpdateInput();
        UpdateInput();

        _durationMinutes.Enter += (_, _) => _durationRadio.Checked = true;
        _untilTimePicker.Enter += (_, _) => _untilTimeRadio.Checked = true;
        _processComboBox.Enter += (_, _) => _processRadio.Checked = true;

        var panel = new TableLayoutPanel { Dock = DockStyle.Top, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, ColumnCount = 1, RowCount = 2, Margin = Padding.Empty };
        panel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        panel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        panel.Controls.Add(seg, 0, 0);
        panel.Controls.Add(inputHost, 0, 1);
        return SectionCard(T("会话模式", "Session mode"), panel);
    }

    private Control BuildLowerColumns()
    {
        const int SideBySideMinWidth = 1180;
        const int Gap = 12;
        const int SideBySideHeight = 442;
        var grid = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = false,
            Height = SideBySideHeight,
            ColumnCount = 2,
            RowCount = 1,
            Margin = new Padding(0, 0, 0, 12)
        };

        var leftCard = BuildTriggerPanel();
        var advanced = BuildAdvancedPanel();
        leftCard.Dock = DockStyle.Fill;
        leftCard.AutoSize = false;
        leftCard.Margin = new Padding(0, 0, Gap, 0);
        advanced.Dock = DockStyle.Fill;
        advanced.AutoSize = false;
        advanced.Margin = Padding.Empty;
        grid.Controls.Add(leftCard, 0, 0);
        grid.Controls.Add(advanced, 1, 0);

        bool sideBySide = true;
        void ApplyResponsiveLayout()
        {
            var shouldUseSideBySide = grid.ClientSize.Width >= SideBySideMinWidth;
            if (shouldUseSideBySide == sideBySide && grid.ColumnStyles.Count > 0)
            {
                return;
            }

            sideBySide = shouldUseSideBySide;
            grid.SuspendLayout();
            grid.ColumnStyles.Clear();
            grid.RowStyles.Clear();
            grid.Controls.Clear();

            if (sideBySide)
            {
                grid.ColumnCount = 2;
                grid.RowCount = 1;
                grid.Height = SideBySideHeight;
                grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 56));
                grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 44));
                grid.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
                leftCard.Margin = new Padding(0, 0, Gap, 0);
                advanced.Margin = Padding.Empty;
                grid.Controls.Add(leftCard, 0, 0);
                grid.Controls.Add(advanced, 1, 0);
            }
            else
            {
                grid.ColumnCount = 1;
                grid.RowCount = 2;
                grid.Height = SideBySideHeight * 2 + Gap;
                grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
                grid.RowStyles.Add(new RowStyle(SizeType.Absolute, SideBySideHeight));
                grid.RowStyles.Add(new RowStyle(SizeType.Absolute, SideBySideHeight));
                leftCard.Margin = new Padding(0, 0, 0, Gap);
                advanced.Margin = Padding.Empty;
                grid.Controls.Add(leftCard, 0, 0);
                grid.Controls.Add(advanced, 0, 1);
            }

            grid.ResumeLayout(true);
        }

        grid.HandleCreated += (_, _) => ApplyResponsiveLayout();
        grid.Resize += (_, _) => ApplyResponsiveLayout();
        ApplyResponsiveLayout();
        return grid;
    }
}
