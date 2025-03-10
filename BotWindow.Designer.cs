namespace ssbot_6_cs
{
    partial class BotWindow
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        /// 

        // Defining Bottom Buttons
        private Button btnOpenCommands;
        private Button btnAllAiAssist;
        private Button btnSetCombatAiByRole;       
        private void InitializeComponent()
        {
            consoleText = new RichTextBox();
            label1 = new Label();
            botStatusPanel = new Panel();
            panel1 = new Panel();
            button26 = new Button();
            label3 = new Label();
            button11 = new Button();
            renderModeComboBox = new ComboBox();
            button1 = new Button();
            button25 = new Button();
            button3 = new Button();
            button24 = new Button();
            button4 = new Button();
            button23 = new Button();
            button5 = new Button();
            button22 = new Button();
            button6 = new Button();
            button21 = new Button();
            button7 = new Button();
            button20 = new Button();
            button8 = new Button();
            button19 = new Button();
            debugLabel = new Label();
            button2 = new Button();
            button9 = new Button();
            button18 = new Button();
            button10 = new Button();
            button17 = new Button();
            button12 = new Button();
            button16 = new Button();
            button13 = new Button();
            button15 = new Button();
            button14 = new Button();
            btnOpenCommands = new Button();
            btnAllAiAssist = new Button();
            btnSetCombatAiByRole = new Button();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // consoleText
            // 
            consoleText.AccessibleName = "ConsoleText";
            consoleText.BackColor = Color.FromArgb(64, 64, 64);
            consoleText.ForeColor = Color.GreenYellow;
            consoleText.Location = new Point(10, 9);
            consoleText.Margin = new Padding(3, 2, 3, 2);
            consoleText.Name = "consoleText";
            consoleText.ReadOnly = true;
            consoleText.Size = new Size(375, 488);
            consoleText.TabIndex = 0;
            consoleText.Text = "";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(150, 0);
            label1.Name = "label1";
            label1.Size = new Size(50, 15);
            label1.TabIndex = 1;
            label1.Text = "Console";
            // 
            // botStatusPanel
            // 
            botStatusPanel.BackColor = Color.FromArgb(64, 64, 64);
            botStatusPanel.Location = new Point(3, 2);
            botStatusPanel.Margin = new Padding(3, 2, 3, 2);
            botStatusPanel.Name = "botStatusPanel";
            botStatusPanel.Padding = new Padding(1);
            botStatusPanel.Size = new Size(491, 485);
            botStatusPanel.TabIndex = 2;
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.Desktop;
            panel1.Controls.Add(button26);
            panel1.Controls.Add(botStatusPanel);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(button11);
            panel1.Controls.Add(renderModeComboBox);
            panel1.Controls.Add(button1);
            panel1.Controls.Add(button25);
            panel1.Controls.Add(button3);
            panel1.Controls.Add(button24);
            panel1.Controls.Add(button4);
            panel1.Controls.Add(button23);
            panel1.Controls.Add(button5);
            panel1.Controls.Add(button22);
            panel1.Controls.Add(button6);
            panel1.Controls.Add(button21);
            panel1.Controls.Add(button7);
            panel1.Controls.Add(button20);
            panel1.Controls.Add(button8);
            panel1.Controls.Add(button19);
            panel1.Controls.Add(debugLabel);
            panel1.Controls.Add(button2);
            panel1.Controls.Add(button9);
            panel1.Controls.Add(button18);
            panel1.Controls.Add(button10);
            panel1.Controls.Add(button17);
            panel1.Controls.Add(button12);
            panel1.Controls.Add(button16);
            panel1.Controls.Add(button13);
            panel1.Controls.Add(button15);
            panel1.Controls.Add(button14);
            panel1.Location = new Point(401, 7);
            panel1.Margin = new Padding(3, 2, 3, 2);
            panel1.Name = "panel1";
            panel1.Size = new Size(873, 490);
            panel1.TabIndex = 3;
            panel1.Paint += panel1_Paint;
            // 
            // button26
            // 
            button26.BackColor = Color.DimGray;
            button26.FlatAppearance.BorderColor = SystemColors.ControlDarkDark;
            button26.FlatAppearance.CheckedBackColor = Color.White;
            button26.ForeColor = Color.White;
            button26.Location = new Point(513, 389);
            button26.Margin = new Padding(3, 2, 3, 2);
            button26.Name = "button26";
            button26.Size = new Size(175, 22);
            button26.TabIndex = 32;
            button26.Text = "Use superitems";
            button26.UseVisualStyleBackColor = false;
            button26.Click += button26_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(513, 257);
            label3.Name = "label3";
            label3.Size = new Size(78, 15);
            label3.TabIndex = 31;
            label3.Text = "Render mode";
            // 
            // button11
            // 
            button11.BackColor = Color.DimGray;
            button11.FlatAppearance.BorderColor = SystemColors.ControlDarkDark;
            button11.FlatAppearance.CheckedBackColor = Color.White;
            button11.ForeColor = Color.White;
            button11.Location = new Point(513, 30);
            button11.Margin = new Padding(3, 2, 3, 2);
            button11.Name = "button11";
            button11.Size = new Size(342, 22);
            button11.TabIndex = 14;
            button11.Text = "Add a bot instance";
            button11.UseVisualStyleBackColor = false;
            button11.Click += button11_Click;
            // 
            // renderModeComboBox
            // 
            renderModeComboBox.FormattingEnabled = true;
            renderModeComboBox.Location = new Point(513, 274);
            renderModeComboBox.Margin = new Padding(3, 2, 3, 2);
            renderModeComboBox.Name = "renderModeComboBox";
            renderModeComboBox.Size = new Size(133, 23);
            renderModeComboBox.TabIndex = 30;
            // 
            // button1
            // 
            button1.BackColor = Color.DimGray;
            button1.FlatAppearance.BorderColor = SystemColors.ControlDarkDark;
            button1.FlatAppearance.CheckedBackColor = Color.White;
            button1.ForeColor = Color.White;
            button1.Location = new Point(513, 67);
            button1.Margin = new Padding(3, 2, 3, 2);
            button1.Name = "button1";
            button1.Size = new Size(82, 22);
            button1.TabIndex = 4;
            button1.Text = "Test";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button_test_Click;
            // 
            // button25
            // 
            button25.BackColor = Color.DimGray;
            button25.FlatAppearance.BorderColor = SystemColors.ControlDarkDark;
            button25.FlatAppearance.CheckedBackColor = Color.White;
            button25.ForeColor = Color.White;
            button25.Location = new Point(513, 226);
            button25.Margin = new Padding(3, 2, 3, 2);
            button25.Name = "button25";
            button25.Size = new Size(204, 22);
            button25.TabIndex = 29;
            button25.Text = "Update MC prices";
            button25.UseVisualStyleBackColor = false;
            button25.Click += button25_Click;
            // 
            // button3
            // 
            button3.BackColor = Color.DimGray;
            button3.FlatAppearance.BorderColor = SystemColors.ControlDarkDark;
            button3.FlatAppearance.CheckedBackColor = Color.White;
            button3.ForeColor = Color.White;
            button3.Location = new Point(600, 67);
            button3.Margin = new Padding(3, 2, 3, 2);
            button3.Name = "button3";
            button3.Size = new Size(105, 22);
            button3.TabIndex = 5;
            button3.Text = "Pause all bots";
            button3.UseVisualStyleBackColor = false;
            button3.Click += button_pauseAll_Click;
            // 
            // button24
            // 
            button24.BackColor = Color.DimGray;
            button24.FlatAppearance.BorderColor = SystemColors.ControlDarkDark;
            button24.FlatAppearance.CheckedBackColor = Color.White;
            button24.ForeColor = Color.White;
            button24.Location = new Point(513, 200);
            button24.Margin = new Padding(3, 2, 3, 2);
            button24.Name = "button24";
            button24.Size = new Size(204, 22);
            button24.TabIndex = 28;
            button24.Text = "All return home and pause";
            button24.UseVisualStyleBackColor = false;
            button24.Click += button24_Click;
            // 
            // button4
            // 
            button4.BackColor = Color.DimGray;
            button4.FlatAppearance.BorderColor = SystemColors.ControlDarkDark;
            button4.FlatAppearance.CheckedBackColor = Color.White;
            button4.ForeColor = Color.White;
            button4.Location = new Point(612, 95);
            button4.Margin = new Padding(3, 2, 3, 2);
            button4.Name = "button4";
            button4.Size = new Size(93, 22);
            button4.TabIndex = 6;
            button4.Text = "Clear console";
            button4.UseVisualStyleBackColor = false;
            button4.Click += button4_clearConsole_Click;
            // 
            // button23
            // 
            button23.BackColor = Color.DimGray;
            button23.FlatAppearance.BorderColor = SystemColors.ControlDarkDark;
            button23.FlatAppearance.CheckedBackColor = Color.White;
            button23.ForeColor = Color.White;
            button23.Location = new Point(693, 415);
            button23.Margin = new Padding(3, 2, 3, 2);
            button23.Name = "button23";
            button23.Size = new Size(162, 22);
            button23.TabIndex = 27;
            button23.Text = "Scoop drones";
            button23.UseVisualStyleBackColor = false;
            button23.Click += button23_Click;
            // 
            // button5
            // 
            button5.BackColor = Color.DimGray;
            button5.FlatAppearance.BorderColor = SystemColors.ControlDarkDark;
            button5.FlatAppearance.CheckedBackColor = Color.White;
            button5.ForeColor = Color.White;
            button5.Location = new Point(513, 121);
            button5.Margin = new Padding(3, 2, 3, 2);
            button5.Name = "button5";
            button5.Size = new Size(158, 22);
            button5.TabIndex = 7;
            button5.Text = "Unexplored gals left";
            button5.UseVisualStyleBackColor = false;
            button5.Click += button5_unexploredGalaxiesLeft_Click;
            // 
            // button22
            // 
            button22.BackColor = Color.DimGray;
            button22.FlatAppearance.BorderColor = SystemColors.ControlDarkDark;
            button22.FlatAppearance.CheckedBackColor = Color.White;
            button22.ForeColor = Color.White;
            button22.Location = new Point(513, 415);
            button22.Margin = new Padding(3, 2, 3, 2);
            button22.Name = "button22";
            button22.Size = new Size(175, 22);
            button22.TabIndex = 26;
            button22.Text = "Allow looting";
            button22.UseVisualStyleBackColor = false;
            button22.Click += button22_Click;
            // 
            // button6
            // 
            button6.BackColor = Color.DimGray;
            button6.FlatAppearance.BorderColor = SystemColors.ControlDarkDark;
            button6.FlatAppearance.CheckedBackColor = Color.White;
            button6.ForeColor = Color.White;
            button6.Location = new Point(513, 147);
            button6.Margin = new Padding(3, 2, 3, 2);
            button6.Name = "button6";
            button6.Size = new Size(204, 22);
            button6.TabIndex = 8;
            button6.Text = "Reset prospecting cooldowns";
            button6.UseVisualStyleBackColor = false;
            button6.Click += button6_resetProspectingCooldowns_Click;
            // 
            // button21
            // 
            button21.BackColor = Color.DimGray;
            button21.FlatAppearance.BorderColor = SystemColors.ControlDarkDark;
            button21.FlatAppearance.CheckedBackColor = Color.White;
            button21.ForeColor = Color.White;
            button21.Location = new Point(693, 441);
            button21.Margin = new Padding(3, 2, 3, 2);
            button21.Name = "button21";
            button21.Size = new Size(162, 22);
            button21.TabIndex = 25;
            button21.Text = "Fire at will";
            button21.UseVisualStyleBackColor = false;
            button21.Click += button21_Click;
            // 
            // button7
            // 
            button7.BackColor = Color.DimGray;
            button7.FlatAppearance.BorderColor = SystemColors.ControlDarkDark;
            button7.FlatAppearance.CheckedBackColor = Color.White;
            button7.ForeColor = Color.White;
            button7.Location = new Point(675, 121);
            button7.Margin = new Padding(3, 2, 3, 2);
            button7.Name = "button7";
            button7.Size = new Size(152, 22);
            button7.TabIndex = 9;
            button7.Text = "Prospectable gals left";
            button7.UseVisualStyleBackColor = false;
            button7.Click += button7_prospectableGalsLeft_Click;
            // 
            // button20
            // 
            button20.BackColor = Color.DimGray;
            button20.FlatAppearance.BorderColor = SystemColors.ControlDarkDark;
            button20.FlatAppearance.CheckedBackColor = Color.White;
            button20.ForeColor = Color.White;
            button20.Location = new Point(513, 441);
            button20.Margin = new Padding(3, 2, 3, 2);
            button20.Name = "button20";
            button20.Size = new Size(175, 22);
            button20.TabIndex = 24;
            button20.Text = "Allow combat movement";
            button20.UseVisualStyleBackColor = false;
            button20.Click += button20_Click;
            // 
            // button8
            // 
            button8.BackColor = Color.DimGray;
            button8.FlatAppearance.BorderColor = SystemColors.ControlDarkDark;
            button8.FlatAppearance.CheckedBackColor = Color.White;
            button8.ForeColor = Color.White;
            button8.Location = new Point(710, 67);
            button8.Margin = new Padding(3, 2, 3, 2);
            button8.Name = "button8";
            button8.Size = new Size(82, 22);
            button8.TabIndex = 10;
            button8.Text = "Resume all";
            button8.UseVisualStyleBackColor = false;
            button8.Click += button8_Click;
            // 
            // button19
            // 
            button19.BackColor = Color.DimGray;
            button19.FlatAppearance.BorderColor = SystemColors.ControlDarkDark;
            button19.FlatAppearance.CheckedBackColor = Color.White;
            button19.ForeColor = Color.White;
            button19.Location = new Point(729, 200);
            button19.Margin = new Padding(3, 2, 3, 2);
            button19.Name = "button19";
            button19.Size = new Size(98, 22);
            button19.TabIndex = 23;
            button19.Text = "Open folder";
            button19.UseVisualStyleBackColor = false;
            button19.Click += button19_Click;
            // 
            // debugLabel
            // 
            debugLabel.AutoSize = true;
            debugLabel.Location = new Point(513, 306);
            debugLabel.Name = "debugLabel";
            debugLabel.Size = new Size(69, 15);
            debugLabel.TabIndex = 11;
            debugLabel.Text = "debug label";
            // 
            // button2
            // 
            button2.BackColor = Color.DimGray;
            button2.FlatAppearance.BorderColor = SystemColors.ControlDarkDark;
            button2.FlatAppearance.CheckedBackColor = Color.White;
            button2.ForeColor = Color.White;
            button2.Location = new Point(513, 173);
            button2.Margin = new Padding(3, 2, 3, 2);
            button2.Name = "button2";
            button2.Size = new Size(204, 22);
            button2.TabIndex = 22;
            button2.Text = "Load settings for all";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // button9
            // 
            button9.BackColor = Color.DimGray;
            button9.FlatAppearance.BorderColor = SystemColors.ControlDarkDark;
            button9.FlatAppearance.CheckedBackColor = Color.White;
            button9.ForeColor = Color.White;
            button9.Location = new Point(513, 95);
            button9.Margin = new Padding(3, 2, 3, 2);
            button9.Name = "button9";
            button9.Size = new Size(93, 22);
            button9.TabIndex = 12;
            button9.Text = "Stop all ships";
            button9.UseVisualStyleBackColor = false;
            button9.Click += button9_stopAllShips_Click;
            // 
            // button18
            // 
            button18.BackColor = Color.DimGray;
            button18.FlatAppearance.BorderColor = SystemColors.ControlDarkDark;
            button18.FlatAppearance.CheckedBackColor = Color.White;
            button18.ForeColor = Color.White;
            button18.Location = new Point(729, 173);
            button18.Margin = new Padding(3, 2, 3, 2);
            button18.Name = "button18";
            button18.Size = new Size(98, 22);
            button18.TabIndex = 21;
            button18.Text = "Close alts";
            button18.UseVisualStyleBackColor = false;
            button18.Click += button18_Click;
            // 
            // button10
            // 
            button10.BackColor = Color.DimGray;
            button10.FlatAppearance.BorderColor = SystemColors.ControlDarkDark;
            button10.FlatAppearance.CheckedBackColor = Color.White;
            button10.ForeColor = Color.White;
            button10.Location = new Point(513, 4);
            button10.Margin = new Padding(3, 2, 3, 2);
            button10.Name = "button10";
            button10.Size = new Size(342, 22);
            button10.TabIndex = 13;
            button10.Text = "Create bot instances for unlinked processes";
            button10.UseVisualStyleBackColor = false;
            button10.Click += button10_Click;
            // 
            // button17
            // 
            button17.BackColor = Color.DimGray;
            button17.FlatAppearance.BorderColor = SystemColors.ControlDarkDark;
            button17.FlatAppearance.CheckedBackColor = Color.White;
            button17.ForeColor = Color.White;
            button17.Location = new Point(760, 467);
            button17.Margin = new Padding(3, 2, 3, 2);
            button17.Name = "button17";
            button17.Size = new Size(94, 22);
            button17.TabIndex = 20;
            button17.Text = "Auto brake";
            button17.UseVisualStyleBackColor = false;
            button17.Click += button17_Click;
            // 
            // button12
            // 
            button12.BackColor = Color.DimGray;
            button12.FlatAppearance.BorderColor = SystemColors.ControlDarkDark;
            button12.FlatAppearance.CheckedBackColor = Color.White;
            button12.ForeColor = Color.White;
            button12.Location = new Point(710, 93);
            button12.Margin = new Padding(3, 2, 3, 2);
            button12.Name = "button12";
            button12.Size = new Size(93, 22);
            button12.TabIndex = 15;
            button12.Text = "Set AI for all";
            button12.UseVisualStyleBackColor = false;
            button12.Click += button12_Click;
            // 
            // button16
            // 
            button16.BackColor = Color.DimGray;
            button16.FlatAppearance.BorderColor = SystemColors.ControlDarkDark;
            button16.FlatAppearance.CheckedBackColor = Color.White;
            button16.ForeColor = Color.White;
            button16.Location = new Point(729, 147);
            button16.Margin = new Padding(3, 2, 3, 2);
            button16.Name = "button16";
            button16.Size = new Size(98, 22);
            button16.TabIndex = 19;
            button16.Text = "Open alts";
            button16.UseVisualStyleBackColor = false;
            button16.Click += button16_Click;
            // 
            // button13
            // 
            button13.BackColor = Color.DimGray;
            button13.FlatAppearance.BorderColor = SystemColors.ControlDarkDark;
            button13.FlatAppearance.CheckedBackColor = Color.White;
            button13.ForeColor = Color.White;
            button13.Location = new Point(513, 467);
            button13.Margin = new Padding(3, 2, 3, 2);
            button13.Name = "button13";
            button13.Size = new Size(108, 22);
            button13.TabIndex = 16;
            button13.Text = "Autopilot all to";
            button13.UseVisualStyleBackColor = false;
            button13.Click += button13_Click;
            // 
            // button15
            // 
            button15.BackColor = Color.DimGray;
            button15.FlatAppearance.BorderColor = SystemColors.ControlDarkDark;
            button15.FlatAppearance.CheckedBackColor = Color.White;
            button15.ForeColor = Color.White;
            button15.Location = new Point(693, 467);
            button15.Margin = new Padding(3, 2, 3, 2);
            button15.Name = "button15";
            button15.Size = new Size(62, 22);
            button15.TabIndex = 18;
            button15.Text = "Undock";
            button15.UseVisualStyleBackColor = false;
            button15.Click += button15_Click;
            // 
            // button14
            // 
            button14.BackColor = Color.DimGray;
            button14.FlatAppearance.BorderColor = SystemColors.ControlDarkDark;
            button14.FlatAppearance.CheckedBackColor = Color.White;
            button14.ForeColor = Color.White;
            button14.Location = new Point(626, 467);
            button14.Margin = new Padding(3, 2, 3, 2);
            button14.Name = "button14";
            button14.Size = new Size(62, 22);
            button14.TabIndex = 17;
            button14.Text = "Dock";
            button14.UseVisualStyleBackColor = false;
            button14.Click += button14_Click;
            // 
            // btnOpenCommands
            // 
            btnOpenCommands.BackColor = Color.DimGray;
            btnOpenCommands.ForeColor = Color.DarkBlue;
            btnOpenCommands.Location = new Point(10, 520);
            btnOpenCommands.Name = "btnOpenCommands";
            btnOpenCommands.Size = new Size(150, 30);
            btnOpenCommands.TabIndex = 5;
            btnOpenCommands.Text = "Open Commands";
            btnOpenCommands.UseVisualStyleBackColor = true;
            btnOpenCommands.Click += btnOpenCommands_Click;
            // 
            // btnAllAiAssist
            // 
            btnAllAiAssist.BackColor = Color.DimGray;
            btnAllAiAssist.ForeColor = Color.DarkBlue;
            btnAllAiAssist.Location = new Point(955, 502);
            btnAllAiAssist.Name = "btnAllAiAssist";
            btnAllAiAssist.Size = new Size(133, 29);
            btnAllAiAssist.TabIndex = 6;
            btnAllAiAssist.Text = "ALL AI_ASSIST";
            btnAllAiAssist.UseVisualStyleBackColor = true;
            btnAllAiAssist.Click += btnAllAiAssist_Click;
            // 
            // btnSetCombatAiByRole
            // 
            btnSetCombatAiByRole.BackColor = Color.DimGray;
            btnSetCombatAiByRole.ForeColor = Color.DarkBlue;
            btnSetCombatAiByRole.Location = new Point(1094, 502);
            btnSetCombatAiByRole.Name = "btnSetCombatAiByRole";
            btnSetCombatAiByRole.Size = new Size(133, 29);
            btnSetCombatAiByRole.TabIndex = 7;
            btnSetCombatAiByRole.Text = "Set Combat AI by Role";
            btnSetCombatAiByRole.UseVisualStyleBackColor = true;
            btnSetCombatAiByRole.Click += btnSetCombatAiByRole_Click;
            // 
            // BotWindow
            // 
            AutoScaleMode = AutoScaleMode.None;
            AutoScroll = true;
            AutoSize = true;
            AutoSizeMode = AutoSizeMode.GrowAndShrink;
            BackColor = SystemColors.InactiveCaptionText;
            ClientSize = new Size(1292, 661);
            Controls.Add(label1);
            Controls.Add(consoleText);
            Controls.Add(panel1);
            Controls.Add(btnOpenCommands);
            Controls.Add(btnSetCombatAiByRole);
            Controls.Add(btnAllAiAssist);
            ForeColor = Color.Aqua;
            Margin = new Padding(3, 2, 3, 2);
            MaximumSize = new Size(87501, 75009);
            Name = "BotWindow";
            Text = "SS bot";
            FormClosing += BotWindow_FormClosing;
            Load += Form1_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        public RichTextBox consoleText;
        private Label label1;
        public Panel botStatusPanel;
        private Label label2;
        private Panel panel1;
        private Button button1;
        private Button button2;
        private Button button3;
        private Button button4;
        private Button button5;
        private Button button6;
        private Button button7;
        private Button button8;
        public Label debugLabel;
        private Button button9;
        private Button button10;
        private Button button11;
        private Button button12;
        private Button button13;
        private Button button14;
        private Button button15;
        private Button button16;
        private Button button17;
        private Button button18;
        private Button button19;
        private Button button20;
        private Button button21;
        private Button button22;
        private Button button23;
        private Button button24;
        private Button button25;
        private ComboBox renderModeComboBox;
        public Label label3;
        private Button button26;
        private Button button27;
    }
}