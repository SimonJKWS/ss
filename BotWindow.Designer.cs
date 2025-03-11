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
        private System.Windows.Forms.Button btnToggleFCAmplifier;
        private System.Windows.Forms.Button btnLayDrones;
        private System.Windows.Forms.Button btnScoopOwnedDrones;
        private System.Windows.Forms.Button btnEnableTravelAura;
        private System.Windows.Forms.Button btnCombatAuras;
        private System.Windows.Forms.Button btnCommandAPToLeader;
        private System.Windows.Forms.Button btnCommandAPToLeaderTarget;
        private System.Windows.Forms.Button btnCommandSetPriorityTarget;
        private System.Windows.Forms.Button btnCommandAPToLeaderTargetSpeedUp;
        private System.Windows.Forms.Button btnCommandWarpAllExceptLeader;
        private System.Windows.Forms.Button btnCommandUnsetPriorityTarget;
        private System.Windows.Forms.Button btnCommandUnsetForcedGalaxy;
        private System.Windows.Forms.Button btnCommandRoleBasedFormation;
        private System.Windows.Forms.Button btnCommandF9;
        private System.Windows.Forms.Button btnCommandStopShipsInSameGalAsLeader;
        private System.Windows.Forms.Button btnCommandGetToLeadersGal;
        private System.Windows.Forms.Button btnCommandSetLeader;

        // New TabControl and TabPages
        private TabControl tabControlUI;
        private TabPage tabPageMain;
        private TabPage tabPageCommands;
        private TabPage tabPageMisc;
        private TabPage tabPageProspecting;

        // Bottom buttons
        private Button OpenCommandsButton;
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
            // Add new Panel, Tabs, Buttons, Labels, etc - HERE
            consoleText = new RichTextBox();
            ConsoleLabel = new Label();
            botStatusPanel = new Panel();
            MainTabPanel = new Panel();
            UseSuperitemButton = new Button();
            QuickSetCombatAIButton = new Button();
            QuickSetAssistButton = new Button();
            OpenCommandsButton = new Button();
            RenderModeLabel = new Label();
            AddBotInstanceButton = new Button();
            renderModeComboBox = new ComboBox();
            TestButton = new Button();
            UpdateMCButton = new Button();
            PauseAllButton = new Button();
            ReturnAndPauseButton = new Button();
            ClearConsoleButton = new Button();
            UnexploredGalsButton = new Button();
            AllowLootingButton = new Button();
            ResetProspectCooldownsButton = new Button();
            FireAtWillButton = new Button();
            ProsectableGalsButton = new Button();
            AllowCombatMovementButton = new Button();
            ResumeAllButton = new Button();
            OpenFolderButton = new Button();
            debugLabel = new Label();
            LoadSettingsButton = new Button();
            StopShipsButton = new Button();
            CloseAltsButton = new Button();
            CreateBotInstance = new Button();
            AutobrakeButton = new Button();
            SetAIAllButton = new Button();
            OpenAltsButton = new Button();
            AutoPilotAllButton = new Button();
            UndockButton = new Button();
            DockButton = new Button();
            this.btnToggleFCAmplifier = new System.Windows.Forms.Button();
            this.btnLayDrones = new System.Windows.Forms.Button();
            this.btnScoopOwnedDrones = new System.Windows.Forms.Button();
            this.btnEnableTravelAura = new System.Windows.Forms.Button();
            this.btnCombatAuras = new System.Windows.Forms.Button();

            tabControlUI = new TabControl();
            tabPageMain = new TabPage();
            tabPageCommands = new TabPage();
            tabPageMisc = new TabPage();
            tabPageProspecting = new TabPage();
            MainTabPanel.SuspendLayout();
            tabControlUI.SuspendLayout();
            tabPageMain.SuspendLayout();
            SuspendLayout();


            ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
            //////////////////////////////////////////////////////////////////////////////////////// ESSENTIAL UI ELEMENTS ///////////////////////////////////////////////////////////////////////////////
            ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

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
            MainTabPanel.Location = new Point(0, 0);
            MainTabPanel.Margin = new Padding(3, 2, 3, 2);
            MainTabPanel.Name = "MainTabPanel";
            MainTabPanel.Size = new Size(355, 494);
            MainTabPanel.TabIndex = 0;
            MainTabPanel.Paint += panel1_Paint;
            tabPageMain.Controls.Add(MainTabPanel);

            MainTabPanel.Controls.Add(UseSuperitemButton);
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


            // 
            // CommandsTabPanel
            // 
            CommandsTabPanel = new Panel();
            CommandsTabPanel.BackColor = SystemColors.Desktop;
            CommandsTabPanel.Location = new Point(0, 0);
            CommandsTabPanel.Margin = new Padding(3, 2, 3, 2);
            CommandsTabPanel.Name = "CommandsTabPanel";
            CommandsTabPanel.Size = new Size(355, 494);
            CommandsTabPanel.TabIndex = 0;
            tabPageCommands.Controls.Add(CommandsTabPanel);
            CommandsTabPanel.Controls.Add(OpenCommandsButton);
            CommandsTabPanel.Controls.Add(QuickSetCombatAIButton);
            CommandsTabPanel.Controls.Add(QuickSetAssistButton);
            CommandsTabPanel.Controls.Add(FireAtWillButton);
            CommandsTabPanel.Controls.Add(AutobrakeButton);
            CommandsTabPanel.Controls.Add(SetAIAllButton);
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

            // 
            // MiscTabPanel
            // 
            MiscTabPanel = new Panel();
            MiscTabPanel.BackColor = SystemColors.Desktop;
            MiscTabPanel.Location = new Point(0, 0);
            MiscTabPanel.Margin = new Padding(3, 2, 3, 2);
            MiscTabPanel.Name = "MiscTabPanel";
            MiscTabPanel.Size = new Size(355, 494);
            MiscTabPanel.TabIndex = 0;
            tabPageMisc.Controls.Add(MiscTabPanel);

            // 
            // ProspectingTabPanel
            // 
            ProspectingTabPanel = new Panel();
            ProspectingTabPanel.BackColor = SystemColors.Desktop;
            ProspectingTabPanel.Location = new Point(0, 0);
            ProspectingTabPanel.Margin = new Padding(3, 2, 3, 2);
            ProspectingTabPanel.Name = "ProspectingTabPanel";
            ProspectingTabPanel.Size = new Size(355, 494);
            ProspectingTabPanel.TabIndex = 0;
            tabPageProspecting.Controls.Add(ProspectingTabPanel);
            ProspectingTabPanel.Controls.Add(ResetProspectCooldownsButton);
            ProspectingTabPanel.Controls.Add(ProsectableGalsButton);
            ProspectingTabPanel.Controls.Add(UnexploredGalsButton);



            ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
            //////////////////////////////////////////////////////////////////////////////////////// BUTTONS ////////////////////////////////////////////////////////////////////////////////////////
            ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////



            // UseSuperitemButton
            // 
            UseSuperitemButton.BackColor = Color.DimGray;
            UseSuperitemButton.FlatAppearance.BorderColor = SystemColors.ControlDarkDark;
            UseSuperitemButton.FlatAppearance.CheckedBackColor = Color.White;
            UseSuperitemButton.ForeColor = Color.White;
            UseSuperitemButton.Location = new Point(10, 390);
            UseSuperitemButton.Margin = new Padding(3, 2, 3, 2);
            UseSuperitemButton.Name = "UseSuperitemButton";
            UseSuperitemButton.Size = new Size(175, 22);
            UseSuperitemButton.TabIndex = 32;
            UseSuperitemButton.Text = "Use superitems";
            UseSuperitemButton.UseVisualStyleBackColor = false;
            UseSuperitemButton.Click += UseSuperitem_Click;
            // 
            // QuickSetCombatAIButton
            // 
            QuickSetCombatAIButton.BackColor = Color.DimGray;
            QuickSetCombatAIButton.ForeColor = Color.White;
            QuickSetCombatAIButton.Location = new Point(172, 330);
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
            QuickSetAssistButton.Location = new Point(190, 294);
            QuickSetAssistButton.Name = "QuickSetAssistButton";
            QuickSetAssistButton.Size = new Size(133, 30);
            QuickSetAssistButton.TabIndex = 6;
            QuickSetAssistButton.Text = "ALL AI_ASSIST";
            QuickSetAssistButton.UseVisualStyleBackColor = false;
            QuickSetAssistButton.Click += btnAllAiAssist_Click;
            // 
            // OpenCommandsButton
            // 
            OpenCommandsButton.BackColor = Color.DimGray;
            OpenCommandsButton.ForeColor = Color.White;
            OpenCommandsButton.Location = new Point(174, 258);
            OpenCommandsButton.Name = "OpenCommandsButton";
            OpenCommandsButton.Size = new Size(150, 30);
            OpenCommandsButton.TabIndex = 5;
            OpenCommandsButton.Text = "Open Commands";
            OpenCommandsButton.UseVisualStyleBackColor = false;
            OpenCommandsButton.Click += btnOpenCommands_Click;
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
            // UnexploredGalsButton
            // 
            UnexploredGalsButton.BackColor = Color.DimGray;
            UnexploredGalsButton.FlatAppearance.BorderColor = SystemColors.ControlDarkDark;
            UnexploredGalsButton.FlatAppearance.CheckedBackColor = Color.White;
            UnexploredGalsButton.ForeColor = Color.White;
            UnexploredGalsButton.Location = new Point(10, 122);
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
            AllowLootingButton.Location = new Point(10, 416);
            AllowLootingButton.Margin = new Padding(3, 2, 3, 2);
            AllowLootingButton.Name = "AllowLootingButton";
            AllowLootingButton.Size = new Size(175, 22);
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
            ResetProspectCooldownsButton.Location = new Point(10, 148);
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
            FireAtWillButton.Location = new Point(190, 442);
            FireAtWillButton.Margin = new Padding(3, 2, 3, 2);
            FireAtWillButton.Name = "FireAtWillButton";
            FireAtWillButton.Size = new Size(162, 22);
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
            ProsectableGalsButton.Location = new Point(172, 122);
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
            AllowCombatMovementButton.Location = new Point(10, 442);
            AllowCombatMovementButton.Margin = new Padding(3, 2, 3, 2);
            AllowCombatMovementButton.Name = "AllowCombatMovementButton";
            AllowCombatMovementButton.Size = new Size(175, 22);
            AllowCombatMovementButton.TabIndex = 24;
            AllowCombatMovementButton.Text = "Allow combat movement";
            AllowCombatMovementButton.UseVisualStyleBackColor = false;
            AllowCombatMovementButton.Click += button20_Click;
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
            // AutobrakeButton
            // 
            AutobrakeButton.BackColor = Color.DimGray;
            AutobrakeButton.FlatAppearance.BorderColor = SystemColors.ControlDarkDark;
            AutobrakeButton.FlatAppearance.CheckedBackColor = Color.White;
            AutobrakeButton.ForeColor = Color.White;
            AutobrakeButton.Location = new Point(257, 468);
            AutobrakeButton.Margin = new Padding(3, 2, 3, 2);
            AutobrakeButton.Name = "AutobrakeButton";
            AutobrakeButton.Size = new Size(94, 22);
            AutobrakeButton.TabIndex = 20;
            AutobrakeButton.Text = "Auto brake";
            AutobrakeButton.UseVisualStyleBackColor = false;
            AutobrakeButton.Click += button17_Click;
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
            // AutoPilotAllButton
            // 
            AutoPilotAllButton.BackColor = Color.DimGray;
            AutoPilotAllButton.FlatAppearance.BorderColor = SystemColors.ControlDarkDark;
            AutoPilotAllButton.FlatAppearance.CheckedBackColor = Color.White;
            AutoPilotAllButton.ForeColor = Color.White;
            AutoPilotAllButton.Location = new Point(10, 468);
            AutoPilotAllButton.Margin = new Padding(3, 2, 3, 2);
            AutoPilotAllButton.Name = "AutoPilotAllButton";
            AutoPilotAllButton.Size = new Size(108, 22);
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
            UndockButton.Location = new Point(190, 468);
            UndockButton.Margin = new Padding(3, 2, 3, 2);
            UndockButton.Name = "UndockButton";
            UndockButton.Size = new Size(62, 22);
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
            DockButton.Location = new Point(123, 468);
            DockButton.Margin = new Padding(3, 2, 3, 2);
            DockButton.Name = "DockButton";
            DockButton.Size = new Size(62, 22);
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
            btnToggleFCAmplifier.Location = new Point(300, 10); // Adjust location as needed
            btnToggleFCAmplifier.Name = "btnToggleFCAmplifier";
            btnToggleFCAmplifier.Size = new Size(150, 30);
            btnToggleFCAmplifier.TabIndex = 1;
            btnToggleFCAmplifier.Text = "FC Amplifier: OFF";
            btnToggleFCAmplifier.UseVisualStyleBackColor = true;
            btnToggleFCAmplifier.Click += new System.EventHandler(btnToggleFCAmplifier_Click);
            // 
            // btnLayDrones
            // 
            btnLayDrones.BackColor = Color.DimGray;
            btnLayDrones.FlatAppearance.BorderColor = SystemColors.ControlDarkDark;
            btnLayDrones.FlatAppearance.CheckedBackColor = Color.White;
            btnLayDrones.ForeColor = Color.White;
            btnLayDrones.Location = new Point(300, 50); // Adjust location as needed
            btnLayDrones.Name = "btnLayDrones";
            btnLayDrones.Size = new Size(150, 30);
            btnLayDrones.TabIndex = 2;
            btnLayDrones.Text = "Lay Drones";
            btnLayDrones.UseVisualStyleBackColor = true;
            btnLayDrones.Click += new System.EventHandler(btnLayDrones_Click);
            // 
            // btnScoopOwnedDrones
            // 
            btnScoopOwnedDrones.BackColor = Color.DimGray;
            btnScoopOwnedDrones.FlatAppearance.BorderColor = SystemColors.ControlDarkDark;
            btnScoopOwnedDrones.FlatAppearance.CheckedBackColor = Color.White;
            btnScoopOwnedDrones.ForeColor = Color.White;
            btnScoopOwnedDrones.Location = new Point(300, 90); // Adjust location as needed
            btnScoopOwnedDrones.Name = "btnScoopOwnedDrones";
            btnScoopOwnedDrones.Size = new Size(150, 30);
            btnScoopOwnedDrones.TabIndex = 3;
            btnScoopOwnedDrones.Text = "Scoop Owned Drones";
            btnScoopOwnedDrones.UseVisualStyleBackColor = true;
            btnScoopOwnedDrones.Click += new System.EventHandler(btnScoopOwnedDrones_Click);
            // 
            // btnEnableTravelAura
            // 
            btnEnableTravelAura.BackColor = Color.DimGray;
            btnEnableTravelAura.FlatAppearance.BorderColor = SystemColors.ControlDarkDark;
            btnEnableTravelAura.FlatAppearance.CheckedBackColor = Color.White;
            btnEnableTravelAura.ForeColor = Color.White;
            btnEnableTravelAura.Location = new Point(300, 130); // Adjust location as needed
            btnEnableTravelAura.Name = "btnEnableTravelAura";
            btnEnableTravelAura.Size = new Size(150, 30);
            btnEnableTravelAura.TabIndex = 4;
            btnEnableTravelAura.Text = "Enable Travel Aura";
            btnEnableTravelAura.UseVisualStyleBackColor = true;
            btnEnableTravelAura.Click += new System.EventHandler(btnEnableTravelAura_Click);
            // 
            // btnCombatAuras
            // 
            btnCombatAuras.BackColor = Color.DimGray;
            btnCombatAuras.FlatAppearance.BorderColor = SystemColors.ControlDarkDark;
            btnCombatAuras.FlatAppearance.CheckedBackColor = Color.White;
            btnCombatAuras.ForeColor = Color.White;
            btnCombatAuras.Location = new Point(300, 170); // Adjust location as needed
            btnCombatAuras.Name = "btnCombatAuras";
            btnCombatAuras.Size = new Size(150, 30);
            btnCombatAuras.TabIndex = 5;
            btnCombatAuras.Text = "Combat Auras";
            btnCombatAuras.UseVisualStyleBackColor = true;
            btnCombatAuras.Click += new System.EventHandler(btnCombatAuras_Click);
            // Initialize btnCommandAPToLeader
            this.btnCommandAPToLeader = new System.Windows.Forms.Button();
            btnCommandAPToLeader.BackColor = System.Drawing.Color.DimGray;
            btnCommandAPToLeader.ForeColor = System.Drawing.Color.White;
            btnCommandAPToLeader.Location = new System.Drawing.Point(10, 10);
            btnCommandAPToLeader.Name = "btnCommandAPToLeader";
            btnCommandAPToLeader.Size = new System.Drawing.Size(150, 30);
            btnCommandAPToLeader.TabIndex = 0;
            btnCommandAPToLeader.Text = "AP To Leader";
            btnCommandAPToLeader.UseVisualStyleBackColor = true;
            btnCommandAPToLeader.Click += btnCommandAPToLeader_Click;

            // Initialize btnCommandAPToLeaderTarget
            this.btnCommandAPToLeaderTarget = new System.Windows.Forms.Button();
            btnCommandAPToLeaderTarget.BackColor = System.Drawing.Color.DimGray;
            btnCommandAPToLeaderTarget.ForeColor = System.Drawing.Color.White;
            btnCommandAPToLeaderTarget.Location = new System.Drawing.Point(10, 50);
            btnCommandAPToLeaderTarget.Name = "btnCommandAPToLeaderTarget";
            btnCommandAPToLeaderTarget.Size = new System.Drawing.Size(150, 30);
            btnCommandAPToLeaderTarget.TabIndex = 1;
            btnCommandAPToLeaderTarget.Text = "AP To Leader Target";
            btnCommandAPToLeaderTarget.UseVisualStyleBackColor = true;
            btnCommandAPToLeaderTarget.Click += btnCommandAPToLeaderTarget_Click;

            // Initialize btnCommandSetPriorityTarget
            this.btnCommandSetPriorityTarget = new System.Windows.Forms.Button();
            btnCommandSetPriorityTarget.BackColor = System.Drawing.Color.DimGray;
            btnCommandSetPriorityTarget.ForeColor = System.Drawing.Color.White;
            btnCommandSetPriorityTarget.Location = new System.Drawing.Point(10, 90);
            btnCommandSetPriorityTarget.Name = "btnCommandSetPriorityTarget";
            btnCommandSetPriorityTarget.Size = new System.Drawing.Size(150, 30);
            btnCommandSetPriorityTarget.TabIndex = 2;
            btnCommandSetPriorityTarget.Text = "Set Priority Target";
            btnCommandSetPriorityTarget.UseVisualStyleBackColor = true;
            btnCommandSetPriorityTarget.Click += btnCommandSetPriorityTarget_Click;

            // Initialize btnCommandAPToLeaderTargetSpeedUp
            this.btnCommandAPToLeaderTargetSpeedUp = new System.Windows.Forms.Button();
            btnCommandAPToLeaderTargetSpeedUp.BackColor = System.Drawing.Color.DimGray;
            btnCommandAPToLeaderTargetSpeedUp.ForeColor = System.Drawing.Color.White;
            btnCommandAPToLeaderTargetSpeedUp.Location = new System.Drawing.Point(10, 130);
            btnCommandAPToLeaderTargetSpeedUp.Name = "btnCommandAPToLeaderTargetSpeedUp";
            btnCommandAPToLeaderTargetSpeedUp.Size = new System.Drawing.Size(150, 30);
            btnCommandAPToLeaderTargetSpeedUp.TabIndex = 3;
            btnCommandAPToLeaderTargetSpeedUp.Text = "AP to Leader Target + Speed";
            btnCommandAPToLeaderTargetSpeedUp.UseVisualStyleBackColor = true;
            btnCommandAPToLeaderTargetSpeedUp.Click += btnCommandAPToLeaderTargetSpeedUp_Click;

            // Initialize btnCommandWarpAllExceptLeader
            this.btnCommandWarpAllExceptLeader = new System.Windows.Forms.Button();
            btnCommandWarpAllExceptLeader.BackColor = System.Drawing.Color.DimGray;
            btnCommandWarpAllExceptLeader.ForeColor = System.Drawing.Color.White;
            btnCommandWarpAllExceptLeader.Location = new System.Drawing.Point(10, 170);
            btnCommandWarpAllExceptLeader.Name = "btnCommandWarpAllExceptLeader";
            btnCommandWarpAllExceptLeader.Size = new System.Drawing.Size(150, 30);
            btnCommandWarpAllExceptLeader.TabIndex = 4;
            btnCommandWarpAllExceptLeader.Text = "Warp All Except Leader";
            btnCommandWarpAllExceptLeader.UseVisualStyleBackColor = true;
            btnCommandWarpAllExceptLeader.Click += btnCommandWarpAllExceptLeader_Click;

            // Initialize btnCommandUnsetPriorityTarget
            this.btnCommandUnsetPriorityTarget = new System.Windows.Forms.Button();
            btnCommandUnsetPriorityTarget.BackColor = System.Drawing.Color.DimGray;
            btnCommandUnsetPriorityTarget.ForeColor = System.Drawing.Color.White;
            btnCommandUnsetPriorityTarget.Location = new System.Drawing.Point(10, 210);
            btnCommandUnsetPriorityTarget.Name = "btnCommandUnsetPriorityTarget";
            btnCommandUnsetPriorityTarget.Size = new System.Drawing.Size(150, 30);
            btnCommandUnsetPriorityTarget.TabIndex = 5;
            btnCommandUnsetPriorityTarget.Text = "Unset Priority Target";
            btnCommandUnsetPriorityTarget.UseVisualStyleBackColor = true;
            btnCommandUnsetPriorityTarget.Click += btnCommandUnsetPriorityTarget_Click;

            // Initialize btnCommandUnsetForcedGalaxy
            this.btnCommandUnsetForcedGalaxy = new System.Windows.Forms.Button();
            btnCommandUnsetForcedGalaxy.BackColor = System.Drawing.Color.DimGray;
            btnCommandUnsetForcedGalaxy.ForeColor = System.Drawing.Color.White;
            btnCommandUnsetForcedGalaxy.Location = new System.Drawing.Point(10, 250);
            btnCommandUnsetForcedGalaxy.Name = "btnCommandUnsetForcedGalaxy";
            btnCommandUnsetForcedGalaxy.Size = new System.Drawing.Size(150, 30);
            btnCommandUnsetForcedGalaxy.TabIndex = 6;
            btnCommandUnsetForcedGalaxy.Text = "Unset Forced Galaxy";
            btnCommandUnsetForcedGalaxy.UseVisualStyleBackColor = true;
            btnCommandUnsetForcedGalaxy.Click += btnCommandUnsetForcedGalaxy_Click;

            // Initialize btnCommandRoleBasedFormation
            this.btnCommandRoleBasedFormation = new System.Windows.Forms.Button();
            btnCommandRoleBasedFormation.BackColor = System.Drawing.Color.DimGray;
            btnCommandRoleBasedFormation.ForeColor = System.Drawing.Color.White;
            btnCommandRoleBasedFormation.Location = new System.Drawing.Point(10, 290);
            btnCommandRoleBasedFormation.Name = "btnCommandRoleBasedFormation";
            btnCommandRoleBasedFormation.Size = new System.Drawing.Size(150, 30);
            btnCommandRoleBasedFormation.TabIndex = 7;
            btnCommandRoleBasedFormation.Text = "Role-Based Formation";
            btnCommandRoleBasedFormation.UseVisualStyleBackColor = true;
            btnCommandRoleBasedFormation.Click += btnCommandRoleBasedFormation_Click;

            // Initialize btnCommandF9
            this.btnCommandF9 = new System.Windows.Forms.Button();
            btnCommandF9.BackColor = System.Drawing.Color.DimGray;
            btnCommandF9.ForeColor = System.Drawing.Color.White;
            btnCommandF9.Location = new System.Drawing.Point(10, 330);
            btnCommandF9.Name = "btnCommandF9";
            btnCommandF9.Size = new System.Drawing.Size(150, 30);
            btnCommandF9.TabIndex = 8;
            btnCommandF9.Text = "F9 Command";
            btnCommandF9.UseVisualStyleBackColor = true;
            btnCommandF9.Click += btnCommandF9_Click;

            // Initialize btnCommandStopShipsInSameGalAsLeader
            this.btnCommandStopShipsInSameGalAsLeader = new System.Windows.Forms.Button();
            btnCommandStopShipsInSameGalAsLeader.BackColor = System.Drawing.Color.DimGray;
            btnCommandStopShipsInSameGalAsLeader.ForeColor = System.Drawing.Color.White;
            btnCommandStopShipsInSameGalAsLeader.Location = new System.Drawing.Point(10, 370);
            btnCommandStopShipsInSameGalAsLeader.Name = "btnCommandStopShipsInSameGalAsLeader";
            btnCommandStopShipsInSameGalAsLeader.Size = new System.Drawing.Size(150, 30);
            btnCommandStopShipsInSameGalAsLeader.TabIndex = 9;
            btnCommandStopShipsInSameGalAsLeader.Text = "Stop Ships in Leader's Gal";
            btnCommandStopShipsInSameGalAsLeader.UseVisualStyleBackColor = true;
            btnCommandStopShipsInSameGalAsLeader.Click += btnCommandStopShipsInSameGalAsLeader_Click;

            // Initialize btnCommandGetToLeadersGal
            this.btnCommandGetToLeadersGal = new System.Windows.Forms.Button();
            btnCommandGetToLeadersGal.BackColor = System.Drawing.Color.DimGray;
            btnCommandGetToLeadersGal.ForeColor = System.Drawing.Color.White;
            btnCommandGetToLeadersGal.Location = new System.Drawing.Point(10, 410);
            btnCommandGetToLeadersGal.Name = "btnCommandGetToLeadersGal";
            btnCommandGetToLeadersGal.Size = new System.Drawing.Size(150, 30);
            btnCommandGetToLeadersGal.TabIndex = 10;
            btnCommandGetToLeadersGal.Text = "Get to Leader's Gal";
            btnCommandGetToLeadersGal.UseVisualStyleBackColor = true;
            btnCommandGetToLeadersGal.Click += btnCommandGetToLeadersGal_Click;

            // Initialize btnCommandSetLeader
            this.btnCommandSetLeader = new System.Windows.Forms.Button();
            btnCommandSetLeader.BackColor = System.Drawing.Color.DimGray;
            btnCommandSetLeader.ForeColor = System.Drawing.Color.White;
            btnCommandSetLeader.Location = new System.Drawing.Point(10, 450);
            btnCommandSetLeader.Name = "btnCommandSetLeader";
            btnCommandSetLeader.Size = new System.Drawing.Size(150, 30);
            btnCommandSetLeader.TabIndex = 11;
            btnCommandSetLeader.Text = "Set Leader";
            btnCommandSetLeader.UseVisualStyleBackColor = true;
            btnCommandSetLeader.Click += btnCommandSetLeader_Click;

            ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
            //////////////////////////////////////////////////////////////////////////////////////// TAB CONTROLS ETC ////////////////////////////////////////////////////////////////////////////////////////
            ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////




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
            tabPageCommands.Location = new Point(4, 24);
            tabPageCommands.Name = "tabPageCommands";
            tabPageCommands.Padding = new Padding(3);
            tabPageCommands.Size = new Size(355, 494);
            tabPageCommands.TabIndex = 2;
            tabPageCommands.Text = "Commands";
            tabPageCommands.UseVisualStyleBackColor = true;
            // 
            // tabPageMisc
            // 
            tabPageMisc.Location = new Point(4, 24);
            tabPageMisc.Name = "tabPageMisc";
            tabPageMisc.Padding = new Padding(3);
            tabPageMisc.Size = new Size(355, 494);
            tabPageMisc.TabIndex = 3;
            tabPageMisc.Text = "Misc";
            tabPageMisc.UseVisualStyleBackColor = true;
            // 
            // tabPageProspecting
            // 
            tabPageProspecting.Location = new Point(4, 24);
            tabPageProspecting.Name = "tabPageProspecting";
            tabPageProspecting.Padding = new Padding(3);
            tabPageProspecting.Size = new Size(355, 494);
            tabPageProspecting.TabIndex = 4;
            tabPageProspecting.Text = "Prospecting";
            tabPageProspecting.UseVisualStyleBackColor = true;


            ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
            //////////////////////////////////////////////////////////////////////////////////////// BOT WINDOW ////////////////////////////////////////////////////////////////////////////////////////
            ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

            // 
            // BotWindow
            // 
            AutoScaleMode = AutoScaleMode.None;
            AutoScroll = true;
            AutoSize = true;
            AutoSizeMode = AutoSizeMode.GrowAndShrink;
            BackColor = SystemColors.InactiveCaptionText;
            ClientSize = new Size(1292, 664);
            Controls.Add(ConsoleLabel);
            Controls.Add(consoleText);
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
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button CreateBotInstance;
    }
}