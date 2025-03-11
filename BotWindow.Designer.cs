namespace ssbot_6_cs
{
    partial class BotWindow
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        // Existing control declarations
        public RichTextBox consoleText;
        private Label ConsoleLabel;
        public Panel botStatusPanel;

        // Panels
        private Panel MainTabPanel;
        private Panel CommandsTabPanel;
        private Panel MiscTabPanel;
        private Panel ProspectingTabPanel;

        // Buttons
        private Button TestButton;
        private Button LoadSettingsButton;
        private Button PauseAllButton;
        private Button ClearConsoleButton;
        private Button UnexploredGalsButton;
        private Button ResetProspectCooldownsButton;
        private Button ProsectableGalsButton;
        private Button ResumeAllButton;
        public Label debugLabel;
        private Button StopShipsButton;
        private Button button10;
        private Button AddBotInstanceButton;
        private Button SetAIAllButton;
        private Button AutoPilotAllButton;
        private Button DockButton;
        private Button UndockButton;
        private Button OpenAltsButton;
        private Button AutobrakeButton;
        private Button CloseAltsButton;
        private Button OpenFolderButton;
        private Button AllowCombatMovementButton;
        private Button FireAtWillButton;
        private Button AllowLootingButton;
        private Button ReturnAndPauseButton;
        private Button UpdateMCButton;
        private ComboBox renderModeComboBox;
        public Label RenderModeLabel;
        private Button UseSuperitemButton;
        private Button btnToggleFCAmplifier;
        private Button btnLayDrones;
        private Button btnScoopOwnedDrones;
        private Button btnEnableTravelAura;
        private Button btnCombatAuras;
        private Button btnCommandAPToLeader;
        private Button btnCommandAPToLeaderTarget;
        private Button btnCommandSetPriorityTarget;
        private Button btnCommandAPToLeaderTargetSpeedUp;
        private Button btnCommandWarpAllExceptLeader;
        private Button btnCommandUnsetPriorityTarget;
        private Button btnCommandUnsetForcedGalaxy;
        private Button btnCommandRoleBasedFormation;
        private Button btnCommandF9;
        private Button btnCommandStopShipsInSameGalAsLeader;
        private Button btnCommandGetToLeadersGal;
        private Button btnCommandSetLeader;

        // New TabControl and TabPages
        private TabControl tabControlUI;
        private TabPage tabPageMain;
        private TabPage tabPageCommands;
        private TabPage tabPageMisc;
        private TabPage tabPageProspecting;
        private Button QuickSetAssistButton;
        private Button QuickSetCombatAIButton;

        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            lock (Program.bots)
            {
                foreach (var item in Program.bots)
                {
                    item.running = false;
                }
                Program.bots.Clear();
            }
            System.Threading.Thread.Sleep(500);
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// 
        /// </summary>
        private void InitializeComponent()
        {
            consoleText = new RichTextBox();
            ConsoleLabel = new Label();
            botStatusPanel = new Panel();
            MainTabPanel = new Panel();
            RenderModeLabel = new Label();
            AddBotInstanceButton = new Button();
            renderModeComboBox = new ComboBox();
            TestButton = new Button();
            UpdateMCButton = new Button();
            PauseAllButton = new Button();
            ReturnAndPauseButton = new Button();
            ClearConsoleButton = new Button();
            ResumeAllButton = new Button();
            OpenFolderButton = new Button();
            debugLabel = new Label();
            LoadSettingsButton = new Button();
            StopShipsButton = new Button();
            CloseAltsButton = new Button();
            CreateBotInstance = new Button();
            OpenAltsButton = new Button();
            SetAIAllButton = new Button();
            UseSuperitemButton = new Button();
            QuickSetCombatAIButton = new Button();
            QuickSetAssistButton = new Button();
            UnexploredGalsButton = new Button();
            AllowLootingButton = new Button();
            ResetProspectCooldownsButton = new Button();
            FireAtWillButton = new Button();
            ProsectableGalsButton = new Button();
            AllowCombatMovementButton = new Button();
            AutobrakeButton = new Button();
            AutoPilotAllButton = new Button();
            UndockButton = new Button();
            DockButton = new Button();
            btnToggleFCAmplifier = new Button();
            btnLayDrones = new Button();
            btnScoopOwnedDrones = new Button();
            btnEnableTravelAura = new Button();
            btnCombatAuras = new Button();
            tabControlUI = new TabControl();
            tabPageMain = new TabPage();
            tabPageCommands = new TabPage();
            CommandsTabPanel = new Panel();
            btnCommandAPToLeader = new Button();
            btnCommandAPToLeaderTarget = new Button();
            btnCommandSetPriorityTarget = new Button();
            btnCommandAPToLeaderTargetSpeedUp = new Button();
            btnCommandWarpAllExceptLeader = new Button();
            btnCommandUnsetPriorityTarget = new Button();
            btnCommandUnsetForcedGalaxy = new Button();
            btnCommandRoleBasedFormation = new Button();
            btnCommandF9 = new Button();
            btnCommandStopShipsInSameGalAsLeader = new Button();
            btnCommandGetToLeadersGal = new Button();
            btnCommandSetLeader = new Button();
            tabPageMisc = new TabPage();
            MiscTabPanel = new Panel();
            tabPageProspecting = new TabPage();
            ProspectingTabPanel = new Panel();
            OpenCommandsButton = new Button();
            MainTabPanel.SuspendLayout();
            tabControlUI.SuspendLayout();
            tabPageMain.SuspendLayout();
            tabPageCommands.SuspendLayout();
            CommandsTabPanel.SuspendLayout();
            tabPageMisc.SuspendLayout();
            tabPageProspecting.SuspendLayout();
            ProspectingTabPanel.SuspendLayout();
            SuspendLayout();
            // 
            // consoleText
            // 
            consoleText.AccessibleName = "ConsoleText";
            consoleText.BackColor = Color.FromArgb(64, 64, 64);
            consoleText.ForeColor = Color.GreenYellow;
            consoleText.Location = new Point(9, 9);
            consoleText.Margin = new Padding(3, 2, 3, 2);
            consoleText.Name = "consoleText";
            consoleText.ReadOnly = true;
            consoleText.Size = new Size(375, 525);
            consoleText.TabIndex = 0;
            consoleText.Text = "";
            consoleText.TextChanged += consoleText_TextChanged;
            // 
            // ConsoleLabel
            // 
            ConsoleLabel.AutoSize = true;
            ConsoleLabel.Location = new Point(150, 0);
            ConsoleLabel.Name = "ConsoleLabel";
            ConsoleLabel.Size = new Size(50, 15);
            ConsoleLabel.TabIndex = 0;
            ConsoleLabel.Text = "Console";
            // 
            // botStatusPanel
            // 
            botStatusPanel.BackColor = Color.FromArgb(64, 64, 64);
            botStatusPanel.BorderStyle = BorderStyle.Fixed3D;
            botStatusPanel.Location = new Point(390, 9);
            botStatusPanel.Margin = new Padding(3, 2, 3, 2);
            botStatusPanel.Name = "botStatusPanel";
            botStatusPanel.Padding = new Padding(1);
            botStatusPanel.Size = new Size(491, 525);
            botStatusPanel.TabIndex = 0;
            // 
            // MainTabPanel
            // 
            MainTabPanel.BackColor = SystemColors.Desktop;
            MainTabPanel.Controls.Add(RenderModeLabel);
            MainTabPanel.Controls.Add(AddBotInstanceButton);
            MainTabPanel.Controls.Add(renderModeComboBox);
            MainTabPanel.Controls.Add(TestButton);
            MainTabPanel.Controls.Add(UpdateMCButton);
            MainTabPanel.Controls.Add(PauseAllButton);
            MainTabPanel.Controls.Add(ReturnAndPauseButton);
            MainTabPanel.Controls.Add(ClearConsoleButton);
            MainTabPanel.Controls.Add(ResumeAllButton);
            MainTabPanel.Controls.Add(OpenFolderButton);
            MainTabPanel.Controls.Add(debugLabel);
            MainTabPanel.Controls.Add(LoadSettingsButton);
            MainTabPanel.Controls.Add(StopShipsButton);
            MainTabPanel.Controls.Add(CloseAltsButton);
            MainTabPanel.Controls.Add(CreateBotInstance);
            MainTabPanel.Controls.Add(OpenAltsButton);
            MainTabPanel.Controls.Add(SetAIAllButton);
            MainTabPanel.Location = new Point(0, 0);
            MainTabPanel.Margin = new Padding(3, 2, 3, 2);
            MainTabPanel.Name = "MainTabPanel";
            MainTabPanel.Size = new Size(355, 494);
            MainTabPanel.TabIndex = 0;
            MainTabPanel.Paint += panel1_Paint;
            // 
            // RenderModeLabel
            // 
            RenderModeLabel.AutoSize = true;
            RenderModeLabel.Location = new Point(10, 258);
            RenderModeLabel.Name = "RenderModeLabel";
            RenderModeLabel.Size = new Size(78, 15);
            RenderModeLabel.TabIndex = 31;
            RenderModeLabel.Text = "Render mode";
            // 
            // AddBotInstanceButton
            // 
            AddBotInstanceButton.BackColor = Color.DimGray;
            AddBotInstanceButton.FlatAppearance.BorderColor = SystemColors.ControlDarkDark;
            AddBotInstanceButton.FlatAppearance.CheckedBackColor = Color.White;
            AddBotInstanceButton.ForeColor = Color.White;
            AddBotInstanceButton.Location = new Point(10, 31);
            AddBotInstanceButton.Margin = new Padding(3, 2, 3, 2);
            AddBotInstanceButton.Name = "AddBotInstanceButton";
            AddBotInstanceButton.Size = new Size(342, 22);
            AddBotInstanceButton.TabIndex = 14;
            AddBotInstanceButton.Text = "Add a bot instance";
            AddBotInstanceButton.UseVisualStyleBackColor = false;
            AddBotInstanceButton.Click += button11_Click;
            // 
            // renderModeComboBox
            // 
            renderModeComboBox.FormattingEnabled = true;
            renderModeComboBox.Location = new Point(10, 275);
            renderModeComboBox.Margin = new Padding(3, 2, 3, 2);
            renderModeComboBox.Name = "renderModeComboBox";
            renderModeComboBox.Size = new Size(133, 23);
            renderModeComboBox.TabIndex = 30;
            // 
            // TestButton
            // 
            TestButton.BackColor = Color.DimGray;
            TestButton.FlatAppearance.BorderColor = SystemColors.ControlDarkDark;
            TestButton.FlatAppearance.CheckedBackColor = Color.White;
            TestButton.ForeColor = Color.White;
            TestButton.Location = new Point(10, 68);
            TestButton.Margin = new Padding(3, 2, 3, 2);
            TestButton.Name = "TestButton";
            TestButton.Size = new Size(82, 22);
            TestButton.TabIndex = 4;
            TestButton.Text = "Test";
            TestButton.UseVisualStyleBackColor = false;
            TestButton.Click += button_test_Click;
            // 
            // UpdateMCButton
            // 
            UpdateMCButton.BackColor = Color.DimGray;
            UpdateMCButton.FlatAppearance.BorderColor = SystemColors.ControlDarkDark;
            UpdateMCButton.FlatAppearance.CheckedBackColor = Color.White;
            UpdateMCButton.ForeColor = Color.White;
            UpdateMCButton.Location = new Point(10, 227);
            UpdateMCButton.Margin = new Padding(3, 2, 3, 2);
            UpdateMCButton.Name = "UpdateMCButton";
            UpdateMCButton.Size = new Size(204, 22);
            UpdateMCButton.TabIndex = 29;
            UpdateMCButton.Text = "Update MC prices";
            UpdateMCButton.UseVisualStyleBackColor = false;
            UpdateMCButton.Click += button25_Click;
            // 
            // PauseAllButton
            // 
            PauseAllButton.BackColor = Color.DimGray;
            PauseAllButton.FlatAppearance.BorderColor = SystemColors.ControlDarkDark;
            PauseAllButton.FlatAppearance.CheckedBackColor = Color.White;
            PauseAllButton.ForeColor = Color.White;
            PauseAllButton.Location = new Point(97, 68);
            PauseAllButton.Margin = new Padding(3, 2, 3, 2);
            PauseAllButton.Name = "PauseAllButton";
            PauseAllButton.Size = new Size(105, 22);
            PauseAllButton.TabIndex = 5;
            PauseAllButton.Text = "Pause all bots";
            PauseAllButton.UseVisualStyleBackColor = false;
            PauseAllButton.Click += button_pauseAll_Click;
            // 
            // ReturnAndPauseButton
            // 
            ReturnAndPauseButton.BackColor = Color.DimGray;
            ReturnAndPauseButton.FlatAppearance.BorderColor = SystemColors.ControlDarkDark;
            ReturnAndPauseButton.FlatAppearance.CheckedBackColor = Color.White;
            ReturnAndPauseButton.ForeColor = Color.White;
            ReturnAndPauseButton.Location = new Point(10, 201);
            ReturnAndPauseButton.Margin = new Padding(3, 2, 3, 2);
            ReturnAndPauseButton.Name = "ReturnAndPauseButton";
            ReturnAndPauseButton.Size = new Size(204, 22);
            ReturnAndPauseButton.TabIndex = 28;
            ReturnAndPauseButton.Text = "All return home and pause";
            ReturnAndPauseButton.UseVisualStyleBackColor = false;
            ReturnAndPauseButton.Click += button24_Click;
            // 
            // ClearConsoleButton
            // 
            ClearConsoleButton.BackColor = Color.DimGray;
            ClearConsoleButton.FlatAppearance.BorderColor = SystemColors.ControlDarkDark;
            ClearConsoleButton.FlatAppearance.CheckedBackColor = Color.White;
            ClearConsoleButton.ForeColor = Color.White;
            ClearConsoleButton.Location = new Point(109, 96);
            ClearConsoleButton.Margin = new Padding(3, 2, 3, 2);
            ClearConsoleButton.Name = "ClearConsoleButton";
            ClearConsoleButton.Size = new Size(93, 22);
            ClearConsoleButton.TabIndex = 6;
            ClearConsoleButton.Text = "Clear console";
            ClearConsoleButton.UseVisualStyleBackColor = false;
            ClearConsoleButton.Click += button4_clearConsole_Click;
            // 
            // ResumeAllButton
            // 
            ResumeAllButton.BackColor = Color.DimGray;
            ResumeAllButton.FlatAppearance.BorderColor = SystemColors.ControlDarkDark;
            ResumeAllButton.FlatAppearance.CheckedBackColor = Color.White;
            ResumeAllButton.ForeColor = Color.White;
            ResumeAllButton.Location = new Point(207, 68);
            ResumeAllButton.Margin = new Padding(3, 2, 3, 2);
            ResumeAllButton.Name = "ResumeAllButton";
            ResumeAllButton.Size = new Size(82, 22);
            ResumeAllButton.TabIndex = 10;
            ResumeAllButton.Text = "Resume all";
            ResumeAllButton.UseVisualStyleBackColor = false;
            ResumeAllButton.Click += button8_Click;
            // 
            // OpenFolderButton
            // 
            OpenFolderButton.BackColor = Color.DimGray;
            OpenFolderButton.FlatAppearance.BorderColor = SystemColors.ControlDarkDark;
            OpenFolderButton.FlatAppearance.CheckedBackColor = Color.White;
            OpenFolderButton.ForeColor = Color.White;
            OpenFolderButton.Location = new Point(226, 201);
            OpenFolderButton.Margin = new Padding(3, 2, 3, 2);
            OpenFolderButton.Name = "OpenFolderButton";
            OpenFolderButton.Size = new Size(98, 22);
            OpenFolderButton.TabIndex = 23;
            OpenFolderButton.Text = "Open folder";
            OpenFolderButton.UseVisualStyleBackColor = false;
            OpenFolderButton.Click += button19_Click;
            // 
            // debugLabel
            // 
            debugLabel.AutoSize = true;
            debugLabel.Location = new Point(10, 307);
            debugLabel.Name = "debugLabel";
            debugLabel.Size = new Size(69, 15);
            debugLabel.TabIndex = 11;
            debugLabel.Text = "debug label";
            // 
            // LoadSettingsButton
            // 
            LoadSettingsButton.BackColor = Color.DimGray;
            LoadSettingsButton.FlatAppearance.BorderColor = SystemColors.ControlDarkDark;
            LoadSettingsButton.FlatAppearance.CheckedBackColor = Color.White;
            LoadSettingsButton.ForeColor = Color.White;
            LoadSettingsButton.Location = new Point(10, 174);
            LoadSettingsButton.Margin = new Padding(3, 2, 3, 2);
            LoadSettingsButton.Name = "LoadSettingsButton";
            LoadSettingsButton.Size = new Size(204, 22);
            LoadSettingsButton.TabIndex = 22;
            LoadSettingsButton.Text = "Load settings for all";
            LoadSettingsButton.UseVisualStyleBackColor = false;
            LoadSettingsButton.Click += button2_Click;
            // 
            // StopShipsButton
            // 
            StopShipsButton.BackColor = Color.DimGray;
            StopShipsButton.FlatAppearance.BorderColor = SystemColors.ControlDarkDark;
            StopShipsButton.FlatAppearance.CheckedBackColor = Color.White;
            StopShipsButton.ForeColor = Color.White;
            StopShipsButton.Location = new Point(10, 96);
            StopShipsButton.Margin = new Padding(3, 2, 3, 2);
            StopShipsButton.Name = "StopShipsButton";
            StopShipsButton.Size = new Size(93, 22);
            StopShipsButton.TabIndex = 12;
            StopShipsButton.Text = "Stop all ships";
            StopShipsButton.UseVisualStyleBackColor = false;
            StopShipsButton.Click += button9_stopAllShips_Click;
            // 
            // CloseAltsButton
            // 
            CloseAltsButton.BackColor = Color.DimGray;
            CloseAltsButton.FlatAppearance.BorderColor = SystemColors.ControlDarkDark;
            CloseAltsButton.FlatAppearance.CheckedBackColor = Color.White;
            CloseAltsButton.ForeColor = Color.White;
            CloseAltsButton.Location = new Point(226, 174);
            CloseAltsButton.Margin = new Padding(3, 2, 3, 2);
            CloseAltsButton.Name = "CloseAltsButton";
            CloseAltsButton.Size = new Size(98, 22);
            CloseAltsButton.TabIndex = 21;
            CloseAltsButton.Text = "Close alts";
            CloseAltsButton.UseVisualStyleBackColor = false;
            CloseAltsButton.Click += button18_Click;
            // 
            // CreateBotInstance
            // 
            CreateBotInstance.BackColor = Color.DimGray;
            CreateBotInstance.FlatAppearance.BorderColor = SystemColors.ControlDarkDark;
            CreateBotInstance.FlatAppearance.CheckedBackColor = Color.White;
            CreateBotInstance.ForeColor = Color.White;
            CreateBotInstance.Location = new Point(10, 6);
            CreateBotInstance.Margin = new Padding(3, 2, 3, 2);
            CreateBotInstance.Name = "CreateBotInstance";
            CreateBotInstance.Size = new Size(342, 22);
            CreateBotInstance.TabIndex = 13;
            CreateBotInstance.Text = "Create bot instances for unlinked processes";
            CreateBotInstance.UseVisualStyleBackColor = false;
            CreateBotInstance.Click += button10_Click;
            // 
            // OpenAltsButton
            // 
            OpenAltsButton.BackColor = Color.DimGray;
            OpenAltsButton.FlatAppearance.BorderColor = SystemColors.ControlDarkDark;
            OpenAltsButton.FlatAppearance.CheckedBackColor = Color.White;
            OpenAltsButton.ForeColor = Color.White;
            OpenAltsButton.Location = new Point(226, 148);
            OpenAltsButton.Margin = new Padding(3, 2, 3, 2);
            OpenAltsButton.Name = "OpenAltsButton";
            OpenAltsButton.Size = new Size(98, 22);
            OpenAltsButton.TabIndex = 19;
            OpenAltsButton.Text = "Open alts";
            OpenAltsButton.UseVisualStyleBackColor = false;
            OpenAltsButton.Click += button16_Click;
            // 
            // SetAIAllButton
            // 
            SetAIAllButton.BackColor = Color.DimGray;
            SetAIAllButton.FlatAppearance.BorderColor = SystemColors.ControlDarkDark;
            SetAIAllButton.FlatAppearance.CheckedBackColor = Color.White;
            SetAIAllButton.ForeColor = Color.White;
            SetAIAllButton.Location = new Point(207, 94);
            SetAIAllButton.Margin = new Padding(3, 2, 3, 2);
            SetAIAllButton.Name = "SetAIAllButton";
            SetAIAllButton.Size = new Size(93, 22);
            SetAIAllButton.TabIndex = 15;
            SetAIAllButton.Text = "Set AI for all";
            SetAIAllButton.UseVisualStyleBackColor = false;
            SetAIAllButton.Click += button12_Click;
            // 
            // UseSuperitemButton
            // 
            UseSuperitemButton.BackColor = Color.DimGray;
            UseSuperitemButton.FlatAppearance.BorderColor = SystemColors.ControlDarkDark;
            UseSuperitemButton.FlatAppearance.CheckedBackColor = Color.White;
            UseSuperitemButton.ForeColor = Color.White;
            UseSuperitemButton.Location = new Point(190, 330);
            UseSuperitemButton.Margin = new Padding(3, 2, 3, 2);
            UseSuperitemButton.Name = "UseSuperitemButton";
            UseSuperitemButton.Size = new Size(150, 22);
            UseSuperitemButton.TabIndex = 32;
            UseSuperitemButton.Text = "Use superitems";
            UseSuperitemButton.UseVisualStyleBackColor = false;
            UseSuperitemButton.Click += UseSuperitem_Click;
            // 
            // QuickSetCombatAIButton
            // 
            QuickSetCombatAIButton.BackColor = Color.DimGray;
            QuickSetCombatAIButton.ForeColor = Color.White;
            QuickSetCombatAIButton.Location = new Point(321, 539);
            QuickSetCombatAIButton.Name = "QuickSetCombatAIButton";
            QuickSetCombatAIButton.Size = new Size(150, 30);
            QuickSetCombatAIButton.TabIndex = 7;
            QuickSetCombatAIButton.Text = "Set Combat AI by Role";
            QuickSetCombatAIButton.UseVisualStyleBackColor = false;
            QuickSetCombatAIButton.Click += btnSetCombatAiByRole_Click;
            // 
            // QuickSetAssistButton
            // 
            QuickSetAssistButton.BackColor = Color.DimGray;
            QuickSetAssistButton.ForeColor = Color.White;
            QuickSetAssistButton.Location = new Point(165, 539);
            QuickSetAssistButton.Name = "QuickSetAssistButton";
            QuickSetAssistButton.Size = new Size(150, 30);
            QuickSetAssistButton.TabIndex = 6;
            QuickSetAssistButton.Text = "ALL AI_ASSIST";
            QuickSetAssistButton.UseVisualStyleBackColor = false;
            QuickSetAssistButton.Click += btnAllAiAssist_Click;
            // 
            // UnexploredGalsButton
            // 
            UnexploredGalsButton.BackColor = Color.DimGray;
            UnexploredGalsButton.FlatAppearance.BorderColor = SystemColors.ControlDarkDark;
            UnexploredGalsButton.FlatAppearance.CheckedBackColor = Color.White;
            UnexploredGalsButton.ForeColor = Color.White;
            UnexploredGalsButton.Location = new Point(191, 5);
            UnexploredGalsButton.Margin = new Padding(3, 2, 3, 2);
            UnexploredGalsButton.Name = "UnexploredGalsButton";
            UnexploredGalsButton.Size = new Size(158, 22);
            UnexploredGalsButton.TabIndex = 7;
            UnexploredGalsButton.Text = "Unexplored gals left";
            UnexploredGalsButton.UseVisualStyleBackColor = false;
            UnexploredGalsButton.Click += button5_unexploredGalaxiesLeft_Click;
            // 
            // AllowLootingButton
            // 
            AllowLootingButton.BackColor = Color.DimGray;
            AllowLootingButton.FlatAppearance.BorderColor = SystemColors.ControlDarkDark;
            AllowLootingButton.FlatAppearance.CheckedBackColor = Color.White;
            AllowLootingButton.ForeColor = Color.White;
            AllowLootingButton.Location = new Point(190, 408);
            AllowLootingButton.Margin = new Padding(3, 2, 3, 2);
            AllowLootingButton.Name = "AllowLootingButton";
            AllowLootingButton.Size = new Size(150, 22);
            AllowLootingButton.TabIndex = 26;
            AllowLootingButton.Text = "Allow looting";
            AllowLootingButton.UseVisualStyleBackColor = false;
            AllowLootingButton.Click += button22_Click;
            // 
            // ResetProspectCooldownsButton
            // 
            ResetProspectCooldownsButton.BackColor = Color.DimGray;
            ResetProspectCooldownsButton.FlatAppearance.BorderColor = SystemColors.ControlDarkDark;
            ResetProspectCooldownsButton.FlatAppearance.CheckedBackColor = Color.White;
            ResetProspectCooldownsButton.ForeColor = Color.White;
            ResetProspectCooldownsButton.Location = new Point(23, 31);
            ResetProspectCooldownsButton.Margin = new Padding(3, 2, 3, 2);
            ResetProspectCooldownsButton.Name = "ResetProspectCooldownsButton";
            ResetProspectCooldownsButton.Size = new Size(204, 22);
            ResetProspectCooldownsButton.TabIndex = 8;
            ResetProspectCooldownsButton.Text = "Reset prospecting cooldowns";
            ResetProspectCooldownsButton.UseVisualStyleBackColor = false;
            ResetProspectCooldownsButton.Click += button6_resetProspectingCooldowns_Click;
            // 
            // FireAtWillButton
            // 
            FireAtWillButton.BackColor = Color.DimGray;
            FireAtWillButton.FlatAppearance.BorderColor = SystemColors.ControlDarkDark;
            FireAtWillButton.FlatAppearance.CheckedBackColor = Color.White;
            FireAtWillButton.ForeColor = Color.White;
            FireAtWillButton.Location = new Point(190, 232);
            FireAtWillButton.Margin = new Padding(3, 2, 3, 2);
            FireAtWillButton.Name = "FireAtWillButton";
            FireAtWillButton.Size = new Size(150, 22);
            FireAtWillButton.TabIndex = 25;
            FireAtWillButton.Text = "Fire at will";
            FireAtWillButton.UseVisualStyleBackColor = false;
            FireAtWillButton.Click += button21_Click;
            // 
            // ProsectableGalsButton
            // 
            ProsectableGalsButton.BackColor = Color.DimGray;
            ProsectableGalsButton.FlatAppearance.BorderColor = SystemColors.ControlDarkDark;
            ProsectableGalsButton.FlatAppearance.CheckedBackColor = Color.White;
            ProsectableGalsButton.ForeColor = Color.White;
            ProsectableGalsButton.Location = new Point(23, 5);
            ProsectableGalsButton.Margin = new Padding(3, 2, 3, 2);
            ProsectableGalsButton.Name = "ProsectableGalsButton";
            ProsectableGalsButton.Size = new Size(152, 22);
            ProsectableGalsButton.TabIndex = 9;
            ProsectableGalsButton.Text = "Prospectable gals left";
            ProsectableGalsButton.UseVisualStyleBackColor = false;
            ProsectableGalsButton.Click += button7_prospectableGalsLeft_Click;
            // 
            // AllowCombatMovementButton
            // 
            AllowCombatMovementButton.BackColor = Color.DimGray;
            AllowCombatMovementButton.FlatAppearance.BorderColor = SystemColors.ControlDarkDark;
            AllowCombatMovementButton.FlatAppearance.CheckedBackColor = Color.White;
            AllowCombatMovementButton.ForeColor = Color.White;
            AllowCombatMovementButton.Location = new Point(190, 382);
            AllowCombatMovementButton.Margin = new Padding(3, 2, 3, 2);
            AllowCombatMovementButton.Name = "AllowCombatMovementButton";
            AllowCombatMovementButton.Size = new Size(150, 22);
            AllowCombatMovementButton.TabIndex = 24;
            AllowCombatMovementButton.Text = "Allow combat movement";
            AllowCombatMovementButton.UseVisualStyleBackColor = false;
            AllowCombatMovementButton.Click += button20_Click;
            // 
            // AutobrakeButton
            // 
            AutobrakeButton.BackColor = Color.DimGray;
            AutobrakeButton.FlatAppearance.BorderColor = SystemColors.ControlDarkDark;
            AutobrakeButton.FlatAppearance.CheckedBackColor = Color.White;
            AutobrakeButton.ForeColor = Color.White;
            AutobrakeButton.Location = new Point(190, 258);
            AutobrakeButton.Margin = new Padding(3, 2, 3, 2);
            AutobrakeButton.Name = "AutobrakeButton";
            AutobrakeButton.Size = new Size(150, 22);
            AutobrakeButton.TabIndex = 20;
            AutobrakeButton.Text = "Auto brake";
            AutobrakeButton.UseVisualStyleBackColor = false;
            AutobrakeButton.Click += button17_Click;
            // 
            // AutoPilotAllButton
            // 
            AutoPilotAllButton.BackColor = Color.DimGray;
            AutoPilotAllButton.FlatAppearance.BorderColor = SystemColors.ControlDarkDark;
            AutoPilotAllButton.FlatAppearance.CheckedBackColor = Color.White;
            AutoPilotAllButton.ForeColor = Color.White;
            AutoPilotAllButton.Location = new Point(190, 458);
            AutoPilotAllButton.Margin = new Padding(3, 2, 3, 2);
            AutoPilotAllButton.Name = "AutoPilotAllButton";
            AutoPilotAllButton.Size = new Size(150, 22);
            AutoPilotAllButton.TabIndex = 16;
            AutoPilotAllButton.Text = "Autopilot all to";
            AutoPilotAllButton.UseVisualStyleBackColor = false;
            AutoPilotAllButton.Click += button13_Click;
            // 
            // UndockButton
            // 
            UndockButton.BackColor = Color.DimGray;
            UndockButton.FlatAppearance.BorderColor = SystemColors.ControlDarkDark;
            UndockButton.FlatAppearance.CheckedBackColor = Color.White;
            UndockButton.ForeColor = Color.White;
            UndockButton.Location = new Point(267, 356);
            UndockButton.Margin = new Padding(3, 2, 3, 2);
            UndockButton.Name = "UndockButton";
            UndockButton.Size = new Size(73, 22);
            UndockButton.TabIndex = 18;
            UndockButton.Text = "Undock";
            UndockButton.UseVisualStyleBackColor = false;
            UndockButton.Click += button15_Click;
            // 
            // DockButton
            // 
            DockButton.BackColor = Color.DimGray;
            DockButton.FlatAppearance.BorderColor = SystemColors.ControlDarkDark;
            DockButton.FlatAppearance.CheckedBackColor = Color.White;
            DockButton.ForeColor = Color.White;
            DockButton.Location = new Point(190, 356);
            DockButton.Margin = new Padding(3, 2, 3, 2);
            DockButton.Name = "DockButton";
            DockButton.Size = new Size(74, 22);
            DockButton.TabIndex = 17;
            DockButton.Text = "Dock";
            DockButton.UseVisualStyleBackColor = false;
            DockButton.Click += button14_Click;
            // 
            // btnToggleFCAmplifier
            // 
            btnToggleFCAmplifier.BackColor = Color.DimGray;
            btnToggleFCAmplifier.FlatAppearance.BorderColor = SystemColors.ControlDarkDark;
            btnToggleFCAmplifier.FlatAppearance.CheckedBackColor = Color.White;
            btnToggleFCAmplifier.ForeColor = Color.White;
            btnToggleFCAmplifier.Location = new Point(190, 170);
            btnToggleFCAmplifier.Name = "btnToggleFCAmplifier";
            btnToggleFCAmplifier.Size = new Size(150, 30);
            btnToggleFCAmplifier.TabIndex = 1;
            btnToggleFCAmplifier.Text = "FC Amplifier: OFF";
            btnToggleFCAmplifier.UseVisualStyleBackColor = false;
            btnToggleFCAmplifier.Click += btnToggleFCAmplifier_Click;
            // 
            // btnLayDrones
            // 
            btnLayDrones.BackColor = Color.DimGray;
            btnLayDrones.FlatAppearance.BorderColor = SystemColors.ControlDarkDark;
            btnLayDrones.FlatAppearance.CheckedBackColor = Color.White;
            btnLayDrones.ForeColor = Color.White;
            btnLayDrones.Location = new Point(190, 10);
            btnLayDrones.Name = "btnLayDrones";
            btnLayDrones.Size = new Size(150, 30);
            btnLayDrones.TabIndex = 2;
            btnLayDrones.Text = "Lay Drones";
            btnLayDrones.UseVisualStyleBackColor = false;
            btnLayDrones.Click += btnLayDrones_Click;
            // 
            // btnScoopOwnedDrones
            // 
            btnScoopOwnedDrones.BackColor = Color.DimGray;
            btnScoopOwnedDrones.FlatAppearance.BorderColor = SystemColors.ControlDarkDark;
            btnScoopOwnedDrones.FlatAppearance.CheckedBackColor = Color.White;
            btnScoopOwnedDrones.ForeColor = Color.White;
            btnScoopOwnedDrones.Location = new Point(190, 50);
            btnScoopOwnedDrones.Name = "btnScoopOwnedDrones";
            btnScoopOwnedDrones.Size = new Size(150, 30);
            btnScoopOwnedDrones.TabIndex = 3;
            btnScoopOwnedDrones.Text = "Scoop Owned Drones";
            btnScoopOwnedDrones.UseVisualStyleBackColor = false;
            btnScoopOwnedDrones.Click += btnScoopOwnedDrones_Click;
            // 
            // btnEnableTravelAura
            // 
            btnEnableTravelAura.BackColor = Color.DimGray;
            btnEnableTravelAura.FlatAppearance.BorderColor = SystemColors.ControlDarkDark;
            btnEnableTravelAura.FlatAppearance.CheckedBackColor = Color.White;
            btnEnableTravelAura.ForeColor = Color.White;
            btnEnableTravelAura.Location = new Point(190, 130);
            btnEnableTravelAura.Name = "btnEnableTravelAura";
            btnEnableTravelAura.Size = new Size(150, 30);
            btnEnableTravelAura.TabIndex = 4;
            btnEnableTravelAura.Text = "Enable Travel Aura";
            btnEnableTravelAura.UseVisualStyleBackColor = false;
            btnEnableTravelAura.Click += btnEnableTravelAura_Click;
            // 
            // btnCombatAuras
            // 
            btnCombatAuras.BackColor = Color.DimGray;
            btnCombatAuras.FlatAppearance.BorderColor = SystemColors.ControlDarkDark;
            btnCombatAuras.FlatAppearance.CheckedBackColor = Color.White;
            btnCombatAuras.ForeColor = Color.White;
            btnCombatAuras.Location = new Point(190, 90);
            btnCombatAuras.Name = "btnCombatAuras";
            btnCombatAuras.Size = new Size(150, 30);
            btnCombatAuras.TabIndex = 5;
            btnCombatAuras.Text = "Combat Auras";
            btnCombatAuras.UseVisualStyleBackColor = false;
            btnCombatAuras.Click += btnCombatAuras_Click;
            // 
            // tabControlUI
            // 
            tabControlUI.Controls.Add(tabPageMain);
            tabControlUI.Controls.Add(tabPageCommands);
            tabControlUI.Controls.Add(tabPageMisc);
            tabControlUI.Controls.Add(tabPageProspecting);
            tabControlUI.Location = new Point(887, 12);
            tabControlUI.Name = "tabControlUI";
            tabControlUI.SelectedIndex = 0;
            tabControlUI.Size = new Size(363, 522);
            tabControlUI.TabIndex = 3;
            // 
            // tabPageMain
            // 
            tabPageMain.Controls.Add(MainTabPanel);
            tabPageMain.Location = new Point(4, 24);
            tabPageMain.Name = "tabPageMain";
            tabPageMain.Padding = new Padding(3);
            tabPageMain.Size = new Size(355, 494);
            tabPageMain.TabIndex = 1;
            tabPageMain.Text = "Main";
            tabPageMain.UseVisualStyleBackColor = true;
            tabPageMain.Click += tabPageMain_Click;
            // 
            // tabPageCommands
            // 
            tabPageCommands.Controls.Add(CommandsTabPanel);
            tabPageCommands.Location = new Point(4, 24);
            tabPageCommands.Name = "tabPageCommands";
            tabPageCommands.Padding = new Padding(3);
            tabPageCommands.Size = new Size(355, 494);
            tabPageCommands.TabIndex = 2;
            tabPageCommands.Text = "Commands";
            tabPageCommands.UseVisualStyleBackColor = true;
            // 
            // CommandsTabPanel
            // 
            CommandsTabPanel.BackColor = SystemColors.Desktop;
            CommandsTabPanel.Controls.Add(FireAtWillButton);
            CommandsTabPanel.Controls.Add(AutobrakeButton);
            CommandsTabPanel.Controls.Add(AutoPilotAllButton);
            CommandsTabPanel.Controls.Add(UndockButton);
            CommandsTabPanel.Controls.Add(DockButton);
            CommandsTabPanel.Controls.Add(AllowCombatMovementButton);
            CommandsTabPanel.Controls.Add(AllowLootingButton);
            CommandsTabPanel.Controls.Add(btnToggleFCAmplifier);
            CommandsTabPanel.Controls.Add(btnLayDrones);
            CommandsTabPanel.Controls.Add(btnScoopOwnedDrones);
            CommandsTabPanel.Controls.Add(btnEnableTravelAura);
            CommandsTabPanel.Controls.Add(btnCombatAuras);
            CommandsTabPanel.Controls.Add(btnCommandAPToLeader);
            CommandsTabPanel.Controls.Add(btnCommandAPToLeaderTarget);
            CommandsTabPanel.Controls.Add(btnCommandSetPriorityTarget);
            CommandsTabPanel.Controls.Add(btnCommandAPToLeaderTargetSpeedUp);
            CommandsTabPanel.Controls.Add(btnCommandWarpAllExceptLeader);
            CommandsTabPanel.Controls.Add(btnCommandUnsetPriorityTarget);
            CommandsTabPanel.Controls.Add(btnCommandUnsetForcedGalaxy);
            CommandsTabPanel.Controls.Add(btnCommandRoleBasedFormation);
            CommandsTabPanel.Controls.Add(btnCommandF9);
            CommandsTabPanel.Controls.Add(btnCommandStopShipsInSameGalAsLeader);
            CommandsTabPanel.Controls.Add(btnCommandGetToLeadersGal);
            CommandsTabPanel.Controls.Add(btnCommandSetLeader);
            CommandsTabPanel.Controls.Add(UseSuperitemButton);
            CommandsTabPanel.Location = new Point(0, 0);
            CommandsTabPanel.Margin = new Padding(3, 2, 3, 2);
            CommandsTabPanel.Name = "CommandsTabPanel";
            CommandsTabPanel.Size = new Size(355, 494);
            CommandsTabPanel.TabIndex = 0;
            // 
            // btnCommandAPToLeader
            // 
            btnCommandAPToLeader.BackColor = Color.DimGray;
            btnCommandAPToLeader.ForeColor = Color.White;
            btnCommandAPToLeader.Location = new Point(10, 10);
            btnCommandAPToLeader.Name = "btnCommandAPToLeader";
            btnCommandAPToLeader.Size = new Size(150, 30);
            btnCommandAPToLeader.TabIndex = 0;
            btnCommandAPToLeader.Text = "AP To Leader";
            btnCommandAPToLeader.UseVisualStyleBackColor = false;
            btnCommandAPToLeader.Click += btnCommandAPToLeader_Click;
            // 
            // btnCommandAPToLeaderTarget
            // 
            btnCommandAPToLeaderTarget.BackColor = Color.DimGray;
            btnCommandAPToLeaderTarget.ForeColor = Color.White;
            btnCommandAPToLeaderTarget.Location = new Point(10, 50);
            btnCommandAPToLeaderTarget.Name = "btnCommandAPToLeaderTarget";
            btnCommandAPToLeaderTarget.Size = new Size(150, 30);
            btnCommandAPToLeaderTarget.TabIndex = 1;
            btnCommandAPToLeaderTarget.Text = "AP To Leader Target";
            btnCommandAPToLeaderTarget.UseVisualStyleBackColor = false;
            btnCommandAPToLeaderTarget.Click += btnCommandAPToLeaderTarget_Click;
            // 
            // btnCommandSetPriorityTarget
            // 
            btnCommandSetPriorityTarget.BackColor = Color.DimGray;
            btnCommandSetPriorityTarget.ForeColor = Color.White;
            btnCommandSetPriorityTarget.Location = new Point(10, 90);
            btnCommandSetPriorityTarget.Name = "btnCommandSetPriorityTarget";
            btnCommandSetPriorityTarget.Size = new Size(150, 30);
            btnCommandSetPriorityTarget.TabIndex = 2;
            btnCommandSetPriorityTarget.Text = "Set Priority Target";
            btnCommandSetPriorityTarget.UseVisualStyleBackColor = false;
            btnCommandSetPriorityTarget.Click += btnCommandSetPriorityTarget_Click;
            // 
            // btnCommandAPToLeaderTargetSpeedUp
            // 
            btnCommandAPToLeaderTargetSpeedUp.BackColor = Color.DimGray;
            btnCommandAPToLeaderTargetSpeedUp.ForeColor = Color.White;
            btnCommandAPToLeaderTargetSpeedUp.Location = new Point(10, 130);
            btnCommandAPToLeaderTargetSpeedUp.Name = "btnCommandAPToLeaderTargetSpeedUp";
            btnCommandAPToLeaderTargetSpeedUp.Size = new Size(150, 30);
            btnCommandAPToLeaderTargetSpeedUp.TabIndex = 3;
            btnCommandAPToLeaderTargetSpeedUp.Text = "AP to Leader Target + Speed";
            btnCommandAPToLeaderTargetSpeedUp.UseVisualStyleBackColor = false;
            btnCommandAPToLeaderTargetSpeedUp.Click += btnCommandAPToLeaderTargetSpeedUp_Click;
            // 
            // btnCommandWarpAllExceptLeader
            // 
            btnCommandWarpAllExceptLeader.BackColor = Color.DimGray;
            btnCommandWarpAllExceptLeader.ForeColor = Color.White;
            btnCommandWarpAllExceptLeader.Location = new Point(10, 170);
            btnCommandWarpAllExceptLeader.Name = "btnCommandWarpAllExceptLeader";
            btnCommandWarpAllExceptLeader.Size = new Size(150, 30);
            btnCommandWarpAllExceptLeader.TabIndex = 4;
            btnCommandWarpAllExceptLeader.Text = "Warp All Except Leader";
            btnCommandWarpAllExceptLeader.UseVisualStyleBackColor = false;
            btnCommandWarpAllExceptLeader.Click += btnCommandWarpAllExceptLeader_Click;
            // 
            // btnCommandUnsetPriorityTarget
            // 
            btnCommandUnsetPriorityTarget.BackColor = Color.DimGray;
            btnCommandUnsetPriorityTarget.ForeColor = Color.White;
            btnCommandUnsetPriorityTarget.Location = new Point(10, 210);
            btnCommandUnsetPriorityTarget.Name = "btnCommandUnsetPriorityTarget";
            btnCommandUnsetPriorityTarget.Size = new Size(150, 30);
            btnCommandUnsetPriorityTarget.TabIndex = 5;
            btnCommandUnsetPriorityTarget.Text = "Unset Priority Target";
            btnCommandUnsetPriorityTarget.UseVisualStyleBackColor = false;
            btnCommandUnsetPriorityTarget.Click += btnCommandUnsetPriorityTarget_Click;
            // 
            // btnCommandUnsetForcedGalaxy
            // 
            btnCommandUnsetForcedGalaxy.BackColor = Color.DimGray;
            btnCommandUnsetForcedGalaxy.ForeColor = Color.White;
            btnCommandUnsetForcedGalaxy.Location = new Point(10, 250);
            btnCommandUnsetForcedGalaxy.Name = "btnCommandUnsetForcedGalaxy";
            btnCommandUnsetForcedGalaxy.Size = new Size(150, 30);
            btnCommandUnsetForcedGalaxy.TabIndex = 6;
            btnCommandUnsetForcedGalaxy.Text = "Unset Forced Galaxy";
            btnCommandUnsetForcedGalaxy.UseVisualStyleBackColor = false;
            btnCommandUnsetForcedGalaxy.Click += btnCommandUnsetForcedGalaxy_Click;
            // 
            // btnCommandRoleBasedFormation
            // 
            btnCommandRoleBasedFormation.BackColor = Color.DimGray;
            btnCommandRoleBasedFormation.ForeColor = Color.White;
            btnCommandRoleBasedFormation.Location = new Point(10, 290);
            btnCommandRoleBasedFormation.Name = "btnCommandRoleBasedFormation";
            btnCommandRoleBasedFormation.Size = new Size(150, 30);
            btnCommandRoleBasedFormation.TabIndex = 7;
            btnCommandRoleBasedFormation.Text = "Role-Based Formation";
            btnCommandRoleBasedFormation.UseVisualStyleBackColor = false;
            btnCommandRoleBasedFormation.Click += btnCommandRoleBasedFormation_Click;
            // 
            // btnCommandF9
            // 
            btnCommandF9.BackColor = Color.DimGray;
            btnCommandF9.ForeColor = Color.White;
            btnCommandF9.Location = new Point(10, 330);
            btnCommandF9.Name = "btnCommandF9";
            btnCommandF9.Size = new Size(150, 30);
            btnCommandF9.TabIndex = 8;
            btnCommandF9.Text = "F9 Command";
            btnCommandF9.UseVisualStyleBackColor = false;
            btnCommandF9.Click += btnCommandF9_Click;
            // 
            // btnCommandStopShipsInSameGalAsLeader
            // 
            btnCommandStopShipsInSameGalAsLeader.BackColor = Color.DimGray;
            btnCommandStopShipsInSameGalAsLeader.ForeColor = Color.White;
            btnCommandStopShipsInSameGalAsLeader.Location = new Point(10, 370);
            btnCommandStopShipsInSameGalAsLeader.Name = "btnCommandStopShipsInSameGalAsLeader";
            btnCommandStopShipsInSameGalAsLeader.Size = new Size(150, 30);
            btnCommandStopShipsInSameGalAsLeader.TabIndex = 9;
            btnCommandStopShipsInSameGalAsLeader.Text = "Stop Ships in Leader's Gal";
            btnCommandStopShipsInSameGalAsLeader.UseVisualStyleBackColor = false;
            btnCommandStopShipsInSameGalAsLeader.Click += btnCommandStopShipsInSameGalAsLeader_Click;
            // 
            // btnCommandGetToLeadersGal
            // 
            btnCommandGetToLeadersGal.BackColor = Color.DimGray;
            btnCommandGetToLeadersGal.ForeColor = Color.White;
            btnCommandGetToLeadersGal.Location = new Point(10, 410);
            btnCommandGetToLeadersGal.Name = "btnCommandGetToLeadersGal";
            btnCommandGetToLeadersGal.Size = new Size(150, 30);
            btnCommandGetToLeadersGal.TabIndex = 10;
            btnCommandGetToLeadersGal.Text = "Get to Leader's Gal";
            btnCommandGetToLeadersGal.UseVisualStyleBackColor = false;
            btnCommandGetToLeadersGal.Click += btnCommandGetToLeadersGal_Click;
            // 
            // btnCommandSetLeader
            // 
            btnCommandSetLeader.BackColor = Color.DimGray;
            btnCommandSetLeader.ForeColor = Color.White;
            btnCommandSetLeader.Location = new Point(10, 450);
            btnCommandSetLeader.Name = "btnCommandSetLeader";
            btnCommandSetLeader.Size = new Size(150, 30);
            btnCommandSetLeader.TabIndex = 11;
            btnCommandSetLeader.Text = "Set Leader";
            btnCommandSetLeader.UseVisualStyleBackColor = false;
            btnCommandSetLeader.Click += btnCommandSetLeader_Click;
            // 
            // tabPageMisc
            // 
            tabPageMisc.Controls.Add(MiscTabPanel);
            tabPageMisc.Location = new Point(4, 24);
            tabPageMisc.Name = "tabPageMisc";
            tabPageMisc.Padding = new Padding(3);
            tabPageMisc.Size = new Size(355, 494);
            tabPageMisc.TabIndex = 3;
            tabPageMisc.Text = "Misc";
            tabPageMisc.UseVisualStyleBackColor = true;
            // 
            // MiscTabPanel
            // 
            MiscTabPanel.BackColor = SystemColors.Desktop;
            MiscTabPanel.Location = new Point(0, 0);
            MiscTabPanel.Margin = new Padding(3, 2, 3, 2);
            MiscTabPanel.Name = "MiscTabPanel";
            MiscTabPanel.Size = new Size(355, 494);
            MiscTabPanel.TabIndex = 0;
            // 
            // tabPageProspecting
            // 
            tabPageProspecting.Controls.Add(ProspectingTabPanel);
            tabPageProspecting.Location = new Point(4, 24);
            tabPageProspecting.Name = "tabPageProspecting";
            tabPageProspecting.Padding = new Padding(3);
            tabPageProspecting.Size = new Size(355, 494);
            tabPageProspecting.TabIndex = 4;
            tabPageProspecting.Text = "Prospecting";
            tabPageProspecting.UseVisualStyleBackColor = true;
            // 
            // ProspectingTabPanel
            // 
            ProspectingTabPanel.BackColor = SystemColors.Desktop;
            ProspectingTabPanel.Controls.Add(ResetProspectCooldownsButton);
            ProspectingTabPanel.Controls.Add(ProsectableGalsButton);
            ProspectingTabPanel.Controls.Add(UnexploredGalsButton);
            ProspectingTabPanel.Location = new Point(0, 0);
            ProspectingTabPanel.Margin = new Padding(3, 2, 3, 2);
            ProspectingTabPanel.Name = "ProspectingTabPanel";
            ProspectingTabPanel.Size = new Size(355, 494);
            ProspectingTabPanel.TabIndex = 0;
            // 
            // OpenCommandsButton
            // 
            OpenCommandsButton.BackColor = Color.DimGray;
            OpenCommandsButton.ForeColor = Color.White;
            OpenCommandsButton.Location = new Point(9, 539);
            OpenCommandsButton.Name = "OpenCommandsButton";
            OpenCommandsButton.Size = new Size(150, 30);
            OpenCommandsButton.TabIndex = 5;
            OpenCommandsButton.Text = "Open Commands";
            OpenCommandsButton.UseVisualStyleBackColor = false;
            OpenCommandsButton.Click += btnOpenCommands_Click;
            // 
            // BotWindow
            // 
            AutoScaleMode = AutoScaleMode.None;
            AutoScroll = true;
            AutoSize = true;
            AutoSizeMode = AutoSizeMode.GrowAndShrink;
            BackColor = SystemColors.InactiveCaptionText;
            ClientSize = new Size(1292, 664);
            Controls.Add(QuickSetCombatAIButton);
            Controls.Add(ConsoleLabel);
            Controls.Add(QuickSetAssistButton);
            Controls.Add(consoleText);
            Controls.Add(OpenCommandsButton);
            Controls.Add(tabControlUI);
            Controls.Add(botStatusPanel);
            ForeColor = Color.Aqua;
            Margin = new Padding(3, 2, 3, 2);
            MaximumSize = new Size(87501, 75009);
            Name = "BotWindow";
            Text = "SS bot";
            FormClosing += BotWindow_FormClosing;
            Load += Form1_Load;
            MainTabPanel.ResumeLayout(false);
            MainTabPanel.PerformLayout();
            tabControlUI.ResumeLayout(false);
            tabPageMain.ResumeLayout(false);
            tabPageCommands.ResumeLayout(false);
            CommandsTabPanel.ResumeLayout(false);
            tabPageMisc.ResumeLayout(false);
            tabPageProspecting.ResumeLayout(false);
            ProspectingTabPanel.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button CreateBotInstance;
        private Button OpenCommandsButton;
    }
}