using Timer = System.Windows.Forms.Timer;

namespace ssbot_6_cs {
    public partial class BotWindow: Form {
        public static BotWindow? instance { get; private set; }
        public static bool exiting { get; private set; }
        private List<Label> statusLabels = new();

        private List<uint> processList = new();
        public BotWindow() {
            instance = this;
            InitializeComponent();

            Timer tmr = new Timer();
            tmr.Interval = 50;   // milliseconds
            tmr.Tick += Tick;  // set handler
            tmr.Start();

            Name = "BotWindow";

            consoleText.ScrollBars = RichTextBoxScrollBars.Vertical;
            consoleText.WordWrap = true;
            consoleText.VisibleChanged += (sender, e) => {
                if(consoleText.Visible) {
                    consoleText.SelectionStart = consoleText.TextLength;
                    consoleText.ScrollToCaret();
                }
            };

            Program.LoadData();

            Application.ApplicationExit += Application_ApplicationExit;
        }

        private void Application_ApplicationExit(object? sender, EventArgs e) {
            foreach(var bot in Program.bots) {
                bot.SaveData(bot.playerEntity.name);
                bot.running = false;
            }

            Program.SaveData();
        }

        private void Tick(object? sender, EventArgs e) {
            Program.GetProcessList("Star Sonata.exe", ref processList);
            // Iterate through the list and see if any of the processes don't belong to any bot
            lock(Program.bots) {
                foreach(var process in processList) {
                    if(!Program.bots.Any(bot => bot.processID == process)) {
                        var newBot = new BotInstance();
                        newBot.CreateBot();
                        Program.bots.Add(newBot);
                        newBot.Attach(process);
                    }
                }
            }

            GalaxyClaim.UpdateClaims();
        }

        private void Form1_Load(object sender, EventArgs e) {

        }

        private object lockObj = new();
        internal Label AddStatusLabel(BotInstance forBot) {
            lock(lockObj) {
                var pos = botStatusPanel.Location;
                var newLabel = new Label();
                newLabel.Text = "New bot label";
                newLabel.Location = new Point(0, 10 + statusLabels.Count * 20);
                newLabel.Width = botStatusPanel.Width;
                statusLabels.Add(newLabel);
                botStatusPanel.Controls.Add(newLabel);
                var color = new Color();
                newLabel.BackColor = (statusLabels.Count() % 2 == 0) ? Color.FromArgb(50, 50, 50) : Color.FromArgb(35, 35, 35);
                newLabel.ForeColor = Color.LightGreen;
                var unpauseColor = Color.LightGreen;

                ContextMenuStrip contextMenu = new ContextMenuStrip();
                contextMenu.Items.Add("Pause/Unpause").Click += (sender, args) => {
                    if(forBot.paused) forBot.Unpause(unpauseColor);
                    else forBot.Pause();
                };
                contextMenu.Items.Add("Pause all but this").Click += (sender, args) => {
                    lock(Program.bots) {
                        foreach(var bot in Program.bots) {
                            if(bot != forBot) bot.Pause();
                            else bot.Unpause(unpauseColor);
                        }
                    }
                };
                contextMenu.Items.Add("Inventory dump").Click += (sender, args) => {
                    forBot.DumpInventory();
                };
                contextMenu.Items.Add("Entity dump").Click += (sender, args) => {
                    forBot.DumpEntities();
                };
                contextMenu.Items.Add("Cancel target").Click += (sender, args) => {
                    forBot.ai?.CancelCurrentTarget();
                };
                contextMenu.Items.Add("Go dump loots to base").Click += (sender, args) => {
                    forBot.dumpLoots = true;
                };

                contextMenu.ForeColor = Color.Lime;
                contextMenu.BackColor = Color.DarkGray;

                // Attach the context menu to the label
                newLabel.ContextMenuStrip = contextMenu;

                newLabel.MouseDown += (sender, args) => {
                    if(args.Button == MouseButtons.Right) {
                        contextMenu.Show(label1, args.Location);
                    }
                };

                return newLabel;
            }
        }

        private void button_test_Click(object sender, EventArgs e) {
            lock(Program.bots) {
                //foreach(var bot in Program.bots) {
                //    bot.SetAI<AI_Explore>();
                //}

                //foreach(var bot in Program.bots) {
                //    bot.SetAI<AI_Prospector>();
                //}

                var ai = Program.bots[0].SetAI<AI_DG>();
                ai.dgClearMode = AI_DG.DgClearMode.Fast;
                Program.bots[0].SetCombatAI<CombatAI_FC>();

                //var ai = Program.bots[0].SetAI<AI_Prospector>();

                //Program.bots[0].SetAI<AI_Test>();

                //lock(Program.bots[0].entityList.entityListLock) {
                //    foreach(var item in Program.bots[0].entityList.wormholes) {
                //        Program.Log(item.name + " - " + item.IsGateLocked);
                //    }
                //}
                // Program.bots[0].gameChat.ReReadForDebug();
                //Program.bots[0].inventory.Update();
                //var targetEntity = Program.bots[0].entityList.GetEntityByID(Program.bots[0].GetSelectedTargetID());

                //lock(Program.bots[0].entityList.entityListLock) {
                //    var botForward = Program.bots[0].playerEntity.Forward();
                //    var directionToTarget = (Program.bots[0].playerEntity.position - targetEntity.position).normalized;
                //    var dot = Vector2.Dot(botForward, directionToTarget);

                //    Program.Log(dot.ToString("F4"));
                //}
            }
        }

        private void BotWindow_FormClosing(object sender, FormClosingEventArgs e) {
            exiting = true;
            Program.SaveData();
            lock(Program.bots) {
                foreach(var item in Program.bots) {
                    item.SaveData(item.playerEntity.name);
                    item.running = false;
                }
            }
            Thread.Sleep(100);
        }

        private void button_pauseAll_Click(object sender, EventArgs e) {
            Button targetButton = (Button)sender;

            Program.allBotsPaused = !Program.allBotsPaused;

            if(Program.allBotsPaused) {
                targetButton.Text = "Unpause bots";
                targetButton.BackColor = Color.Green;
            } else {
                targetButton.Text = "Pause all bots";
                targetButton.BackColor = Color.DarkGray;
            }
        }

        private void button4_clearConsole_Click(object sender, EventArgs e) {
            consoleText.Clear();
        }

        private void button5_unexploredGalaxiesLeft_Click(object sender, EventArgs e) {
            int remaining = UniverseMap.GetViableUnexploredGalaxies(null, new()).Count;

            int w4gals = 0;
            lock(UniverseMap.mtx) {
                foreach(var gal in UniverseMap.galaxies) {
                    if(UniverseMap.IsWarp4(gal.name)) {
                        w4gals++;
                    }
                }
            }

            MessageBox.Show($"There are {remaining} unexplored galaxies left, out of which {w4gals} are juxtas.", "Unexplored galaxies", MessageBoxButtons.OK);
        }

        private void button6_resetProspectingCooldowns_Click(object sender, EventArgs e) {
            lock(UniverseMap.mtx) {
                foreach(var gal in UniverseMap.galaxies) {
                    gal.prospectingCooldown = 0;
                }
                UniverseMap.Save();
            }
        }

        private void button7_prospectableGalsLeft_Click(object sender, EventArgs e) {
            try {
                var remaining = UniverseMap.GetViableProspectableGalaxies(null, new()).Count;
                var totalAcceptable = 0;
                long longestCooldown = 0;
                lock(UniverseMap.mtx) {
                    foreach(var gal in UniverseMap.galaxies) {
                        if(UniverseMap.IsViableForProspecting(gal, null, new(), true)) {
                            totalAcceptable++;
                        }
                        if(gal.prospectingCooldown > longestCooldown) {
                            longestCooldown = gal.prospectingCooldown;
                        }
                    }
                }

                // Get the date at which the cooldown ends
                var cooldownEnd = DateTime.Now.AddSeconds((Program.time - longestCooldown) / 1000);
                var cooldownEndStr = cooldownEnd.ToString("yyyy-MM-dd HH:mm:ss");
                var cooldownStr = "Longest cooldown ends at " + cooldownEndStr;
                if(Program.time < longestCooldown) {
                    cooldownStr += " (" + (cooldownEnd - DateTime.Now).ToString(@"hh\:mm\:ss") + " left)";
                } else {
                    cooldownStr += "(it already ended)";
                }

                // Get prospecting speed
                long oldestProspect = 0;
                AI_Prospector.UpdateProspectTimestamps();
                lock(AI_Prospector.ProspectTimestamps) {
                    foreach(var item in AI_Prospector.ProspectTimestamps) {
                        if(item > oldestProspect) {
                            oldestProspect = item;
                        }
                    }
                }
                var perHour = (double)AI_Prospector.ProspectTimestamps.Count / (Program.time - oldestProspect) * 3600000;
                var estimatedCompletion = DateTime.Now.AddSeconds((long)(remaining / perHour * 3600));
                var estimatedCompletionTimeRemaining = estimatedCompletion - DateTime.Now;

                // Convert estimated completion to string date
                var estimatedCompletionStr = estimatedCompletion.ToString("yyyy-MM-dd HH:mm:ss");
                var estimatedCompletionTimeRemainingStr = estimatedCompletionTimeRemaining.ToString(@"hh\:mm\:ss");

                MessageBox.Show($"There are {remaining} / {totalAcceptable} prospectable galaxies left. {cooldownStr}. \r\n" +
                    $"Doing {perHour:F1}/h, estimated completion at {estimatedCompletionStr} (in {estimatedCompletionTimeRemainingStr})", "Prospectable galaxies", MessageBoxButtons.OK);
            } catch(System.Exception exc) {
                Program.LogError(exc.Message);
            }
        }
    }

    public static class ThreadHelperClass {
        private static object loggingLock = new();
        delegate void SetTextCallback(Form f, Control ctrl, string text);
        public static void SetText(Form form, Control ctrl, string text) {
            if(BotWindow.exiting) return;
            if(ctrl.InvokeRequired) {
                try {
                    SetTextCallback d = new SetTextCallback(SetText);
                    form.Invoke(d, new object[] { form, ctrl, text });
                } catch(Exception e) { }
            } else {
                ctrl.Text = text;
            }
        }
        delegate void AppendTextCallback(Form f, RichTextBox ctrl, string text);
        public static void AppendText(Form form, RichTextBox ctrl, string text) {
            if(BotWindow.exiting) return;
            if(ctrl.InvokeRequired) {
                AppendTextCallback d = new AppendTextCallback(AppendText);
                form.Invoke(d, new object[] { form, ctrl, text });
            } else {
                lock(loggingLock) {
                    ctrl.AppendText(text);
                }
            }
        }
        delegate void AppendTextCallback2(Form f, RichTextBox ctrl, string text, Color c);
        public static void AppendText(Form form, RichTextBox ctrl, string text, Color c) {
            if(BotWindow.exiting) return;
            if(ctrl.InvokeRequired) {
                AppendTextCallback2 d = new AppendTextCallback2(AppendText);
                form.Invoke(d, new object[] { form, ctrl, text, c });
            } else {
                lock(loggingLock) {
                    ctrl.SelectionStart = ctrl.TextLength;
                    ctrl.SelectionLength = 0;

                    ctrl.SelectionColor = c;
                    ctrl.AppendText(text);
                    ctrl.SelectionColor = ctrl.ForeColor;
                }
            }
        }
        delegate void ScrollToCaretCallback(Form f, RichTextBox ctrl);
        public static void ScrollToCaret(Form form, RichTextBox ctrl) {
            if(BotWindow.exiting) return;
            if(ctrl.InvokeRequired) {
                ScrollToCaretCallback d = new ScrollToCaretCallback(ScrollToCaret);
                form.Invoke(d, new object[] { form, ctrl });
            } else {
                lock(loggingLock) {
                    ctrl.ScrollToCaret();
                }
            }
        }
        delegate void ForceColorCallback(Form f, Control ctrl, Color c);
        public static void ForceColor(Form form, Control ctrl, Color c) {
            if(BotWindow.exiting) return;
            if(ctrl.InvokeRequired) {
                ForceColorCallback d = new ForceColorCallback(ForceColor);
                form.Invoke(d, new object[] { form, ctrl, c });
            } else {
                lock(loggingLock) {
                    ctrl.ForeColor = c;
                }
            }
        }
    }
}