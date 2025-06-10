// BotWindow.Designer.cs
namespace ssbot_6_cs
{
    partial class BotWindow
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        // New component for tooltips
        private ToolTip toolTip;

        // Core controls
        public RichTextBox consoleText;
        private Label ConsoleLabel;
        public Panel botStatusPanel;

        // Panels for tabs
        private Panel MainTabPanel;
        private Panel CommandsTabPanel;
        private Panel MiscTabPanel;
        private Panel ProspectingTabPanel;
        private System.Windows.Forms.Panel TasksTabPanel;
        // General Buttons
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
        private Button CreateBotInstance;
        private Button OpenAltsButton;
        private Button SetAIAllButton;
        private Button UseSuperitemButton;
        private Button OpenShipPlannerButton;
        private Button QuickSetCombatAIButton;
        private Button QuickSetAssistButton;
        private Button AllowLootingButton;
        public Button FireAtWillButton;
        private Button AllowCombatMovementButton;
        private Button AutobrakeButton;
        private Button AutoPilotAllButton;
        private Button UndockButton;
        private Button DockButton;
        private Button btnToggleFCAmplifier;
        private Button btnLayDrones;
        private Button btnScoopOwnedDrones;
        private Button btnEnableTravelAura;
        private Button btnCombatAuras;
        private ComboBox renderModeComboBox;
        public Label RenderModeLabel;
        private Button UpdateMCButton;
        private Button ReturnAndPauseButton;
        private Button OpenFolderButton;
        private Button QuickSetFCBotButton;
        private Button DumpGuiTreeButton;

        //Taks tab buttons
        private Button ChangeToProspectorShipButton;
        private Button ChangeToMainShipButton;


        // Commands Tab Buttons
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

        // TabControl and TabPages
        private TabControl tabControlUI;
        private TabPage tabPageMain;
        private TabPage tabPageTasks;
        private TabPage tabPageCommands;
        private TabPage tabPageMisc;
        private TabPage tabPageProspecting;
        private Button OpenCommandsButton;
        private Label priorityTargetLabel;

        //
        private Button ThemeSwitchButton;

        /// <summary>
        /// Clean up any resources being used.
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

        /// <summary>
        /// Method required for Designer support – do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            toolTip = new ToolTip(components);
            consoleText = new RichTextBox();
            AddBotInstanceButton = new Button();
            RemoveAllBotInstancesButton = new Button();
            renderModeComboBox = new ComboBox();
            TestButton = new Button();
            UpdateMCButton = new Button();
            PauseAllButton = new Button();
            ReturnAndPauseButton = new Button();
            QuickSetFCBotButton = new Button();
            ClearConsoleButton = new Button();
            ChangeToProspectorShipButton = new Button();
            ChangeToMainShipButton = new Button();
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
            OpenCommandsButton = new Button();
            ThemeSwitchButton = new Button();
            DumpGuiTreeButton = new Button();
            ConsoleLabel = new Label();
            botStatusPanel = new Panel();
            MainTabPanel = new Panel();
            OpenShipPlannerButton = new Button();
            RenderModeLabel = new Label();
            TasksTabPanel = new Panel();
            tabControlUI = new TabControl();
            tabPageMain = new TabPage();
            tabPageCommands = new TabPage();
            CommandsTabPanel = new Panel();
            tabPageMisc = new TabPage();
            MiscTabPanel = new Panel();
            tabPageProspecting = new TabPage();
            ProspectingTabPanel = new Panel();
            tabPageTasks = new TabPage();
            priorityTargetLabel = new Label();
            UseWarpersButton = new Button();
            MainTabPanel.SuspendLayout();
            TasksTabPanel.SuspendLayout();
            tabControlUI.SuspendLayout();
            tabPageMain.SuspendLayout();
            tabPageCommands.SuspendLayout();
            CommandsTabPanel.SuspendLayout();
            tabPageMisc.SuspendLayout();
            MiscTabPanel.SuspendLayout();
            tabPageProspecting.SuspendLayout();
            ProspectingTabPanel.SuspendLayout();
            tabPageTasks.SuspendLayout();
            SuspendLayout();
            // 
            // consoleText
            // 
            consoleText.AccessibleName = "ConsoleText";
            consoleText.BackColor = Color.FromArgb(30, 30, 30);
            consoleText.ForeColor = Color.LightGreen;
            consoleText.Location = new Point(10, 10);
            consoleText.Name = "consoleText";
            consoleText.ReadOnly = true;
            consoleText.Size = new Size(400, 525);
            consoleText.TabIndex = 0;
            consoleText.Text = "";
            toolTip.SetToolTip(consoleText, "Displays log output");
            consoleText.TextChanged += consoleText_TextChanged;
            // 
            // AddBotInstanceButton
            // 
            AddBotInstanceButton.BackColor = Color.FromArgb(70, 70, 70);
            AddBotInstanceButton.FlatStyle = FlatStyle.Flat;
            AddBotInstanceButton.ForeColor = Color.White;
            AddBotInstanceButton.Location = new Point(10, 41);
            AddBotInstanceButton.Name = "AddBotInstanceButton";
            AddBotInstanceButton.Size = new Size(350, 25);
            AddBotInstanceButton.TabIndex = 14;
            AddBotInstanceButton.Text = "Add Bot Instance";
            toolTip.SetToolTip(AddBotInstanceButton, "Add a new bot instance");
            AddBotInstanceButton.UseVisualStyleBackColor = false;
            AddBotInstanceButton.Click += button11_Click;
            // 
            // RemoveAllBotInstancesButton
            // 
            RemoveAllBotInstancesButton.BackColor = Color.FromArgb(70, 70, 70);
            RemoveAllBotInstancesButton.FlatStyle = FlatStyle.Flat;
            RemoveAllBotInstancesButton.ForeColor = Color.White;
            RemoveAllBotInstancesButton.Location = new Point(10, 72);
            RemoveAllBotInstancesButton.Name = "RemoveAllBotInstancesButton";
            RemoveAllBotInstancesButton.Size = new Size(350, 25);
            RemoveAllBotInstancesButton.TabIndex = 33;
            RemoveAllBotInstancesButton.Text = "Remove All Bot Instances";
            toolTip.SetToolTip(RemoveAllBotInstancesButton, "Remove all existing bot instances");
            RemoveAllBotInstancesButton.UseVisualStyleBackColor = false;
            RemoveAllBotInstancesButton.Click += RemoveAllBotInstancesButton_Click;
            // 
            // renderModeComboBox
            // 
            renderModeComboBox.FormattingEnabled = true;
            renderModeComboBox.Location = new Point(10, 280);
            renderModeComboBox.Name = "renderModeComboBox";
            renderModeComboBox.Size = new Size(140, 23);
            renderModeComboBox.TabIndex = 30;
            toolTip.SetToolTip(renderModeComboBox, "Select a render mode");
            // 
            // TestButton
            // 
            TestButton.BackColor = Color.FromArgb(70, 70, 70);
            TestButton.FlatStyle = FlatStyle.Flat;
            TestButton.ForeColor = Color.White;
            TestButton.Location = new Point(10, 138);
            TestButton.Name = "TestButton";
            TestButton.Size = new Size(94, 25);
            TestButton.TabIndex = 4;
            TestButton.Text = "Test";
            toolTip.SetToolTip(TestButton, "Run test function");
            TestButton.UseVisualStyleBackColor = false;
            TestButton.Click += button_test_Click;
            // 
            // UpdateMCButton
            // 
            UpdateMCButton.BackColor = Color.FromArgb(70, 70, 70);
            UpdateMCButton.FlatStyle = FlatStyle.Flat;
            UpdateMCButton.ForeColor = Color.White;
            UpdateMCButton.Location = new Point(10, 398);
            UpdateMCButton.Name = "UpdateMCButton";
            UpdateMCButton.Size = new Size(210, 25);
            UpdateMCButton.TabIndex = 29;
            UpdateMCButton.Text = "Update MC Prices";
            toolTip.SetToolTip(UpdateMCButton, "Update market prices");
            UpdateMCButton.UseVisualStyleBackColor = false;
            UpdateMCButton.Click += button25_Click;
            // 
            // PauseAllButton
            // 
            PauseAllButton.BackColor = Color.FromArgb(70, 70, 70);
            PauseAllButton.FlatStyle = FlatStyle.Flat;
            PauseAllButton.ForeColor = Color.White;
            PauseAllButton.Location = new Point(110, 138);
            PauseAllButton.Name = "PauseAllButton";
            PauseAllButton.Size = new Size(110, 25);
            PauseAllButton.TabIndex = 5;
            PauseAllButton.Text = "Pause All Bots";
            toolTip.SetToolTip(PauseAllButton, "Pause all running bots");
            PauseAllButton.UseVisualStyleBackColor = false;
            PauseAllButton.Click += button_pauseAll_Click;
            // 
            // ReturnAndPauseButton
            // 
            ReturnAndPauseButton.BackColor = Color.FromArgb(70, 70, 70);
            ReturnAndPauseButton.FlatStyle = FlatStyle.Flat;
            ReturnAndPauseButton.ForeColor = Color.White;
            ReturnAndPauseButton.Location = new Point(10, 200);
            ReturnAndPauseButton.Name = "ReturnAndPauseButton";
            ReturnAndPauseButton.Size = new Size(210, 25);
            ReturnAndPauseButton.TabIndex = 28;
            ReturnAndPauseButton.Text = "Return Home and Pause";
            toolTip.SetToolTip(ReturnAndPauseButton, "Return all bots home and pause");
            ReturnAndPauseButton.UseVisualStyleBackColor = false;
            ReturnAndPauseButton.Click += button24_Click;
            // 
            // QuickSetFCBotButton
            // 
            QuickSetFCBotButton.BackColor = Color.FromArgb(70, 70, 70);
            QuickSetFCBotButton.FlatStyle = FlatStyle.Flat;
            QuickSetFCBotButton.ForeColor = Color.White;
            QuickSetFCBotButton.Location = new Point(821, 541);
            QuickSetFCBotButton.Name = "QuickSetFCBotButton";
            QuickSetFCBotButton.Size = new Size(99, 30);
            QuickSetFCBotButton.TabIndex = 8;
            QuickSetFCBotButton.Text = "FC BOT";
            toolTip.SetToolTip(QuickSetFCBotButton, "Set all bots to AI_DG with CombatAI_FC");
            QuickSetFCBotButton.UseVisualStyleBackColor = false;
            QuickSetFCBotButton.Click += btnAllAiFCBot_Click;
            // 
            // ClearConsoleButton
            // 
            ClearConsoleButton.BackColor = Color.FromArgb(70, 70, 70);
            ClearConsoleButton.FlatStyle = FlatStyle.Flat;
            ClearConsoleButton.ForeColor = Color.White;
            ClearConsoleButton.Location = new Point(110, 169);
            ClearConsoleButton.Name = "ClearConsoleButton";
            ClearConsoleButton.Size = new Size(110, 25);
            ClearConsoleButton.TabIndex = 6;
            ClearConsoleButton.Text = "Clear Console";
            toolTip.SetToolTip(ClearConsoleButton, "Clear the console output");
            ClearConsoleButton.UseVisualStyleBackColor = false;
            ClearConsoleButton.Click += button4_clearConsole_Click;
            // 
            // ChangeToProspectorShipButton
            // 
            ChangeToProspectorShipButton.BackColor = Color.FromArgb(70, 70, 70);
            ChangeToProspectorShipButton.FlatStyle = FlatStyle.Flat;
            ChangeToProspectorShipButton.ForeColor = Color.White;
            ChangeToProspectorShipButton.Location = new Point(73, 464);
            ChangeToProspectorShipButton.Name = "ChangeToProspectorShipButton";
            ChangeToProspectorShipButton.Size = new Size(153, 25);
            ChangeToProspectorShipButton.TabIndex = 6;
            ChangeToProspectorShipButton.Text = "ChangeToProspectorShip";
            toolTip.SetToolTip(ChangeToProspectorShipButton, "ChangeToProspectorShipButton");
            ChangeToProspectorShipButton.UseVisualStyleBackColor = false;
            ChangeToProspectorShipButton.Click += ChangeToProspectorShip_Click;
            // 
            // ChangeToMainShipButton
            // 
            ChangeToMainShipButton.BackColor = Color.FromArgb(70, 70, 70);
            ChangeToMainShipButton.FlatStyle = FlatStyle.Flat;
            ChangeToMainShipButton.ForeColor = Color.White;
            ChangeToMainShipButton.Location = new Point(232, 464);
            ChangeToMainShipButton.Name = "ChangeToMainShipButton";
            ChangeToMainShipButton.Size = new Size(122, 25);
            ChangeToMainShipButton.TabIndex = 6;
            ChangeToMainShipButton.Text = "ChangeToMainShip";
            toolTip.SetToolTip(ChangeToMainShipButton, "ChangeToMainShipButton");
            ChangeToMainShipButton.UseVisualStyleBackColor = false;
            ChangeToMainShipButton.Click += ChangeToMainShip_Click;
            // 
            // ResumeAllButton
            // 
            ResumeAllButton.BackColor = Color.FromArgb(70, 70, 70);
            ResumeAllButton.FlatStyle = FlatStyle.Flat;
            ResumeAllButton.ForeColor = Color.White;
            ResumeAllButton.Location = new Point(226, 138);
            ResumeAllButton.Name = "ResumeAllButton";
            ResumeAllButton.Size = new Size(85, 25);
            ResumeAllButton.TabIndex = 10;
            ResumeAllButton.Text = "Resume All";
            toolTip.SetToolTip(ResumeAllButton, "Resume all paused bots");
            ResumeAllButton.UseVisualStyleBackColor = false;
            ResumeAllButton.Click += button8_Click;
            // 
            // OpenFolderButton
            // 
            OpenFolderButton.BackColor = Color.FromArgb(70, 70, 70);
            OpenFolderButton.FlatStyle = FlatStyle.Flat;
            OpenFolderButton.ForeColor = Color.White;
            OpenFolderButton.Location = new Point(256, 461);
            OpenFolderButton.Name = "OpenFolderButton";
            OpenFolderButton.Size = new Size(100, 25);
            OpenFolderButton.TabIndex = 23;
            OpenFolderButton.Text = "Open Folder";
            toolTip.SetToolTip(OpenFolderButton, "Open the folder containing logs and data");
            OpenFolderButton.UseVisualStyleBackColor = false;
            OpenFolderButton.Click += button19_Click;
            // 
            // debugLabel
            // 
            debugLabel.AutoSize = true;
            debugLabel.Location = new Point(10, 306);
            debugLabel.Name = "debugLabel";
            debugLabel.Size = new Size(66, 15);
            debugLabel.TabIndex = 11;
            debugLabel.Text = "Debug Info";
            toolTip.SetToolTip(debugLabel, "Debug information display");
            // 
            // LoadSettingsButton
            // 
            LoadSettingsButton.BackColor = Color.FromArgb(70, 70, 70);
            LoadSettingsButton.FlatStyle = FlatStyle.Flat;
            LoadSettingsButton.ForeColor = Color.White;
            LoadSettingsButton.Location = new Point(10, 367);
            LoadSettingsButton.Name = "LoadSettingsButton";
            LoadSettingsButton.Size = new Size(210, 25);
            LoadSettingsButton.TabIndex = 22;
            LoadSettingsButton.Text = "Load Settings for All";
            toolTip.SetToolTip(LoadSettingsButton, "Load settings for all bots");
            LoadSettingsButton.UseVisualStyleBackColor = false;
            LoadSettingsButton.Click += button2_Click;
            // 
            // StopShipsButton
            // 
            StopShipsButton.BackColor = Color.FromArgb(70, 70, 70);
            StopShipsButton.FlatStyle = FlatStyle.Flat;
            StopShipsButton.ForeColor = Color.White;
            StopShipsButton.Location = new Point(10, 169);
            StopShipsButton.Name = "StopShipsButton";
            StopShipsButton.Size = new Size(94, 25);
            StopShipsButton.TabIndex = 12;
            StopShipsButton.Text = "Stop Ships";
            toolTip.SetToolTip(StopShipsButton, "Stop all ships");
            StopShipsButton.UseVisualStyleBackColor = false;
            StopShipsButton.Click += button9_stopAllShips_Click;
            // 
            // CloseAltsButton
            // 
            CloseAltsButton.BackColor = Color.FromArgb(70, 70, 70);
            CloseAltsButton.FlatStyle = FlatStyle.Flat;
            CloseAltsButton.ForeColor = Color.White;
            CloseAltsButton.Location = new Point(10, 461);
            CloseAltsButton.Name = "CloseAltsButton";
            CloseAltsButton.Size = new Size(100, 25);
            CloseAltsButton.TabIndex = 21;
            CloseAltsButton.Text = "Close Alts";
            toolTip.SetToolTip(CloseAltsButton, "Close alternate instances");
            CloseAltsButton.UseVisualStyleBackColor = false;
            CloseAltsButton.Click += button18_Click;
            // 
            // CreateBotInstance
            // 
            CreateBotInstance.BackColor = Color.FromArgb(70, 70, 70);
            CreateBotInstance.FlatStyle = FlatStyle.Flat;
            CreateBotInstance.ForeColor = Color.White;
            CreateBotInstance.Location = new Point(10, 10);
            CreateBotInstance.Name = "CreateBotInstance";
            CreateBotInstance.Size = new Size(350, 25);
            CreateBotInstance.TabIndex = 13;
            CreateBotInstance.Text = "Create Bot Instances for Unlinked Processes";
            toolTip.SetToolTip(CreateBotInstance, "Create new bot instances for unlinked processes");
            CreateBotInstance.UseVisualStyleBackColor = false;
            CreateBotInstance.Click += button10_Click;
            // 
            // OpenAltsButton
            // 
            OpenAltsButton.BackColor = Color.FromArgb(70, 70, 70);
            OpenAltsButton.FlatStyle = FlatStyle.Flat;
            OpenAltsButton.ForeColor = Color.White;
            OpenAltsButton.Location = new Point(10, 429);
            OpenAltsButton.Name = "OpenAltsButton";
            OpenAltsButton.Size = new Size(100, 25);
            OpenAltsButton.TabIndex = 19;
            OpenAltsButton.Text = "Open Alts";
            toolTip.SetToolTip(OpenAltsButton, "Open alternate instances");
            OpenAltsButton.UseVisualStyleBackColor = false;
            OpenAltsButton.Click += button16_Click;
            // 
            // SetAIAllButton
            // 
            SetAIAllButton.BackColor = Color.FromArgb(70, 70, 70);
            SetAIAllButton.FlatStyle = FlatStyle.Flat;
            SetAIAllButton.ForeColor = Color.White;
            SetAIAllButton.Location = new Point(226, 169);
            SetAIAllButton.Name = "SetAIAllButton";
            SetAIAllButton.Size = new Size(85, 25);
            SetAIAllButton.TabIndex = 15;
            SetAIAllButton.Text = "Set AI for All";
            toolTip.SetToolTip(SetAIAllButton, "Set AI settings for all bots");
            SetAIAllButton.UseVisualStyleBackColor = false;
            SetAIAllButton.Click += button12_Click;
            // 
            // UseSuperitemButton
            // 
            UseSuperitemButton.BackColor = Color.FromArgb(70, 70, 70);
            UseSuperitemButton.FlatStyle = FlatStyle.Flat;
            UseSuperitemButton.ForeColor = Color.White;
            UseSuperitemButton.Location = new Point(195, 335);
            UseSuperitemButton.Name = "UseSuperitemButton";
            UseSuperitemButton.Size = new Size(150, 25);
            UseSuperitemButton.TabIndex = 32;
            UseSuperitemButton.Text = "Use Superitems";
            toolTip.SetToolTip(UseSuperitemButton, "Activate superitem functionality");
            UseSuperitemButton.UseVisualStyleBackColor = false;
            UseSuperitemButton.Click += UseSuperitem_Click;
            // 
            // QuickSetCombatAIButton
            // 
            QuickSetCombatAIButton.BackColor = Color.FromArgb(70, 70, 70);
            QuickSetCombatAIButton.FlatStyle = FlatStyle.Flat;
            QuickSetCombatAIButton.ForeColor = Color.White;
            QuickSetCombatAIButton.Location = new Point(1035, 541);
            QuickSetCombatAIButton.Name = "QuickSetCombatAIButton";
            QuickSetCombatAIButton.Size = new Size(136, 30);
            QuickSetCombatAIButton.TabIndex = 7;
            QuickSetCombatAIButton.Text = "Set Combat AI by Role";
            toolTip.SetToolTip(QuickSetCombatAIButton, "Quickly set combat AI based on roles");
            QuickSetCombatAIButton.UseVisualStyleBackColor = false;
            QuickSetCombatAIButton.Click += btnSetCombatAiByRole_Click;
            // 
            // QuickSetAssistButton
            // 
            QuickSetAssistButton.BackColor = Color.FromArgb(70, 70, 70);
            QuickSetAssistButton.FlatStyle = FlatStyle.Flat;
            QuickSetAssistButton.ForeColor = Color.White;
            QuickSetAssistButton.Location = new Point(930, 541);
            QuickSetAssistButton.Name = "QuickSetAssistButton";
            QuickSetAssistButton.Size = new Size(99, 30);
            QuickSetAssistButton.TabIndex = 6;
            QuickSetAssistButton.Text = "ALL AI_ASSIST";
            toolTip.SetToolTip(QuickSetAssistButton, "Set all bots to assist mode");
            QuickSetAssistButton.UseVisualStyleBackColor = false;
            QuickSetAssistButton.Click += btnAllAiAssist_Click;
            // 
            // UnexploredGalsButton
            // 
            UnexploredGalsButton.BackColor = Color.FromArgb(70, 70, 70);
            UnexploredGalsButton.FlatStyle = FlatStyle.Flat;
            UnexploredGalsButton.ForeColor = Color.White;
            UnexploredGalsButton.Location = new Point(207, 10);
            UnexploredGalsButton.Name = "UnexploredGalsButton";
            UnexploredGalsButton.Size = new Size(149, 25);
            UnexploredGalsButton.TabIndex = 7;
            UnexploredGalsButton.Text = "Unexplored Gals Left";
            toolTip.SetToolTip(UnexploredGalsButton, "Show unexplored galaxies");
            UnexploredGalsButton.UseVisualStyleBackColor = false;
            UnexploredGalsButton.Click += button5_unexploredGalaxiesLeft_Click;
            // 
            // AllowLootingButton
            // 
            AllowLootingButton.BackColor = Color.FromArgb(70, 70, 70);
            AllowLootingButton.FlatStyle = FlatStyle.Flat;
            AllowLootingButton.ForeColor = Color.White;
            AllowLootingButton.Location = new Point(195, 410);
            AllowLootingButton.Name = "AllowLootingButton";
            AllowLootingButton.Size = new Size(150, 25);
            AllowLootingButton.TabIndex = 26;
            AllowLootingButton.Text = "Allow Looting";
            toolTip.SetToolTip(AllowLootingButton, "Toggle looting permissions");
            AllowLootingButton.UseVisualStyleBackColor = false;
            AllowLootingButton.Click += button22_Click;
            // 
            // ResetProspectCooldownsButton
            // 
            ResetProspectCooldownsButton.BackColor = Color.FromArgb(70, 70, 70);
            ResetProspectCooldownsButton.FlatStyle = FlatStyle.Flat;
            ResetProspectCooldownsButton.ForeColor = Color.White;
            ResetProspectCooldownsButton.Location = new Point(6, 41);
            ResetProspectCooldownsButton.Name = "ResetProspectCooldownsButton";
            ResetProspectCooldownsButton.Size = new Size(175, 25);
            ResetProspectCooldownsButton.TabIndex = 8;
            ResetProspectCooldownsButton.Text = "Reset Prospecting Cooldowns";
            toolTip.SetToolTip(ResetProspectCooldownsButton, "Reset prospecting cooldown timers");
            ResetProspectCooldownsButton.UseVisualStyleBackColor = false;
            ResetProspectCooldownsButton.Click += button6_resetProspectingCooldowns_Click;
            // 
            // FireAtWillButton
            // 
            FireAtWillButton.BackColor = Color.FromArgb(70, 70, 70);
            FireAtWillButton.FlatStyle = FlatStyle.Flat;
            FireAtWillButton.ForeColor = Color.White;
            FireAtWillButton.Location = new Point(195, 235);
            FireAtWillButton.Name = "FireAtWillButton";
            FireAtWillButton.Size = new Size(150, 25);
            FireAtWillButton.TabIndex = 25;
            FireAtWillButton.Text = "Fire At Will";
            toolTip.SetToolTip(FireAtWillButton, "Enable fire at will mode");
            FireAtWillButton.UseVisualStyleBackColor = false;
            FireAtWillButton.Click += button21_Click;
            // 
            // ProsectableGalsButton
            // 
            ProsectableGalsButton.BackColor = Color.FromArgb(70, 70, 70);
            ProsectableGalsButton.FlatStyle = FlatStyle.Flat;
            ProsectableGalsButton.ForeColor = Color.White;
            ProsectableGalsButton.Location = new Point(6, 10);
            ProsectableGalsButton.Name = "ProsectableGalsButton";
            ProsectableGalsButton.Size = new Size(175, 25);
            ProsectableGalsButton.TabIndex = 9;
            ProsectableGalsButton.Text = "Prospectable Gals Left";
            toolTip.SetToolTip(ProsectableGalsButton, "Show prospectable galaxies");
            ProsectableGalsButton.UseVisualStyleBackColor = false;
            ProsectableGalsButton.Click += button7_prospectableGalsLeft_Click;
            // 
            // AllowCombatMovementButton
            // 
            AllowCombatMovementButton.BackColor = Color.FromArgb(70, 70, 70);
            AllowCombatMovementButton.FlatStyle = FlatStyle.Flat;
            AllowCombatMovementButton.ForeColor = Color.White;
            AllowCombatMovementButton.Location = new Point(195, 385);
            AllowCombatMovementButton.Name = "AllowCombatMovementButton";
            AllowCombatMovementButton.Size = new Size(150, 25);
            AllowCombatMovementButton.TabIndex = 24;
            AllowCombatMovementButton.Text = "Allow Combat Movement";
            toolTip.SetToolTip(AllowCombatMovementButton, "Toggle combat movement");
            AllowCombatMovementButton.UseVisualStyleBackColor = false;
            AllowCombatMovementButton.Click += button20_Click;
            // 
            // AutobrakeButton
            // 
            AutobrakeButton.BackColor = Color.FromArgb(70, 70, 70);
            AutobrakeButton.FlatStyle = FlatStyle.Flat;
            AutobrakeButton.ForeColor = Color.White;
            AutobrakeButton.Location = new Point(195, 260);
            AutobrakeButton.Name = "AutobrakeButton";
            AutobrakeButton.Size = new Size(150, 25);
            AutobrakeButton.TabIndex = 20;
            AutobrakeButton.Text = "Auto Brake";
            toolTip.SetToolTip(AutobrakeButton, "Activate auto braking");
            AutobrakeButton.UseVisualStyleBackColor = false;
            AutobrakeButton.Click += button17_Click;
            // 
            // AutoPilotAllButton
            // 
            AutoPilotAllButton.BackColor = Color.FromArgb(70, 70, 70);
            AutoPilotAllButton.FlatStyle = FlatStyle.Flat;
            AutoPilotAllButton.ForeColor = Color.White;
            AutoPilotAllButton.Location = new Point(195, 455);
            AutoPilotAllButton.Name = "AutoPilotAllButton";
            AutoPilotAllButton.Size = new Size(150, 25);
            AutoPilotAllButton.TabIndex = 16;
            AutoPilotAllButton.Text = "Autopilot All";
            toolTip.SetToolTip(AutoPilotAllButton, "Set autopilot for all bots");
            AutoPilotAllButton.UseVisualStyleBackColor = false;
            AutoPilotAllButton.Click += button13_Click;
            // 
            // UndockButton
            // 
            UndockButton.BackColor = Color.FromArgb(70, 70, 70);
            UndockButton.FlatStyle = FlatStyle.Flat;
            UndockButton.ForeColor = Color.White;
            UndockButton.Location = new Point(270, 360);
            UndockButton.Name = "UndockButton";
            UndockButton.Size = new Size(75, 25);
            UndockButton.TabIndex = 18;
            UndockButton.Text = "Undock";
            toolTip.SetToolTip(UndockButton, "Undock the ship");
            UndockButton.UseVisualStyleBackColor = false;
            UndockButton.Click += button15_Click;
            // 
            // DockButton
            // 
            DockButton.BackColor = Color.FromArgb(70, 70, 70);
            DockButton.FlatStyle = FlatStyle.Flat;
            DockButton.ForeColor = Color.White;
            DockButton.Location = new Point(195, 360);
            DockButton.Name = "DockButton";
            DockButton.Size = new Size(75, 25);
            DockButton.TabIndex = 17;
            DockButton.Text = "Dock";
            toolTip.SetToolTip(DockButton, "Dock the ship");
            DockButton.UseVisualStyleBackColor = false;
            DockButton.Click += button14_Click;
            // 
            // btnToggleFCAmplifier
            // 
            btnToggleFCAmplifier.BackColor = Color.FromArgb(70, 70, 70);
            btnToggleFCAmplifier.FlatStyle = FlatStyle.Flat;
            btnToggleFCAmplifier.ForeColor = Color.White;
            btnToggleFCAmplifier.Location = new Point(195, 175);
            btnToggleFCAmplifier.Name = "btnToggleFCAmplifier";
            btnToggleFCAmplifier.Size = new Size(150, 30);
            btnToggleFCAmplifier.TabIndex = 1;
            btnToggleFCAmplifier.Text = "FC Amplifier: OFF";
            toolTip.SetToolTip(btnToggleFCAmplifier, "Toggle FC Amplifier");
            btnToggleFCAmplifier.UseVisualStyleBackColor = false;
            btnToggleFCAmplifier.Click += btnToggleFCAmplifier_Click;
            // 
            // btnLayDrones
            // 
            btnLayDrones.BackColor = Color.FromArgb(70, 70, 70);
            btnLayDrones.FlatStyle = FlatStyle.Flat;
            btnLayDrones.ForeColor = Color.White;
            btnLayDrones.Location = new Point(195, 15);
            btnLayDrones.Name = "btnLayDrones";
            btnLayDrones.Size = new Size(150, 30);
            btnLayDrones.TabIndex = 2;
            btnLayDrones.Text = "Lay Drones";
            toolTip.SetToolTip(btnLayDrones, "Deploy drones");
            btnLayDrones.UseVisualStyleBackColor = false;
            btnLayDrones.Click += btnLayDrones_Click;
            // 
            // btnScoopOwnedDrones
            // 
            btnScoopOwnedDrones.BackColor = Color.FromArgb(70, 70, 70);
            btnScoopOwnedDrones.FlatStyle = FlatStyle.Flat;
            btnScoopOwnedDrones.ForeColor = Color.White;
            btnScoopOwnedDrones.Location = new Point(195, 55);
            btnScoopOwnedDrones.Name = "btnScoopOwnedDrones";
            btnScoopOwnedDrones.Size = new Size(150, 30);
            btnScoopOwnedDrones.TabIndex = 3;
            btnScoopOwnedDrones.Text = "Scoop Owned Drones";
            toolTip.SetToolTip(btnScoopOwnedDrones, "Scoop up owned drones");
            btnScoopOwnedDrones.UseVisualStyleBackColor = false;
            btnScoopOwnedDrones.Click += btnScoopOwnedDrones_Click;
            // 
            // btnEnableTravelAura
            // 
            btnEnableTravelAura.BackColor = Color.FromArgb(70, 70, 70);
            btnEnableTravelAura.FlatStyle = FlatStyle.Flat;
            btnEnableTravelAura.ForeColor = Color.White;
            btnEnableTravelAura.Location = new Point(195, 135);
            btnEnableTravelAura.Name = "btnEnableTravelAura";
            btnEnableTravelAura.Size = new Size(150, 30);
            btnEnableTravelAura.TabIndex = 4;
            btnEnableTravelAura.Text = "Enable Travel Aura";
            toolTip.SetToolTip(btnEnableTravelAura, "Activate travel aura");
            btnEnableTravelAura.UseVisualStyleBackColor = false;
            btnEnableTravelAura.Click += btnEnableTravelAura_Click;
            // 
            // btnCombatAuras
            // 
            btnCombatAuras.BackColor = Color.FromArgb(70, 70, 70);
            btnCombatAuras.FlatStyle = FlatStyle.Flat;
            btnCombatAuras.ForeColor = Color.White;
            btnCombatAuras.Location = new Point(195, 95);
            btnCombatAuras.Name = "btnCombatAuras";
            btnCombatAuras.Size = new Size(150, 30);
            btnCombatAuras.TabIndex = 5;
            btnCombatAuras.Text = "Combat Auras";
            toolTip.SetToolTip(btnCombatAuras, "Activate combat auras");
            btnCombatAuras.UseVisualStyleBackColor = false;
            btnCombatAuras.Click += btnCombatAuras_Click;
            // 
            // btnCommandAPToLeader
            // 
            btnCommandAPToLeader.BackColor = Color.FromArgb(70, 70, 70);
            btnCommandAPToLeader.FlatStyle = FlatStyle.Flat;
            btnCommandAPToLeader.ForeColor = Color.White;
            btnCommandAPToLeader.Location = new Point(10, 10);
            btnCommandAPToLeader.Name = "btnCommandAPToLeader";
            btnCommandAPToLeader.Size = new Size(150, 30);
            btnCommandAPToLeader.TabIndex = 0;
            btnCommandAPToLeader.Text = "AP To Leader";
            toolTip.SetToolTip(btnCommandAPToLeader, "Command all bots to autopilot to leader");
            btnCommandAPToLeader.UseVisualStyleBackColor = false;
            btnCommandAPToLeader.Click += btnCommandAPToLeader_Click;
            // 
            // btnCommandAPToLeaderTarget
            // 
            btnCommandAPToLeaderTarget.BackColor = Color.FromArgb(70, 70, 70);
            btnCommandAPToLeaderTarget.FlatStyle = FlatStyle.Flat;
            btnCommandAPToLeaderTarget.ForeColor = Color.White;
            btnCommandAPToLeaderTarget.Location = new Point(10, 50);
            btnCommandAPToLeaderTarget.Name = "btnCommandAPToLeaderTarget";
            btnCommandAPToLeaderTarget.Size = new Size(150, 30);
            btnCommandAPToLeaderTarget.TabIndex = 1;
            btnCommandAPToLeaderTarget.Text = "AP To Leader Target";
            toolTip.SetToolTip(btnCommandAPToLeaderTarget, "Autopilot to leader's target");
            btnCommandAPToLeaderTarget.UseVisualStyleBackColor = false;
            btnCommandAPToLeaderTarget.Click += btnCommandAPToLeaderTarget_Click;
            // 
            // btnCommandSetPriorityTarget
            // 
            btnCommandSetPriorityTarget.BackColor = Color.FromArgb(70, 70, 70);
            btnCommandSetPriorityTarget.FlatStyle = FlatStyle.Flat;
            btnCommandSetPriorityTarget.ForeColor = Color.White;
            btnCommandSetPriorityTarget.Location = new Point(10, 90);
            btnCommandSetPriorityTarget.Name = "btnCommandSetPriorityTarget";
            btnCommandSetPriorityTarget.Size = new Size(150, 30);
            btnCommandSetPriorityTarget.TabIndex = 2;
            btnCommandSetPriorityTarget.Text = "Set Priority Target";
            toolTip.SetToolTip(btnCommandSetPriorityTarget, "Set a priority target for bots");
            btnCommandSetPriorityTarget.UseVisualStyleBackColor = false;
            btnCommandSetPriorityTarget.Click += btnCommandSetPriorityTarget_Click;
            // 
            // btnCommandAPToLeaderTargetSpeedUp
            // 
            btnCommandAPToLeaderTargetSpeedUp.BackColor = Color.FromArgb(70, 70, 70);
            btnCommandAPToLeaderTargetSpeedUp.FlatStyle = FlatStyle.Flat;
            btnCommandAPToLeaderTargetSpeedUp.ForeColor = Color.White;
            btnCommandAPToLeaderTargetSpeedUp.Location = new Point(10, 130);
            btnCommandAPToLeaderTargetSpeedUp.Name = "btnCommandAPToLeaderTargetSpeedUp";
            btnCommandAPToLeaderTargetSpeedUp.Size = new Size(150, 30);
            btnCommandAPToLeaderTargetSpeedUp.TabIndex = 3;
            btnCommandAPToLeaderTargetSpeedUp.Text = "Fast AP to Target";
            toolTip.SetToolTip(btnCommandAPToLeaderTargetSpeedUp, "Autopilot to target with increased speed");
            btnCommandAPToLeaderTargetSpeedUp.UseVisualStyleBackColor = false;
            btnCommandAPToLeaderTargetSpeedUp.Click += btnCommandAPToLeaderTargetSpeedUp_Click;
            // 
            // btnCommandWarpAllExceptLeader
            // 
            btnCommandWarpAllExceptLeader.BackColor = Color.FromArgb(70, 70, 70);
            btnCommandWarpAllExceptLeader.FlatStyle = FlatStyle.Flat;
            btnCommandWarpAllExceptLeader.ForeColor = Color.White;
            btnCommandWarpAllExceptLeader.Location = new Point(10, 170);
            btnCommandWarpAllExceptLeader.Name = "btnCommandWarpAllExceptLeader";
            btnCommandWarpAllExceptLeader.Size = new Size(150, 30);
            btnCommandWarpAllExceptLeader.TabIndex = 4;
            btnCommandWarpAllExceptLeader.Text = "Warp All Except Leader";
            toolTip.SetToolTip(btnCommandWarpAllExceptLeader, "Warp all bots except the leader");
            btnCommandWarpAllExceptLeader.UseVisualStyleBackColor = false;
            btnCommandWarpAllExceptLeader.Click += btnCommandWarpAllExceptLeader_Click;
            // 
            // btnCommandUnsetPriorityTarget
            // 
            btnCommandUnsetPriorityTarget.BackColor = Color.FromArgb(70, 70, 70);
            btnCommandUnsetPriorityTarget.FlatStyle = FlatStyle.Flat;
            btnCommandUnsetPriorityTarget.ForeColor = Color.White;
            btnCommandUnsetPriorityTarget.Location = new Point(10, 210);
            btnCommandUnsetPriorityTarget.Name = "btnCommandUnsetPriorityTarget";
            btnCommandUnsetPriorityTarget.Size = new Size(150, 30);
            btnCommandUnsetPriorityTarget.TabIndex = 5;
            btnCommandUnsetPriorityTarget.Text = "Unset Priority Target";
            toolTip.SetToolTip(btnCommandUnsetPriorityTarget, "Remove the priority target");
            btnCommandUnsetPriorityTarget.UseVisualStyleBackColor = false;
            btnCommandUnsetPriorityTarget.Click += btnCommandUnsetPriorityTarget_Click;
            // 
            // btnCommandUnsetForcedGalaxy
            // 
            btnCommandUnsetForcedGalaxy.BackColor = Color.FromArgb(70, 70, 70);
            btnCommandUnsetForcedGalaxy.FlatStyle = FlatStyle.Flat;
            btnCommandUnsetForcedGalaxy.ForeColor = Color.White;
            btnCommandUnsetForcedGalaxy.Location = new Point(10, 250);
            btnCommandUnsetForcedGalaxy.Name = "btnCommandUnsetForcedGalaxy";
            btnCommandUnsetForcedGalaxy.Size = new Size(150, 30);
            btnCommandUnsetForcedGalaxy.TabIndex = 6;
            btnCommandUnsetForcedGalaxy.Text = "Unset Forced Galaxy";
            toolTip.SetToolTip(btnCommandUnsetForcedGalaxy, "Unset the forced galaxy setting");
            btnCommandUnsetForcedGalaxy.UseVisualStyleBackColor = false;
            btnCommandUnsetForcedGalaxy.Click += btnCommandUnsetForcedGalaxy_Click;
            // 
            // btnCommandRoleBasedFormation
            // 
            btnCommandRoleBasedFormation.BackColor = Color.FromArgb(70, 70, 70);
            btnCommandRoleBasedFormation.FlatStyle = FlatStyle.Flat;
            btnCommandRoleBasedFormation.ForeColor = Color.White;
            btnCommandRoleBasedFormation.Location = new Point(10, 290);
            btnCommandRoleBasedFormation.Name = "btnCommandRoleBasedFormation";
            btnCommandRoleBasedFormation.Size = new Size(150, 30);
            btnCommandRoleBasedFormation.TabIndex = 7;
            btnCommandRoleBasedFormation.Text = "Role-Based Formation";
            toolTip.SetToolTip(btnCommandRoleBasedFormation, "Organize bots into role-based formation");
            btnCommandRoleBasedFormation.UseVisualStyleBackColor = false;
            btnCommandRoleBasedFormation.Click += btnCommandRoleBasedFormation_Click;
            // 
            // btnCommandF9
            // 
            btnCommandF9.BackColor = Color.FromArgb(70, 70, 70);
            btnCommandF9.FlatStyle = FlatStyle.Flat;
            btnCommandF9.ForeColor = Color.White;
            btnCommandF9.Location = new Point(10, 330);
            btnCommandF9.Name = "btnCommandF9";
            btnCommandF9.Size = new Size(150, 30);
            btnCommandF9.TabIndex = 8;
            btnCommandF9.Text = "F9 Command";
            toolTip.SetToolTip(btnCommandF9, "Execute F9 command");
            btnCommandF9.UseVisualStyleBackColor = false;
            btnCommandF9.Click += btnCommandF9_Click;
            // 
            // btnCommandStopShipsInSameGalAsLeader
            // 
            btnCommandStopShipsInSameGalAsLeader.BackColor = Color.FromArgb(70, 70, 70);
            btnCommandStopShipsInSameGalAsLeader.FlatStyle = FlatStyle.Flat;
            btnCommandStopShipsInSameGalAsLeader.ForeColor = Color.White;
            btnCommandStopShipsInSameGalAsLeader.Location = new Point(10, 370);
            btnCommandStopShipsInSameGalAsLeader.Name = "btnCommandStopShipsInSameGalAsLeader";
            btnCommandStopShipsInSameGalAsLeader.Size = new Size(150, 30);
            btnCommandStopShipsInSameGalAsLeader.TabIndex = 9;
            btnCommandStopShipsInSameGalAsLeader.Text = "Stop Ships in Leader's Gal";
            toolTip.SetToolTip(btnCommandStopShipsInSameGalAsLeader, "Stop ships in the leader's galaxy");
            btnCommandStopShipsInSameGalAsLeader.UseVisualStyleBackColor = false;
            btnCommandStopShipsInSameGalAsLeader.Click += btnCommandStopShipsInSameGalAsLeader_Click;
            // 
            // btnCommandGetToLeadersGal
            // 
            btnCommandGetToLeadersGal.BackColor = Color.FromArgb(70, 70, 70);
            btnCommandGetToLeadersGal.FlatStyle = FlatStyle.Flat;
            btnCommandGetToLeadersGal.ForeColor = Color.White;
            btnCommandGetToLeadersGal.Location = new Point(10, 410);
            btnCommandGetToLeadersGal.Name = "btnCommandGetToLeadersGal";
            btnCommandGetToLeadersGal.Size = new Size(150, 30);
            btnCommandGetToLeadersGal.TabIndex = 10;
            btnCommandGetToLeadersGal.Text = "Get to Leader's Gal";
            toolTip.SetToolTip(btnCommandGetToLeadersGal, "Navigate to the leader's galaxy");
            btnCommandGetToLeadersGal.UseVisualStyleBackColor = false;
            btnCommandGetToLeadersGal.Click += btnCommandGetToLeadersGal_Click;
            // 
            // btnCommandSetLeader
            // 
            btnCommandSetLeader.BackColor = Color.FromArgb(70, 70, 70);
            btnCommandSetLeader.FlatStyle = FlatStyle.Flat;
            btnCommandSetLeader.ForeColor = Color.White;
            btnCommandSetLeader.Location = new Point(10, 450);
            btnCommandSetLeader.Name = "btnCommandSetLeader";
            btnCommandSetLeader.Size = new Size(150, 30);
            btnCommandSetLeader.TabIndex = 11;
            btnCommandSetLeader.Text = "Set Leader";
            toolTip.SetToolTip(btnCommandSetLeader, "Assign a leader bot");
            btnCommandSetLeader.UseVisualStyleBackColor = false;
            btnCommandSetLeader.Click += btnCommandSetLeader_Click;
            // 
            // OpenCommandsButton
            // 
            OpenCommandsButton.BackColor = Color.FromArgb(70, 70, 70);
            OpenCommandsButton.FlatStyle = FlatStyle.Flat;
            OpenCommandsButton.ForeColor = Color.White;
            OpenCommandsButton.Location = new Point(1177, 541);
            OpenCommandsButton.Name = "OpenCommandsButton";
            OpenCommandsButton.Size = new Size(123, 30);
            OpenCommandsButton.TabIndex = 5;
            OpenCommandsButton.Text = "Open Commands";
            toolTip.SetToolTip(OpenCommandsButton, "Open the Commands tab");
            OpenCommandsButton.UseVisualStyleBackColor = false;
            OpenCommandsButton.Click += btnOpenCommands_Click;
            // 
            // ThemeSwitchButton
            // 
            ThemeSwitchButton.BackColor = Color.FromArgb(70, 70, 70);
            ThemeSwitchButton.FlatStyle = FlatStyle.Flat;
            ThemeSwitchButton.ForeColor = Color.White;
            ThemeSwitchButton.Location = new Point(0, 31);
            ThemeSwitchButton.Name = "ThemeSwitchButton";
            ThemeSwitchButton.Size = new Size(150, 30);
            ThemeSwitchButton.TabIndex = 33;
            ThemeSwitchButton.Text = "Switch Theme";
            toolTip.SetToolTip(ThemeSwitchButton, "Toggle between Dark and Light themes");
            ThemeSwitchButton.UseVisualStyleBackColor = false;
            ThemeSwitchButton.Click += ThemeSwitchButton_Click;
            // 
            // DumpGuiTreeButton
            // 
            DumpGuiTreeButton.Location = new Point(0, 0);
            DumpGuiTreeButton.Name = "DumpGuiTreeButton";
            DumpGuiTreeButton.Size = new Size(75, 23);
            DumpGuiTreeButton.TabIndex = 0;
            // 
            // ConsoleLabel
            // 
            ConsoleLabel.AutoSize = true;
            ConsoleLabel.Location = new Point(180, 5);
            ConsoleLabel.Name = "ConsoleLabel";
            ConsoleLabel.Size = new Size(50, 15);
            ConsoleLabel.TabIndex = 0;
            ConsoleLabel.Text = "Console";
            // 
            // botStatusPanel
            // 
            botStatusPanel.BackColor = Color.FromArgb(30, 30, 30);
            botStatusPanel.BorderStyle = BorderStyle.FixedSingle;
            botStatusPanel.Location = new Point(420, 10);
            botStatusPanel.Name = "botStatusPanel";
            botStatusPanel.Padding = new Padding(1);
            botStatusPanel.Size = new Size(500, 525);
            botStatusPanel.TabIndex = 0;
            // 
            // MainTabPanel
            // 
            MainTabPanel.BackColor = Color.FromArgb(50, 50, 50);
            MainTabPanel.Controls.Add(OpenShipPlannerButton);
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
            MainTabPanel.Controls.Add(RemoveAllBotInstancesButton);
            MainTabPanel.Controls.Add(SetAIAllButton);
            MainTabPanel.Location = new Point(0, 0);
            MainTabPanel.Name = "MainTabPanel";
            MainTabPanel.Size = new Size(370, 496);
            MainTabPanel.TabIndex = 0;
            // 
            // OpenShipPlannerButton
            // 
            OpenShipPlannerButton.BackColor = Color.FromArgb(70, 70, 70);
            OpenShipPlannerButton.FlatStyle = FlatStyle.Flat;
            OpenShipPlannerButton.ForeColor = Color.White;
            OpenShipPlannerButton.Location = new Point(10, 336);
            OpenShipPlannerButton.Name = "OpenShipPlannerButton";
            OpenShipPlannerButton.Size = new Size(150, 25);
            OpenShipPlannerButton.TabIndex = 99;
            OpenShipPlannerButton.Text = "Ship Planner";
            OpenShipPlannerButton.UseVisualStyleBackColor = false;
            OpenShipPlannerButton.Click += OpenShipPlannerButton_Click;
            // 
            // RenderModeLabel
            // 
            RenderModeLabel.AutoSize = true;
            RenderModeLabel.Location = new Point(10, 260);
            RenderModeLabel.Name = "RenderModeLabel";
            RenderModeLabel.Size = new Size(78, 15);
            RenderModeLabel.TabIndex = 31;
            RenderModeLabel.Text = "Render Mode";
            // 
            // TasksTabPanel
            // 
            TasksTabPanel.BackColor = Color.FromArgb(50, 50, 50);
            TasksTabPanel.Controls.Add(ChangeToProspectorShipButton);
            TasksTabPanel.Controls.Add(ChangeToMainShipButton);
            TasksTabPanel.Location = new Point(0, 0);
            TasksTabPanel.Name = "TasksTabPanel";
            TasksTabPanel.Size = new Size(370, 496);
            TasksTabPanel.TabIndex = 0;
            // 
            // tabControlUI
            // 
            tabControlUI.Controls.Add(tabPageMain);
            tabControlUI.Controls.Add(tabPageCommands);
            tabControlUI.Controls.Add(tabPageMisc);
            tabControlUI.Controls.Add(tabPageProspecting);
            tabControlUI.Controls.Add(tabPageTasks);
            tabControlUI.Location = new Point(930, 15);
            tabControlUI.Name = "tabControlUI";
            tabControlUI.SelectedIndex = 0;
            tabControlUI.Size = new Size(370, 520);
            tabControlUI.TabIndex = 3;
            // 
            // tabPageMain
            // 
            tabPageMain.Controls.Add(MainTabPanel);
            tabPageMain.Location = new Point(4, 24);
            tabPageMain.Name = "tabPageMain";
            tabPageMain.Padding = new Padding(3);
            tabPageMain.Size = new Size(362, 492);
            tabPageMain.TabIndex = 1;
            tabPageMain.Text = "Main";
            tabPageMain.UseVisualStyleBackColor = true;
            // 
            // tabPageCommands
            // 
            tabPageCommands.Controls.Add(CommandsTabPanel);
            tabPageCommands.Location = new Point(4, 24);
            tabPageCommands.Name = "tabPageCommands";
            tabPageCommands.Padding = new Padding(3);
            tabPageCommands.Size = new Size(362, 492);
            tabPageCommands.TabIndex = 2;
            tabPageCommands.Text = "Commands";
            tabPageCommands.UseVisualStyleBackColor = true;
            // 
            // CommandsTabPanel
            // 
            CommandsTabPanel.BackColor = Color.FromArgb(50, 50, 50);
            CommandsTabPanel.Controls.Add(UseWarpersButton);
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
            CommandsTabPanel.Location = new Point(0, 0);
            CommandsTabPanel.Name = "CommandsTabPanel";
            CommandsTabPanel.Size = new Size(362, 502);
            CommandsTabPanel.TabIndex = 0;
            // 
            // tabPageMisc
            // 
            tabPageMisc.Controls.Add(MiscTabPanel);
            tabPageMisc.Location = new Point(4, 24);
            tabPageMisc.Name = "tabPageMisc";
            tabPageMisc.Padding = new Padding(3);
            tabPageMisc.Size = new Size(362, 492);
            tabPageMisc.TabIndex = 3;
            tabPageMisc.Text = "Misc";
            tabPageMisc.UseVisualStyleBackColor = true;
            // 
            // MiscTabPanel
            // 
            MiscTabPanel.BackColor = Color.FromArgb(50, 50, 50);
            MiscTabPanel.Controls.Add(DumpGuiTreeButton);
            MiscTabPanel.Controls.Add(ThemeSwitchButton);
            MiscTabPanel.Location = new Point(0, 0);
            MiscTabPanel.Name = "MiscTabPanel";
            MiscTabPanel.Size = new Size(362, 502);
            MiscTabPanel.TabIndex = 0;
            // 
            // tabPageProspecting
            // 
            tabPageProspecting.Controls.Add(ProspectingTabPanel);
            tabPageProspecting.Location = new Point(4, 24);
            tabPageProspecting.Name = "tabPageProspecting";
            tabPageProspecting.Padding = new Padding(3);
            tabPageProspecting.Size = new Size(362, 492);
            tabPageProspecting.TabIndex = 4;
            tabPageProspecting.Text = "Prospecting";
            tabPageProspecting.UseVisualStyleBackColor = true;
            // 
            // ProspectingTabPanel
            // 
            ProspectingTabPanel.BackColor = Color.FromArgb(50, 50, 50);
            ProspectingTabPanel.Controls.Add(ResetProspectCooldownsButton);
            ProspectingTabPanel.Controls.Add(ProsectableGalsButton);
            ProspectingTabPanel.Controls.Add(UnexploredGalsButton);
            ProspectingTabPanel.Location = new Point(0, 0);
            ProspectingTabPanel.Name = "ProspectingTabPanel";
            ProspectingTabPanel.Size = new Size(362, 502);
            ProspectingTabPanel.TabIndex = 0;
            // 
            // tabPageTasks
            // 
            tabPageTasks.Controls.Add(TasksTabPanel);
            tabPageTasks.Location = new Point(4, 24);
            tabPageTasks.Name = "tabPageTasks";
            tabPageTasks.Size = new Size(362, 492);
            tabPageTasks.TabIndex = 1;
            tabPageTasks.Text = "Tasks";
            tabPageTasks.UseVisualStyleBackColor = true;
            // 
            // priorityTargetLabel
            // 
            priorityTargetLabel.Font = new Font("Arial", 10F, FontStyle.Bold, GraphicsUnit.Point);
            priorityTargetLabel.ForeColor = Color.Red;
            priorityTargetLabel.Location = new Point(10, 550);
            priorityTargetLabel.Name = "priorityTargetLabel";
            priorityTargetLabel.Size = new Size(400, 20);
            priorityTargetLabel.TabIndex = 0;
            priorityTargetLabel.Text = "Priority Target: None";
            // 
            // UseWarpersButton
            // 
            UseWarpersButton.BackColor = Color.FromArgb(70, 70, 70);
            UseWarpersButton.FlatStyle = FlatStyle.Flat;
            UseWarpersButton.ForeColor = Color.White;
            UseWarpersButton.Location = new Point(195, 304);
            UseWarpersButton.Name = "UseWarpersButton";
            UseWarpersButton.Size = new Size(150, 25);
            UseWarpersButton.TabIndex = 33;
            UseWarpersButton.Text = "Use Warpers";
            toolTip.SetToolTip(UseWarpersButton, "Activate superitem functionality");
            UseWarpersButton.UseVisualStyleBackColor = false;
            UseWarpersButton.Click += UseWarperButton_Click;
            // 
            // BotWindow
            // 
            AutoScaleMode = AutoScaleMode.None;
            AutoScroll = true;
            AutoSize = true;
            AutoSizeMode = AutoSizeMode.GrowAndShrink;
            BackColor = Color.FromArgb(45, 45, 48);
            ClientSize = new Size(1200, 680);
            Controls.Add(priorityTargetLabel);
            Controls.Add(QuickSetFCBotButton);
            Controls.Add(OpenCommandsButton);
            Controls.Add(ConsoleLabel);
            Controls.Add(QuickSetAssistButton);
            Controls.Add(consoleText);
            Controls.Add(tabControlUI);
            Controls.Add(botStatusPanel);
            Controls.Add(QuickSetCombatAIButton);
            Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            ForeColor = Color.White;
            MaximumSize = new Size(87500, 75000);
            Name = "BotWindow";
            Text = "SS Bot";
            FormClosing += BotWindow_FormClosing;
            Load += Form1_Load;
            MainTabPanel.ResumeLayout(false);
            MainTabPanel.PerformLayout();
            TasksTabPanel.ResumeLayout(false);
            tabControlUI.ResumeLayout(false);
            tabPageMain.ResumeLayout(false);
            tabPageCommands.ResumeLayout(false);
            CommandsTabPanel.ResumeLayout(false);
            tabPageMisc.ResumeLayout(false);
            MiscTabPanel.ResumeLayout(false);
            tabPageProspecting.ResumeLayout(false);
            ProspectingTabPanel.ResumeLayout(false);
            tabPageTasks.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button AddBotInstanceButton;
        private Button CloseAltsButton;
        private Button RemoveAllBotInstancesButton;
        private Button UseWarpersButton;
    }
}
