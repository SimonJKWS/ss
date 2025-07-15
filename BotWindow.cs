using System.Diagnostics;
using System.Numerics;
using static ssbot_6_cs.AI_Assist;
using Timer = System.Windows.Forms.Timer;
using BlueprintApp;

namespace ssbot_6_cs
{
    public partial class BotWindow : Form
    {
        private Dictionary<string, Label> botTargetLabels = new Dictionary<string, Label>();
        public static BotWindow? instance { get; private set; }
        public static bool exiting { get; private set; }
        private List<Label> statusLabels = new();
        private AddBotInstance? addBotInstance;
        private SetAiForm? setAiForm;
        private SingleDropdownForm? setCombatAiForm;
        private CancellationTokenSource cts;
        private Label allHereLabel;




        private List<uint> processList = new();
        public BotWindow()
        {
            instance = this;
            InitializeComponent();
            BlueprintRequirementHelper.LoadAllItemsFile(Path.Combine(Application.StartupPath, "AllItems.txt"));

            Timer tmr = new Timer();
            tmr.Interval = 50;   // milliseconds
            tmr.Tick += Tick;  // set handler
            tmr.Tick += TickHere;
            tmr.Start();

            Name = "BotWindow";

            consoleText.ScrollBars = RichTextBoxScrollBars.Vertical;
            consoleText.WordWrap = true;
            consoleText.VisibleChanged += (sender, e) =>
            {
                if (consoleText.Visible)
                {
                    consoleText.SelectionStart = consoleText.TextLength;
                    consoleText.ScrollToCaret();
                }
            };

            debugLabel.Text = "";
            Program.LoadData();


            var enumNames = Enum.GetNames(typeof(Program.ClientRenderMode));
            renderModeComboBox.Items.Clear();
            renderModeComboBox.Items.AddRange(enumNames);
            renderModeComboBox.SelectedValueChanged += (sender, e) =>
            {
                Program.clientRenderMode = (Program.ClientRenderMode)Enum.Parse(typeof(Program.ClientRenderMode), renderModeComboBox.SelectedItem.ToString());
            };
            renderModeComboBox.SelectedIndex = 0;

            // ALL HERE LABEL
            // 1) Create & configure the “all here” label
            allHereLabel = new Label();
            allHereLabel.AutoSize = true;
            allHereLabel.Font = new Font(priorityTargetLabel.Font.FontFamily, priorityTargetLabel.Font.Size, FontStyle.Bold);
            // position it just to the right of priorityTargetLabel
            allHereLabel.Location = new Point(
                priorityTargetLabel.Location.X + priorityTargetLabel.Width + 10,
                priorityTargetLabel.Location.Y
            );
            Controls.Add(allHereLabel);

            Application.ApplicationExit += Application_ApplicationExit;
        }

        private bool isDarkTheme = true;


        private enum Theme
        {
            Light,
            Dark
        }

        private void TickHere(object? sender, EventArgs e)
        {
            UpdateAllHereLabel();
        }

        private void UpdateAllHereLabel()
        {
            // find all bots currently running AI_Assist
            var assistBots = Program.bots
        .Where(bot => bot.ai is AI_Assist && bot.playerEntity.name != "Torment")
        .ToList();


            if (assistBots.Count == 0)
            {
                allHereLabel.Visible = false;
                return;
            }

            // gather their location names (null‐safe)
            var distinctLocations = assistBots
                .Select(bot => bot.currentLocation?.name)
                .Where(name => !string.IsNullOrEmpty(name))
                .Distinct()
                .ToList();

            // if they’re all in exactly one location, everyone’s “here”
            bool allHere = distinctLocations.Count == 1;

            allHereLabel.Text = allHere ? "ALL HERE" : "NOT ALL HERE";
            allHereLabel.ForeColor = allHere ? Color.LightGreen : Color.Red;
            allHereLabel.Visible = true;
        }


        private void ThemeSwitchButton_Click(object sender, EventArgs e)
        {
            if (isDarkTheme)
            {

                ApplyTheme(this, Theme.Light);
                isDarkTheme = false;
                ThemeSwitchButton.Text = "Switch to Dark Theme";
            }
            else
            {

                ApplyTheme(this, Theme.Dark);
                isDarkTheme = true;
                ThemeSwitchButton.Text = "Switch to Light Theme";
            }
        }


        private void ApplyTheme(Control control, Theme theme)
        {
            Color backColor;
            Color foreColor;

            if (theme == Theme.Light)
            {
                backColor = Color.White;
                foreColor = Color.Black;
            }
            else
            {
                backColor = Color.FromArgb(45, 45, 48);
                foreColor = Color.White;
            }


            control.BackColor = backColor;
            control.ForeColor = foreColor;


            foreach (Control child in control.Controls)
            {
                ApplyTheme(child, theme);
            }
        }

        private void RemoveAllBotInstancesButton_Click(object sender, EventArgs e)
        {
            lock (Program.bots) lock (statusLabels)
                {
                    foreach (var bot in Program.bots)
                    {
                        bot.running = false;
                        bot.statusLabel?.Dispose(); // Dispose of the status labels associated with each bot instance
                    }
                    Program.bots.Clear();
                    statusLabels.Clear();
                    botStatusPanel.Controls.Clear(); // Clear the bot status panel UI
                }
            Program.Log("Removed all bot instances");
        }


        private void Application_ApplicationExit(object? sender, EventArgs e)
        {
            foreach (var bot in Program.bots)
            {
                bot.SaveData(bot.playerEntity.name);
                bot.running = false;
            }

            Program.SaveData();
        }

        private long textClearCd = 0;
        private void Tick(object? sender, EventArgs e)
        {
            GalaxyClaim.UpdateClaims();

            if (Program.time > textClearCd)
            {
                textClearCd = Program.time + 10000;
                if (consoleText.TextLength > 100000)
                {
                    consoleText.ResetText();
                }
            }

            lock (ThreadHelperClass.queue)
            {
                if (ThreadHelperClass.queue.Count > 0)
                {
                    var asdf = ThreadHelperClass.queue.Dequeue();
                    if (asdf != null)
                    {
                        ThreadHelperClass.SetTextInternal(asdf.form, asdf.control, asdf.text);
                    }
                }
            }

            //string allClaims = "";
            //foreach(var item in GalaxyClaim.dungeons) {
            //    allClaims += item.galaxy.name + " " + item.autoExpireAt + "\n";
            //}
            //debugLabel.Text = allClaims;

            //string botStatus = "";
            //foreach(var bot in Program.bots) {
            //    botStatus += $"{bot.thread.Name} - {bot.thread.ThreadState}, {bot.thread.IsAlive}, {bot.hasExited}\n";
            //}
            //debugLabel.Text = botStatus;
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private object lockObj = new();
        internal Label AddStatusLabel(BotInstance forBot)
        {
            lock (lockObj)
            {
                var pos = botStatusPanel.Location;
                var newLabel = new Label();
                newLabel.Text = "New bot label";
                newLabel.Location = new Point(0, 5 + statusLabels.Count * 25);
                newLabel.Width = botStatusPanel.Width;
                SetLabelBackColor(newLabel);
                lock (statusLabels) statusLabels.Add(newLabel);
                botStatusPanel.Controls.Add(newLabel);
                var color = new Color();
                newLabel.ForeColor = Color.LightGreen;
                var unpauseColor = Color.LightGreen;

                ContextMenuStrip contextMenu = new ContextMenuStrip();
                contextMenu.Items.Add("Remove bot instance").Click += (sender, args) =>
                {
                    lock (Program.bots) lock (statusLabels)
                        {
                            forBot.running = false;
                            statusLabels.Remove(newLabel);
                            newLabel.Parent.Controls.Remove(newLabel);
                            newLabel.Dispose();
                            Program.bots.Remove(forBot);
                        }
                    Program.Log("Removed bot instance " + forBot.name);
                    // Reposition all labels
                    lock (statusLabels)
                    {
                        for (int i = 0; i < statusLabels.Count; i++)
                        {
                            statusLabels[i].Location = new Point(0, 5 + i * 25);
                            SetLabelBackColor(statusLabels[i]);
                        }
                    }
                };
                contextMenu.Items.Add("Set AI").Click += (sender, args) =>
                {
                    if (setAiForm == null || setAiForm.IsDisposed)
                    {
                        setAiForm = new SetAiForm();
                        setAiForm.SetBot(forBot);
                        setAiForm.Show();
                    }
                    else
                    {
                        setAiForm.Focus();
                        setAiForm.SetBot(forBot);
                        setAiForm.Show();
                    }
                };
                contextMenu.Items.Add("Set combat AI").Click += (sender, args) =>
                {
                    if (setCombatAiForm == null || setCombatAiForm.IsDisposed)
                    {
                        setCombatAiForm = new SingleDropdownForm();
                        setCombatAiForm.SetMode(forBot, SingleDropdownForm.Mode.SetCombatAi);
                        setCombatAiForm.Show();
                    }
                    else
                    {
                        setCombatAiForm.Focus();
                        setCombatAiForm.SetMode(forBot, SingleDropdownForm.Mode.SetCombatAi);
                        setCombatAiForm.Show();
                    }
                };
                contextMenu.Items.Add("Set squad role").Click += (sender, args) =>
                {
                    if (setCombatAiForm == null || setCombatAiForm.IsDisposed)
                    {
                        setCombatAiForm = new SingleDropdownForm();
                        setCombatAiForm.SetMode(forBot, SingleDropdownForm.Mode.SetAssistRole);
                        setCombatAiForm.Show();
                    }
                    else
                    {
                        setCombatAiForm.Focus();
                        setCombatAiForm.SetMode(forBot, SingleDropdownForm.Mode.SetAssistRole);
                        setCombatAiForm.Show();
                    }
                };
                contextMenu.Items.Add("Unset AI").Click += (sender, args) =>
                {
                    forBot.UnsetAI();
                };
                contextMenu.Items.Add("Unset combat AI").Click += (sender, args) =>
                {
                    forBot.UnsetCombatAI();
                };
                contextMenu.Items.Add("Pause/Unpause").Click += (sender, args) =>
                {
                    if (forBot.paused) forBot.Unpause(unpauseColor);
                    else forBot.Pause();
                };
                contextMenu.Items.Add("Pause all but this").Click += (sender, args) =>
                {
                    lock (Program.bots)
                    {
                        foreach (var bot in Program.bots)
                        {
                            if (bot != forBot) bot.Pause();
                            else bot.Unpause(unpauseColor);
                        }
                    }
                };
                contextMenu.Items.Add("Repair").Click += (sender, args) =>
                {
                    forBot.needRepair = true;
                };
                contextMenu.Items.Add("===").Click += (sender, args) =>
                {
                };
                contextMenu.Items.Add("Inventory dump").Click += (sender, args) =>
                {
                    forBot.DumpInventory();
                };
                contextMenu.Items.Add("Reset Weapon Data").Click += (sender, args) =>
                {
                    forBot.ResetAndUpdateWeaponData();
                    Program.Log($"Reset and updating weapon data for bot '{forBot.name}'");
                };
                contextMenu.Items.Add("Show Weapon Data").Click += (sender, args) =>
                {
                    forBot.LogCurrentWeaponData();
                    Program.Log($"Displayed current weapon data for bot '{forBot.name}'");
                };
                contextMenu.Items.Add("Entity dump").Click += (sender, args) =>
                {
                    forBot.DumpEntities();
                };
                contextMenu.Items.Add("Cancel target").Click += (sender, args) =>
                {
                    forBot.ai?.CancelCurrentTarget();
                };
                contextMenu.Items.Add("Toggle boss running").Click += (sender, args) =>
                {
                    if (forBot.autoRunBosses)
                    {
                        forBot.autoRunBosses = false;
                        forBot.Log("Disabled boss running");
                    }
                    else
                    {
                        forBot.autoRunBosses = true;
                        forBot.Log("Enabled boss running");
                    }
                };
                contextMenu.Items.Add("Go dump loots to base").Click += (sender, args) =>
                {
                    forBot.dumpLoots = true;
                };
                contextMenu.Items.Add("Inspect GUI Element").Click += (sender, args) =>
                {
                    string elementName = Prompt.ShowDialog("Enter GUI element name to inspect:", "GUI Inspector");

                    if (!string.IsNullOrWhiteSpace(elementName))
                    {
                        GUIInspector.Inspect(elementName, forBot.memory);
                        MessageBox.Show($"Inspect log for '{elementName}' written to console output.", "Done");
                    }
                    else
                    {
                        MessageBox.Show("No element name entered.", "Cancelled");
                    }
                };
                contextMenu.Items.Add("Go dump loots to base and pause").Click += (sender, args) =>
                {
                    forBot.dumpLoots = true;
                    forBot.pauseAfterDumpingLoots = true;
                };
                contextMenu.Items.Add("Grab base sale data").Click += (sender, args) =>
                {
                    lock (Utils.itemPriceData) Utils.itemPriceData.Clear();
                    var tradeTable = SSGuiElement.FindByName(forBot.memory, "tradeTableTradeItems", 5, true);
                    //var address = forBot.memory.Read<int>(forBot.memory.tradeTableTradeItems);
                    var address = tradeTable.address;
                    var start = forBot.memory.Read<int>(address + 0x894);
                    var list = forBot.memory.ReadList(start);

                    string str = "";
                    string str2 = "";
                    string str3 = "";
                    lock (Utils.itemPriceData)
                    {
                        foreach (var item in list)
                        {
                            try
                            {
                                string owned = forBot.memory.ReadWString(item + 0x0);
                                string name = forBot.memory.ReadWString(item + 0x80);
                                string tech = forBot.memory.ReadWString(item + 0x90);
                                string size = forBot.memory.ReadWString(item + 0x100);
                                string buy = forBot.memory.ReadWString(item + 0x140);
                                string sell = forBot.memory.ReadWString(item + 0x180);
                                // Trim whitespaces from all strings
                                owned = owned.Trim();
                                name = name.Trim();
                                tech = tech.Trim();
                                size = size.Trim();
                                buy = buy.Trim();
                                sell = sell.Trim();
                                str += $"owned[{owned}] name[{name}] tech[{tech}] size[{size}] buy[{buy}] sell[{sell}]\r\n";
                                if (buy == "" || sell == "") continue;
                                var buyParsed = buy.Replace(",", "");
                                var sellParsed = sell.Replace(",", "");
                                long lbuy = buy != "-" ? long.Parse(buyParsed) : 0;
                                long lsell = sell != "-" ? long.Parse(sellParsed) : 0;
                                if (lbuy == 0 || lsell == 0)
                                {
                                    str3 += "Skipped " + name + " due to 0 buy or sell\r\n";
                                    continue;
                                }
                                if (name == "Rations" || name == "Space Oats") continue;
                                str2 += Utils.GenerateTradeImport(lbuy - 1, 1, 2147483646, 0, 9999999, name) + "\r\n";
                                Utils.itemPriceData.Add(name, lbuy);
                            }
                            catch (System.Exception e)
                            {
                                Program.LogException(e);
                            }
                        }
                    }
                    File.WriteAllText("extracted_tradeImport.txt", str2);
                    File.WriteAllText("extracted_failedorskipped.txt", str3);
                    // 
                    Utils.SaveItemPriceData();
                };
                contextMenu.Items.Add("Map GUI").Click += (sender, args) =>
                {
                    var start = forBot.memory.Read<int>(forBot.memory.guiStart.finalAddress);
                    SSGuiElement a = new();
                    a.Read(forBot.memory, start);
                    string dumpStr = "";
                    a.MapBelow(forBot.memory, 4, "0x38, 0x20", ref dumpStr);

                    dumpStr += "===== GUI2\r\n";

                    start = forBot.memory.Read<int>(forBot.memory.gui2Start.finalAddress);
                    SSGuiElement b = new();
                    b.Read(forBot.memory, start);
                    b.MapBelow(forBot.memory, 4, "0x40, 0x8", ref dumpStr);

                    nint addr = (nint)forBot.memory.Read<uint>(forBot.memory.characterSelectionWindow);
                    SSGuiElement c = new();
                    c.Read(forBot.memory, addr);
                    c.MapBelow(forBot.memory, 3, "?", ref dumpStr);

                    File.WriteAllText("dump.txt", dumpStr);
                };
                contextMenu.Items.Add("Dump GUI2(0x40, 0x8 as MemoryAddresses").Click += (sender, args) =>
                {
                    try
                    {

                        //BotDebugTools.DumpGuiTreeAsMemoryAddresses2(forBot, "gui2Start");
                        forBot.Log("GUI pointers dumped in C# format to: VerifiedGuiPointers_gui2Start.cs");
                    }
                    catch (Exception ex)
                    {
                        forBot.LogError("GUI dump failed: " + ex.Message);
                    }
                };
                contextMenu.Items.Add("Get trade items list").Click += (sender, args) =>
                {
                    var address = forBot.memory.Read<int>(forBot.memory.tradeTableTradeItems);
                    var start = forBot.memory.Read<int>(address + 0x894);
                    var list = forBot.memory.ReadList(start);

                    string str = "";
                    lock (Utils.itemPriceData)
                    {
                        foreach (var item in list)
                        {
                            try
                            {
                                string name = forBot.memory.ReadWString(item + 0x80);
                                name = name.Trim();
                                if (name == "Rations" || name == "Space Oats") continue;
                                str += $"{name}\r\n";
                            }
                            catch (System.Exception e)
                            {
                                Program.LogException(e);
                            }
                        }
                    }
                    File.WriteAllText("extracted_allTradeItems.txt", str);
                };
                contextMenu.Items.Add("Get trade items list FULL").Click += (sender, args) =>
                {
                    var address = forBot.memory.Read<int>(forBot.memory.tradeTableTradeItems);
                    var start = forBot.memory.Read<int>(address + 0x894);
                    var list = forBot.memory.ReadList(start);

                    string str = "";
                    lock (Utils.itemPriceData)
                    {
                        foreach (var item in list)
                        {
                            try
                            {
                                string name = forBot.memory.ReadWString(item + 0x80);
                                string Buy = forBot.memory.ReadWString(item + 0x140);
                                name = name.Trim();
                                if (name == "Rations" || name == "Space Oats") continue;
                                str += $"{name}  {Buy}\r\n";
                            }
                            catch (System.Exception e)
                            {
                                Program.LogException(e);
                            }
                        }
                    }
                    File.WriteAllText("extracted_allTradeItems.txt", str);
                };
                contextMenu.Items.Add("Get station items list").Click += (sender, args) =>
                {
                    BotInstance.SuspendThread(forBot.hProcess);
                    try
                    {
                        var start = forBot.memory.Read<int>(forBot.memory.guiStart.finalAddress);
                        SSGuiElement b = new();
                        b.Read(forBot.memory, start);
                        var e = SSGuiElement.FindByName(forBot.memory, "itemsTableBaseItems", 4);


                        nint listAddress = forBot.memory.Read<int>(e.address + 0x894);
                        var list = forBot.memory.ReadList(listAddress);
                        var baseItems = new List<string>();
                        string dumpStr = "";
                        foreach (var item in list)
                        {
                            var name = forBot.memory.ReadWString(item + 0xC0);
                            name = name.Trim('*');
                            baseItems.Add(name);
                            dumpStr += name + "\r\n";
                        }
                        File.WriteAllText("extracted_stationItemsList.txt", dumpStr);

                        var lines = File.ReadAllLines("extracted_allTradeItems.txt");

                        // Get strings that are in baseItems but are not in tradeItems
                        var missingItems = baseItems.Except(lines).ToList();
                        string missingStr = "";
                        foreach (var item in missingItems)
                        {
                            missingStr += item + "\r\n";
                        }
                        File.WriteAllText("extracted_itemsNotInTradeBay.txt", missingStr);
                    }
                    finally
                    {
                        BotInstance.ResumeThread(forBot.hProcess);
                    }
                };

                contextMenu.ForeColor = Color.Lime;
                contextMenu.BackColor = Color.FromArgb(20, 20, 20);

                // Attach the context menu to the label
                newLabel.ContextMenuStrip = contextMenu;

                newLabel.MouseDown += (sender, args) =>
                {
                    if (args.Button == MouseButtons.Right)
                    {
                        contextMenu.Show(ConsoleLabel, args.Location);
                    }
                };

                return newLabel;
            }
        }
        private void SetLabelBackColor(Label label)
        {
            int index = statusLabels.IndexOf(label);
            if (index == -1) label.BackColor = (statusLabels.Count() % 2 == 0) ? Color.FromArgb(50, 50, 50) : Color.FromArgb(35, 35, 35);
            else
            {
                label.BackColor = (index % 2 == 0) ? Color.FromArgb(50, 50, 50) : Color.FromArgb(35, 35, 35);
            }
        }

        private async void button_test_Click(object sender, EventArgs e)
        {
            // Create a new CancellationTokenSource.
            CancellationTokenSource cts = new CancellationTokenSource();

            try
            {
                ShipPlanner shipPlanner = new ShipPlanner();
                shipPlanner.maxShipTech = 23;
                shipPlanner.minShipTech = 22;
                shipPlanner.scoreValue_dps = 0.5f;
                shipPlanner.scoreValue_sustainableDps = 1.25f;
                shipPlanner.minWeaponSustainability = 30;

                // Create an input weapon using the first weapon from the database.
                shipPlanner.inputWeapons = new List<ItemDatabase.Weapon>
        {
            new ItemDatabase.Weapon(ItemDatabase.weapons[0])
        };

                shipPlanner.UpdateViableItems();
                long possibleBuilds = shipPlanner.GetPossibleCombinations();
                Program.Log("Builds to iterate: " + possibleBuilds);
                if (possibleBuilds == 0)
                {
                    Program.LogError("No possible builds, aborting");
                    return;
                }

                // Create a progress indicator that logs progress.
                var progressIndicator = new Progress<ShipPlanner.GAProgressInfo>(info =>
                {
                    // For example, if generations are set to 1000:
                    Program.Log($"Progress reported: {info.CurrentGeneration}/{info.TotalGenerations} " +
                                $"({(info.CurrentGeneration / (float)info.TotalGenerations) * 100:F1}%), " +
                                $"Last improvement: {info.IterationsSinceLastImprovement} iterations, " +
                                $"{info.SecondsSinceLastImprovement:F1} sec ago, " +
                                $"Improvements in window: {info.ImprovementsInWindow}");
                });

                // Call the genetic build generation method with the updated progress indicator.
                var task = shipPlanner.GetBestBuildsGenetic(shipPlanner, 5, progressIndicator);

                while (!task.IsCompleted)
                {
                    await Task.Delay(1000, cts.Token);
                    Program.Log($"Calculating... {shipPlanner.GetProgressString()}");
                }

                if (task.IsFaulted)
                {
                    var ex = task.Exception.InnerException;
                    Program.LogError("Task faulted: " + ex.Message);
                    System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(ex).Throw();
                    return;
                }

                var bestBuilds = await task;
                Program.Log($"Finished, {bestBuilds.Count} builds saved to files");
                for (int i = 0; i < bestBuilds.Count; i++)
                {
                    bestBuilds[i].SaveToFile(shipPlanner, "Build " + i);
                }
            }
            catch (OperationCanceledException)
            {
                Program.Log("Build generation was canceled.");
            }
            catch (Exception ex)
            {
                Program.LogError("Exception in build generation: " + ex.Message);
            }
        }

        private void BotWindow_FormClosing(object sender, FormClosingEventArgs e)
        {
            exiting = true;
            Program.SaveData();
            lock (Program.bots)
            {
                foreach (var item in Program.bots)
                {
                    item.SaveData(item.playerEntity.name);
                    item.running = false;
                }
            }
            Thread.Sleep(100);
        }
        private string lastDisplayedTarget = "None"; // Track last value to prevent redundant updates

        public void UpdatePriorityTarget(string targetName)
        {
            if (priorityTargetLabel.InvokeRequired)
            {
                priorityTargetLabel.Invoke(new Action(() =>
                {
                    if (lastDisplayedTarget != targetName || targetName == "None") // Ensure update on unset
                    {
                        priorityTargetLabel.Text = "Priority Target: " + targetName;
                        lastDisplayedTarget = targetName; // Update tracking variable
                    }
                }));
            }
            else
            {
                if (lastDisplayedTarget != targetName || targetName == "None") // Ensure update on unset
                {
                    priorityTargetLabel.Text = "Priority Target: " + targetName;
                    lastDisplayedTarget = targetName; // Update tracking variable
                }
            }
        }

        private void button_pauseAll_Click(object sender, EventArgs e)
        {
            Button targetButton = (Button)sender;

            Program.allBotsPaused = !Program.allBotsPaused;

            if (Program.allBotsPaused)
            {
                targetButton.Text = "Unpause bots";
                targetButton.BackColor = Color.Green;
            }
            else
            {
                targetButton.Text = "Pause all bots";
                targetButton.BackColor = Color.DarkGray;
            }
        }

        private void button4_clearConsole_Click(object sender, EventArgs e)
        {
            consoleText.Clear();
        }

        private void button5_unexploredGalaxiesLeft_Click(object sender, EventArgs e)
        {
            int remaining = UniverseMap.GetViableUnexploredGalaxies(null, new()).Count;

            int w4gals = 0;
            lock (UniverseMap.mtx)
            {
                foreach (var gal in UniverseMap.galaxies)
                {
                    if (UniverseMap.IsWarp4(gal.name))
                    {
                        w4gals++;
                    }
                }
            }

            MessageBox.Show($"There are {remaining} unexplored galaxies left, out of which {w4gals} are juxtas.", "Unexplored galaxies", MessageBoxButtons.OK);
        }

        private void button6_resetProspectingCooldowns_Click(object sender, EventArgs e)
        {
            lock (UniverseMap.mtx)
            {
                foreach (var gal in UniverseMap.galaxies)
                {
                    gal.prospectingCooldown = 0;
                }
                UniverseMap.Save();
            }
        }

        public void UpdateBotTarget(string botName, string targetInfo)
        {
            if (this.InvokeRequired)
            {
                this.Invoke(new Action(() => UpdateBotTarget(botName, targetInfo)));
            }
            else
            {
                lock (botTargetLabels)
                {
                    if (!botTargetLabels.ContainsKey(botName))
                    {
                        // Create a new label dynamically
                        Label botLabel = new Label();
                        botLabel.AutoSize = true;
                        botLabel.ForeColor = Color.White;
                        botLabel.Font = new Font("Arial", 10, FontStyle.Bold);

                        // Positioning below the priority target label
                        int labelOffset = priorityTargetLabel.Location.Y + 30 + (botTargetLabels.Count * 25);
                        botLabel.Location = new Point(priorityTargetLabel.Location.X, labelOffset);

                        // Add label to dictionary and UI
                        botTargetLabels[botName] = botLabel;
                        this.Controls.Add(botLabel);
                        this.Controls.SetChildIndex(botLabel, this.Controls.Count - 1);
                    }

                    // Update the label text
                    botTargetLabels[botName].Text = $"{botName} Target: {targetInfo}";
                }
            }
        }

        private void button7_prospectableGalsLeft_Click(object sender, EventArgs e)
        {
            try
            {
                var remaining = UniverseMap.GetViableProspectableGalaxies(null, new()).Count;
                var totalAcceptable = 0;
                long longestCooldown = 0;
                lock (UniverseMap.mtx)
                {
                    foreach (var gal in UniverseMap.galaxies)
                    {
                        if (UniverseMap.IsViableForProspecting(gal, null, new(), true))
                        {
                            totalAcceptable++;
                        }
                        if (gal.prospectingCooldown > longestCooldown)
                        {
                            longestCooldown = gal.prospectingCooldown;
                        }
                    }
                }

                // Get the date at which the cooldown ends
                var cooldownEnd = DateTime.Now.AddSeconds((Program.time - longestCooldown) / 1000);
                var cooldownEndStr = cooldownEnd.ToString("yyyy-MM-dd HH:mm:ss");
                var cooldownStr = "Longest cooldown ends at " + cooldownEndStr;
                if (Program.time < longestCooldown)
                {
                    cooldownStr += " (" + (cooldownEnd - DateTime.Now).ToString(@"hh\:mm\:ss") + " left)";
                }
                else
                {
                    cooldownStr += "(it already ended)";
                }

                // Get prospecting speed
                long oldestProspect = 0;
                AI_Prospector.UpdateProspectTimestamps();
                lock (AI_Prospector.ProspectTimestamps)
                {
                    foreach (var item in AI_Prospector.ProspectTimestamps)
                    {
                        if (item > oldestProspect)
                        {
                            oldestProspect = item;
                        }
                    }
                }
                var perHour = (double)AI_Prospector.ProspectTimestamps.Count * (Program.time - oldestProspect) / 3600;
                var estimatedCompletion = DateTime.Now.AddSeconds((long)(remaining / perHour * 3600));
                var estimatedCompletionTimeRemaining = estimatedCompletion - DateTime.Now;

                // Convert estimated completion to string date
                var estimatedCompletionStr = estimatedCompletion.ToString("yyyy-MM-dd HH:mm:ss");
                var estimatedCompletionTimeRemainingStr = estimatedCompletionTimeRemaining.ToString(@"hh\:mm\:ss");

                MessageBox.Show($"There are {remaining} / {totalAcceptable} prospectable galaxies left. {cooldownStr}. \r\n" +
                    $"Doing {perHour:F1}/h, estimated completion at {estimatedCompletionStr} (in {estimatedCompletionTimeRemainingStr})", "Prospectable galaxies", MessageBoxButtons.OK);
            }
            catch (System.Exception exc)
            {
                Program.LogError(exc.Message);
            }
        }

        private void button8_Click(object sender, EventArgs e)
        { // Resume all
            lock (Program.bots)
            {
                foreach (var bot in Program.bots)
                {
                    bot.Unpause(Color.LightGreen);
                }
            }
        }

        private void button9_stopAllShips_Click(object sender, EventArgs e)
        {
            lock (Program.bots)
            {
                foreach (var bot in Program.bots)
                {
                    bot.StopShip();
                }
            }
        }

        private void button10_Click(object sender, EventArgs e)
        {
            Program.GetProcessList("Star Sonata.exe", ref processList);
            // Iterate through the list and see if any of the processes don't belong to any bot
            lock (processList)
            {
                foreach (var process in processList)
                {
                    bool attached = false;
                    lock (Program.bots)
                    {
                        attached = Program.bots.Any(bot => bot.processID == process);
                    }

                    if (!attached)
                    {
                        var instance = Program.CreateNewBotInstance(process);
                    }
                }
            }
        }

        private void btnAllAiFCBot_Click(object sender, EventArgs e)
        {
            lock (Program.bots)
            {
                foreach (var bot in Program.bots)
                {
                    bot.SetAI<AI_DG>(true);
                    bot.SetCombatAI<CombatAI_FC>();
                    bot.Log("FC Bot");
                }
            }
            Program.Log("Set all bots to AI_DG with CombatAI_FC");
        }

        private ShipPlannerForm? plannerForm;

        private void OpenShipPlannerButton_Click(object sender, EventArgs e)
        {
            if (plannerForm == null || plannerForm.IsDisposed)
            {
                plannerForm = new ShipPlannerForm();
                plannerForm.Show();
            }
            else
            {
                plannerForm.Focus();
            }
        }

        private void button11_Click(object sender, EventArgs e)
        {
            if (addBotInstance == null || addBotInstance.IsDisposed)
            {
                // Show addBotInstance
                var addBotInstance = new AddBotInstance();
                addBotInstance.Show();
            }
            else
            {
                addBotInstance.Focus();
            }
        }

        private void button12_Click(object sender, EventArgs e)
        { // Set AI for all
            if (setAiForm == null || setAiForm.IsDisposed)
            {
                setAiForm = new();
                setAiForm.SetForAll();
                setAiForm.Show();
            }
            else
            {
                setAiForm.SetForAll();
                setAiForm.Show();
            }
        }

        private void button13_Click(object sender, EventArgs e)
        { // Autopilot all assist to
            SingleInputForm.Prompt(SingleInputForm.Mode.SetAssistApTarget);
        }

        private void button30_Click(object sender, EventArgs e)
        { // Disable Tractor
            bool state = AI_Assist.disableTractor;
            AI_Assist.disableTractor = !state;
            disableTractorButton.BackColor = AI_Assist.disableTractor ? Color.DarkGreen : Color.FromArgb(80, 80, 80);
        }

        private void button14_Click(object sender, EventArgs e)
        { // Dock
            lock (Program.bots)
            {
                foreach (var bot in Program.bots)
                {
                    if (bot.ai is not AI_Assist) continue;
                    bot.SendKey((char)Keys.R);
                }
            }
        }

        private void button15_Click(object sender, EventArgs e)
        { // Undock
            lock (Program.bots)
            {
                foreach (var bot in Program.bots)
                {
                    if (bot.ai is not AI_Assist) continue;
                    //async void Do() {
                    //    while(bot.IsDocked()) {
                    //        bot.Undock();
                    //    }
                    //}
                    //Do();
                    bot.Undock();
                }
            }
        }

        private void button16_Click(object sender, EventArgs e)
        { // Open alts
            SingleInputForm.Prompt(SingleInputForm.Mode.OpenAlts);
        }

        private void btnCheckSquadInvite_Click(object sender, EventArgs e)
        {
            lock (Program.bots)
            {
                foreach (var bot in Program.bots)
                {
                    bot.HandleSquadInviteAsync();
                }
            }
        }

        private void button17_Click(object sender, EventArgs e)
        { // Toggle autobrake
            bool state = AI_Assist.autoBrake;
            AI_Assist.autoBrake = !state;
            AutobrakeButton.BackColor = AI_Assist.autoBrake ? Color.DarkGreen : Color.FromArgb(80, 80, 80);
        }

        private void button18_Click(object sender, EventArgs e)
        { // Close alts
            lock (Program.bots)
            {
                for (int i = Program.bots.Count - 1; i >= 0; i--)
                {
                    var bot = Program.bots[i];
                    bot.running = false;
                    bot.CloseClient();
                    statusLabels.RemoveAt(i);
                    Program.bots.RemoveAt(i);
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        { // Load settings
            lock (Program.bots)
            {
                foreach (var bot in Program.bots)
                {
                    bot.botSettings.Load();
                }
            }
        }

        private void button19_Click(object sender, EventArgs e)
        { // Open explorer
            string appPath = System.Reflection.Assembly.GetExecutingAssembly().Location;
            Process.Start("explorer.exe", $"/select,\"{appPath}\"");
        }

        private void button20_Click(object sender, EventArgs e)
        { // Toggle combat movement
            AI_Assist.allowCombatMovement = !AI_Assist.allowCombatMovement;
            AllowCombatMovementButton.BackColor = AI_Assist.allowCombatMovement ? Color.DarkGreen : Color.FromArgb(80, 80, 80);
        }
        private void button28_Click(object sender, EventArgs e)
        { // Toggle SD combat movement
            AI_Assist.allowSDCombatMovement = !AI_Assist.allowSDCombatMovement;
            AllowSDCombatMovementButton.BackColor = AI_Assist.allowSDCombatMovement ? Color.DarkGreen : Color.FromArgb(80, 80, 80);
        }

        public void button21_Click(object sender, EventArgs e)
        { // Toggle fire at will
            AI_Assist.fireAtWill = !AI_Assist.fireAtWill;
            FireAtWillButton.BackColor = AI_Assist.fireAtWill ? Color.DarkGreen : Color.FromArgb(80, 80, 80);
        }

        private void button22_Click(object sender, EventArgs e)
        { // Toggle allow scooping
            AI_Assist.allowLootScooping = !AI_Assist.allowLootScooping;
            AllowLootingButton.BackColor = AI_Assist.allowLootScooping ? Color.DarkGreen : Color.FromArgb(80, 80, 80);
        }

        private void button24_Click(object sender, EventArgs e)
        { // All return home and pause
            lock (Program.bots)
            {
                foreach (var bot in Program.bots)
                {
                    bot.pauseAfterDumpingLoots = true;
                    bot.dumpLoots = true;
                }
            }
        }

        private void button25_Click(object sender, EventArgs e)
        { // Update shop prices from mc
            if (File.Exists("MCDataExtractor/shopexport.txt"))
            {
                var text = File.ReadAllText("MCDataExtractor/shopexport.txt");
                MCDataExtractor.ImportShopData(text);
            }
            if (File.Exists("MCDataExtractor/additional items.txt"))
            {
                var text = File.ReadAllText("MCDataExtractor/additional items.txt");
                MCDataExtractor.AddExtraItems(text);
            }
            if (File.Exists("MCDataExtractor/own shop data.txt"))
            {
                var text = File.ReadAllText("MCDataExtractor/own shop data.txt");
                var lines = text.Split('\n');
                MCDataExtractor.ownShopName = lines[0].Split('=')[1].Trim();
                MCDataExtractor.ownShopLocation = lines[1].Split('=')[1].Trim();
            }
            if (File.Exists("MCDataExtractor/ignored items.txt"))
            {
                var lines = File.ReadAllLines("MCDataExtractor/ignored items.txt");
                MCDataExtractor.ignoredItems = new(lines);
            }
            lock (Program.bots)
            {
                try
                {
                    Program.bots[0].updateMcPrices = true;
                }
                catch (System.Exception ex)
                {
                    Program.LogException(ex);
                }
            }
        }

        private void UseWarperButton_Click(object sender, EventArgs e)
        { // Use Warpers
            AI_Assist.useWarpers = !AI_Assist.useWarpers;
            UseWarpersButton.BackColor = AI_Assist.useWarpers ? Color.DarkGreen : Color.FromArgb(80, 80, 80);
        }


        private void btnOpenCommands_Click(object sender, EventArgs e)
        {
            // Create and show a new instance of CommandPanelForm.
            CommandPanelForm commandPanel = new CommandPanelForm();
            commandPanel.Show();
        }

        private void btnToggleFCAmplifier_Click(object sender, EventArgs e)
        {
            CombatAI_SquadFC.FieldAmplifierEnabled = !CombatAI_SquadFC.FieldAmplifierEnabled;
            btnToggleFCAmplifier.Text = CombatAI_SquadFC.FieldAmplifierEnabled ? "FC Amplifier: ON" : "FC Amplifier: OFF";
            btnToggleFCAmplifier.BackColor = CombatAI_SquadFC.FieldAmplifierEnabled ? Color.DarkGreen : Color.FromArgb(80, 80, 80);
        }

        private void btnDeployMode_Click(object sender, EventArgs e)
        {
            var engis = Program.bots
                .Where(b => b.botSettings.squadRole == Role.Engi && !b.IsDead)
                .ToList();

            if (engis.Count == 0) return;

            foreach (var bot in engis)
            {
                if (bot.ai is AI_Assist assist)
                {
                    assist.StartDeploying();
                    // Optionally refresh each button, or just pick one representative:
                }
            }

            // Refresh UI based on the first Engi’s state:
            RefreshDroneButtons((engis[0].ai as AI_Assist)!);
        }

        private void btnRetrieveMode_Click(object sender, EventArgs e)
        {
            var engis = Program.bots
                .Where(b => b.botSettings.squadRole == Role.Engi && !b.IsDead)
                .ToList();

            if (engis.Count == 0) return;

            foreach (var bot in engis)
            {
                if (bot.ai is AI_Assist assist)
                    assist.StartRetrieving();
            }

            RefreshDroneButtons((engis[0].ai as AI_Assist)!);
        }

        internal void RefreshDroneButtons(AI_Assist assist)
        {
            // If we’re not on the UI thread, re-invoke ourselves there
            if (InvokeRequired)
            {
                BeginInvoke((MethodInvoker)(() => RefreshDroneButtons(assist)));
                return;
            }

            // Now we’re safely on the UI thread — update the controls
            btnDeployMode.Text = assist.deployModeEnabled
                ? "⏸ Stop Deploy" : "▶ Deploy ON";
            btnDeployMode.BackColor = assist.deployModeEnabled
                ? Color.DarkGreen : Color.DimGray;

            btnRetrieveMode.Text = assist.retrieveModeEnabled
                ? "⏸ Stop Retrieve" : "▶ Retrieve ON";
            btnRetrieveMode.BackColor = assist.retrieveModeEnabled
                ? Color.DarkOrange : Color.DimGray;
        }

        private void btnEnableTravelAura_Click(object sender, EventArgs e)
        {
            CommandRegistry.CommandEnableTravelAuraForGunnersAndFCs();
        }

        private void btnCombatAuras_Click(object sender, EventArgs e)
        {
            CommandRegistry.CommandCombatAuras();
        }
        private void btnCommandAPToLeader_Click(object sender, EventArgs e)
        {
            // Execute the command associated with F1:
            CommandRegistry.ExecuteCommand(Keys.F1);
        }

        private void btnCommandAPToLeaderTarget_Click(object sender, EventArgs e)
        {
            CommandRegistry.ExecuteCommand(Keys.F2);
        }

        private void btnCommandSetPriorityTarget_Click(object sender, EventArgs e)
        {
            CommandRegistry.ExecuteCommand(Keys.F3);
        }

        private void btnCommandAPToLeaderTargetSpeedUp_Click(object sender, EventArgs e)
        {
            CommandRegistry.ExecuteCommand(Keys.F4);
        }

        private void btnCommandWarpAllExceptLeader_Click(object sender, EventArgs e)
        {
            CommandRegistry.ExecuteCommand(Keys.F5);
        }

        private void btnCommandUnsetPriorityTarget_Click(object sender, EventArgs e)
        {
            CommandRegistry.ExecuteCommand(Keys.F6);
        }

        private void btnCommandUnsetForcedGalaxy_Click(object sender, EventArgs e)
        {
            CommandRegistry.ExecuteCommand(Keys.F7);
        }

        private void btnCommandRoleBasedFormation_Click(object sender, EventArgs e)
        {
            CommandRegistry.ExecuteCommand(Keys.F8);
        }

        private void btnCommandF9_Click(object sender, EventArgs e)
        {
            CommandRegistry.ExecuteCommand(Keys.F9);
        }

        private void btnCommandStopShipsInSameGalAsLeader_Click(object sender, EventArgs e)
        {
            CommandRegistry.ExecuteCommand(Keys.F10);
        }

        private void btnCommandGetToLeadersGal_Click(object sender, EventArgs e)
        {
            CommandRegistry.ExecuteCommand(Keys.F11);
        }

        private void btnCommandSetLeader_Click(object sender, EventArgs e)
        {
            CommandRegistry.ExecuteCommand(Keys.F12);
        }



        private void btnAllAiAssist_Click(object sender, EventArgs e)
        {
            // Lock the bots list while iterating.
            lock (Program.bots)
            {
                foreach (var bot in Program.bots)
                {
                    // Set each bot's AI to AI_Assist.
                    bot.SetAI<AI_Assist>(true);
                    bot.Log("Set AI to AI_Assist");
                }
            }
            Program.LogSpecial("ALL AI_ASSIST command executed for all bots.");
        }
        private void btnSetCombatAiByRole_Click(object sender, EventArgs e)
        {
            lock (Program.bots)
            {
                foreach (var bot in Program.bots)
                {
                    // Only consider bots using AI_Assist.
                    if (!(bot.ai is AI_Assist))
                        continue;

                    // Set Combat AI based on the bot's role.
                    switch (bot.botSettings.squadRole)
                    {
                        case Role.DPS:
                            // Assuming you have a CombatAI_Sniper class.
                            bot.SetCombatAI<CombatAI_SquadSpeedDemon>();
                            bot.Log("Set Combat AI to Sniper for DPS role");
                            break;
                        case Role.Gunner:
                            bot.SetCombatAI<CombatAI_Gunner>();
                            bot.Log("Set Combat AI to Gunner for Gunner role");
                            break;
                        case Role.FC:
                            bot.SetCombatAI<CombatAI_SquadFC>();
                            bot.Log("Set Combat AI to FC for FC role");
                            break;
                        // Add additional cases if desired.
                        default:
                            // Optionally, set a default combat AI or do nothing.
                            break;
                    }
                }
            }
            Program.LogSpecial("Combat AI set based on roles for all bots.");
        }


        private void consoleText_TextChanged(object sender, EventArgs e)
        {

        }

        private void testButton_Click(object sender, EventArgs e)
        {
            // instantiate the BlueprintForm, not the project name
            var form = new BlueprintForm();
            form.Show();        // or ShowDialog() if you want it modal
        }


        private void EquipTrackers_Click(object sender, EventArgs e)
        {
            // Lock the bots list while iterating.
            lock (Program.bots)
            {
                foreach (var bot in Program.bots)
                {
                    // Only consider bots using AI_Assist.
                    if (!(bot.ai is AI_Assist))
                        continue;

                    var Tracker = bot.inventory.GetItem(Program.BlueTrackers);

                    if (Tracker != null)
                    {
                        bot.inventory.UseItem(Tracker);
                    }
                }
            }
        }


        //=================================================== TASKS =========================================================

    }

    public static class ThreadHelperClass {
        private static object loggingLock = new();

        internal class SetTextCallbackQueue {
            internal BotInstance bot;
            internal Form form;
            internal Control control;
            internal string text;
        }

        internal static Queue<SetTextCallbackQueue> queue = new Queue<SetTextCallbackQueue>();

        private static long setTextCooldown = 0;
        private static long appendTextCooldown = 0;

        public delegate void SetTextCallback(Form f, Control ctrl, string text);
        internal static void QueueSetText(BotInstance forBot, Form form, Control control, string text) {
            lock (queue) {
                if (queue.FirstOrDefault(e => e.bot == forBot) != default) return;
                queue.Enqueue(new SetTextCallbackQueue() { bot = forBot, form = form, control = control, text = text });
            }
        }
        internal static void SetTextInternal(Form form, Control ctrl, string text) {
            if (BotWindow.exiting) return;
            if (ctrl.InvokeRequired) {
                try {
                    if (Program.time < setTextCooldown) return;
                    setTextCooldown = Program.time + 10;
                    SetTextCallback d = new SetTextCallback(SetTextInternal);
                    form.Invoke(d, new object[] { form, ctrl, text });
                } catch (Exception e) { }
            } else {
                ctrl.Text = text;
            }
        }
        delegate void AppendTextCallback(Form f, RichTextBox ctrl, string text);
        public static void AppendText(Form form, RichTextBox ctrl, string text) {
            if (BotWindow.exiting) return;
            if (ctrl.InvokeRequired) {
                //if(Program.time < appendTextCooldown) return;
                //appendTextCooldown = Program.time + 10;
                AppendTextCallback d = new AppendTextCallback(AppendText);
                form.Invoke(d, new object[] { form, ctrl, text });
            } else {
                lock (loggingLock) {
                    ctrl.AppendText(text);
                }
            }
        }
        delegate void AppendTextCallback2(Form f, RichTextBox ctrl, string text, Color c);
        public static void AppendText(Form form, RichTextBox ctrl, string text, Color c) {
            if (BotWindow.exiting) return;
            if (ctrl.InvokeRequired) {
                //if(Program.time < appendTextCooldown) return;
                //appendTextCooldown = Program.time + 10;
                AppendTextCallback2 d = new AppendTextCallback2(AppendText);
                form.Invoke(d, new object[] { form, ctrl, text, c });
            } else {
                lock (loggingLock) {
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
            if (BotWindow.exiting) return;
            if (ctrl.InvokeRequired) {
                ScrollToCaretCallback d = new ScrollToCaretCallback(ScrollToCaret);
                form.Invoke(d, new object[] { form, ctrl });
            } else {
                lock (loggingLock) {
                    ctrl.ScrollToCaret();
                }
            }
        }
        delegate void ForceColorCallback(Form f, Control ctrl, Color c);
        public static void ForceColor(Form form, Control ctrl, Color c) {
            if (BotWindow.exiting) return;
            if (ctrl.InvokeRequired) {
                ForceColorCallback d = new ForceColorCallback(ForceColor);
                form.Invoke(d, new object[] { form, ctrl, c });
            } else {
                lock (loggingLock) {
                    ctrl.ForeColor = c;
                }
            }
        }

    }
}