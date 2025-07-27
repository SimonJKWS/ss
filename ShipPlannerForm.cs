using System;
using System.Drawing;
using System.Linq;
using System.Numerics;
using System.Text.Json;
using System.Windows.Forms;
using static ssbot_6_cs.ItemDatabase;
using static ssbot_6_cs.ItemDatabase.Multipliers;
using static ssbot_6_cs.ShipPlanner;

namespace ssbot_6_cs
{
    public partial class ShipPlannerForm : Form
    {
        // Tech range controls for each item type.
        private NumericUpDown shipTechMin, shipTechMax, augTechMin, augTechMax;
        private NumericUpDown shieldTechMin, shieldTechMax, energyTechMin, energyTechMax;
        private NumericUpDown engineTechMin, engineTechMax, capacitorTechMin, capacitorTechMax;
        private NumericUpDown chargerTechMin, chargerTechMax, overloaderTechMin, overloaderTechMax, radarTechMin, radarTechMax;
        private NumericUpDown weaponTechMin, weaponTechMax;
        private NumericUpDown cloakTechMin, cloakTechMax;
        // Score settings controls (fields)
        private NumericUpDown nudScoreShield;
        private NumericUpDown nudScoreShieldRegen;
        private NumericUpDown nudScoreDPS;
        private NumericUpDown nudScoreSustainableDPS;
        private NumericUpDown nudScoreResist;
        private NumericUpDown nudScoreElec;
        private NumericUpDown nudScoreHostility;
        private NumericUpDown nudScoreEnergy;
        private NumericUpDown nudScoreRange;
        private NumericUpDown nudScoreCritChance;
        private NumericUpDown nudScoreCritDamage;
        private NumericUpDown nudMinWeaponSustainability;
        private NumericUpDown nudMinElecRegen;
        private NumericUpDown nudAdditionalElec;
        private NumericUpDown nudAdditionalDPSStat;

        ComboBox cbShipSelect, cbWeaponSelect, cbShieldSelect, cbEnergySelect, cbEngineSelect;
        ComboBox cbCapacitorSelect, cbExpanderSelect, cbChargerSelect, cbRadarSelect, cbCloakSelect;
        ComboBox cbAug1Select, cbAug2Select, cbAug3Select, cbOverloaderSelect, cbAug4Select;
        ComboBox cbClassSelect;
        Button btnBuildShip;

        private NumericUpDown nudPopulationSize;
        private NumericUpDown nudGenerations;
        private NumericUpDown nudCrossoverRate;
        private NumericUpDown nudMutationRate;

        private RichTextBox outputBox;
        private Label progressLabel;

        private Panel topToolbar;
        private Button btnGenerate, btnClear, btnExport, btnImport;

        private ComboBox cbAllowedClass;
        private ShipPlanner runningPlanner;

        private enum ScanningState { Idle, Running, Aborted }
        private ScanningState currentScanningState = ScanningState.Idle;
        private CancellationTokenSource cts;

        public ShipPlannerForm()
        {
            InitializeComponent();
            InitializeUI();
        }

        private void InitializeUI()
        {
            this.Text = "Ship Planner";
            this.Size = new Size(1400, 1000);
            this.MinimumSize = new Size(1100, 800);
            this.BackColor = Color.FromArgb(30, 30, 30);
            this.ForeColor = Color.White;
            this.Font = new Font("Segoe UI", 10);
            this.FormBorderStyle = FormBorderStyle.Sizable;
            this.MaximizeBox = true;

            BuildTopToolbar();

            Panel divider = new Panel
            {
                Height = 1,
                Dock = DockStyle.Top,
                BackColor = Color.FromArgb(60, 60, 60)
            };
            this.Controls.Add(divider);
            this.Controls.SetChildIndex(divider, 0);

            // === MAIN SPLIT: Left Filters | Right Content ===
            var mainSplit = new SplitContainer
            {
                Dock = DockStyle.Fill,
                Orientation = Orientation.Vertical,
                SplitterDistance = (int)(this.Width * 0.03),
                BackColor = Color.FromArgb(30, 30, 30),
                SplitterWidth = 3
            };

            // LEFT PANEL: Filters
            Panel leftPanel = new Panel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                BackColor = Color.FromArgb(25, 25, 25),
                Padding = new Padding(5)
            };
            BuildLeftPanel(leftPanel);
            mainSplit.Panel1.Controls.Add(leftPanel);

            // RIGHT SPLIT: Output Top | Manual Panel Bottom
            var rightSplit = new SplitContainer
            {
                Dock = DockStyle.Fill,
                Orientation = Orientation.Horizontal,
                SplitterDistance = 100, //500
                SplitterWidth = 3,      // 4
                BackColor = Color.FromArgb(25, 25, 25)
            };

            // OUTPUT PANEL
            Panel outputPanel = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(5),
                BackColor = Color.FromArgb(25, 25, 25)
            };
            BuildOutputPanel(outputPanel);
            rightSplit.Panel1.Controls.Add(outputPanel);

            // MANUAL BUILD PANEL
            Panel manualPanel = new Panel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                BackColor = Color.FromArgb(25, 25, 25),
                Padding = new Padding(5)
            };
            BuildManualSelectionPanel(manualPanel);
            rightSplit.Panel2.Controls.Add(manualPanel);

            mainSplit.Panel2.Controls.Add(rightSplit);

            // Add to form
            this.Controls.Add(mainSplit);
            this.Controls.SetChildIndex(mainSplit, 1); // Below toolbar
        }

        private void BuildTopToolbar()
        {
            topToolbar = new FlowLayoutPanel
            {
                Height = 48,
                Dock = DockStyle.Top,
                FlowDirection = FlowDirection.LeftToRight,
                AutoSize = true,
                WrapContents = false,
                BackColor = Color.FromArgb(25, 25, 25),
                Padding = new Padding(10, 8, 10, 8),
            };

            // Main buttons
            btnGenerate = CreateToolbarButton("🚀 Generate Builds", Color.Lime);
            btnGenerate.Click += GenerateButton_Click;

            btnClear = CreateToolbarButton("🧹 Clear Output", Color.SkyBlue);
            btnClear.Click += (s, e) =>
            {
                outputBox.Clear();
                outputBox.SelectionColor = Color.White;
            };

            btnExport = CreateToolbarButton("TBC", Color.Goldenrod);
            btnExport.Click += (s, e) => MessageBox.Show("Coming soon");

            btnImport = CreateToolbarButton("TBC", Color.Orange);
            btnImport.Click += (s, e) => MessageBox.Show("Coming soon");

            topToolbar.Controls.AddRange(new[] { btnGenerate, btnClear, btnExport, btnImport });

            // 🔸 Add separator AFTER main buttons
            var separator = new Panel
            {
                Width = 1,
                Height = 32,
                BackColor = Color.Gray,
                Margin = new Padding(10, 0, 10, 0)
            };
            topToolbar.Controls.Add(separator);

            // Preset buttons
            var btnExportPreset = CreateToolbarButton("📤 Export Preset", Color.Orange);
            btnExportPreset.Click += (s, e) => ExportPreset();

            var btnImportPreset = CreateToolbarButton("📥 Import Preset", Color.DeepSkyBlue);
            btnImportPreset.Click += (s, e) => ImportPreset();

            var btnExportManualSelection = CreateToolbarButton("📤 Export Manual Selection", Color.Orange);
            btnExportManualSelection.Click += (s, e) => ExportManualSelectionPreset();

            var btnImportManualSelection = CreateToolbarButton("📥 Import Manual Selection", Color.DeepSkyBlue);
            btnImportManualSelection.Click += (s, e) => ImportManualSelectionPreset();

            topToolbar.Controls.Add(btnExportPreset);
            topToolbar.Controls.Add(btnImportPreset);
            topToolbar.Controls.Add(btnExportManualSelection);
            topToolbar.Controls.Add(btnImportManualSelection);

            this.Controls.Add(topToolbar);
        }

        private Button CreateToolbarButton(string text, Color foreColor)
        {
            return new Button
            {
                Text = text,
                FlatStyle = FlatStyle.Flat,
                Height = 32,
                Width = 140,
                Margin = new Padding(10, 0, 0, 0),
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                BackColor = Color.FromArgb(40, 40, 40),
                ForeColor = foreColor,
                FlatAppearance = { BorderSize = 0 }
            };
        }

        private void BuildLeftPanel(Panel leftPanel)
        {
            Label sectionHeader(string text) => new Label
            {
                Text = text,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = Color.Cyan,
                AutoSize = true,
                Margin = new Padding(0, 10, 0, 5)
            };

            TableLayoutPanel container = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                ColumnCount = 1,   // 🔧 ONLY ONE COLUMN NEEDED
                AutoSize = true,
                Padding = new Padding(5),
            };

            // ===== ALLOWED CLASS =====
            container.Controls.Add(sectionHeader("Allowed Class"));
            cbAllowedClass = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Width = 300,
                BackColor = Color.FromArgb(40, 40, 40),
                ForeColor = Color.White
            };
            cbAllowedClass.Items.AddRange(new[] {
    "Ranger", "Gunner", "Engineer", "Shield Monkey",
    "Fleet Commander", "Speed Demon", "Berserker", "Seer"
});
            cbAllowedClass.SelectedIndex = 0;  // default
            container.Controls.Add(cbAllowedClass);

            // ===== TECH RANGE FILTERS =====
            container.Controls.Add(sectionHeader("Tech Level Filters"));

            CreateTechRangeRow(container, "Ship Tech", out shipTechMin, out shipTechMax);
            CreateTechRangeRow(container, "Weapon Tech", out weaponTechMin, out weaponTechMax);
            CreateTechRangeRow(container, "Augmenter Tech", out augTechMin, out augTechMax);
            CreateTechRangeRow(container, "Shield Tech", out shieldTechMin, out shieldTechMax);
            CreateTechRangeRow(container, "Energy Tech", out energyTechMin, out energyTechMax);
            CreateTechRangeRow(container, "Engine Tech", out engineTechMin, out engineTechMax);
            CreateTechRangeRow(container, "Capacitor Tech", out capacitorTechMin, out capacitorTechMax);
            CreateTechRangeRow(container, "Overloader Tech", out overloaderTechMin, out overloaderTechMax);
            CreateTechRangeRow(container, "Charger Tech", out chargerTechMin, out chargerTechMax);
            CreateTechRangeRow(container, "Radar Tech", out radarTechMin, out radarTechMax);
            CreateTechRangeRow(container, "Cloak Tech", out cloakTechMin, out cloakTechMax);

            // ===== SCORE SETTINGS =====
            container.Controls.Add(sectionHeader("Scoring Weights"));
            BuildScoringInputs(container);

            // == GA SETTINGS == 
            container.Controls.Add(sectionHeader("Genetic Algorithm Settings"));

            AddGAInput("Population Size", ref nudPopulationSize, 100, 20000, 1000, 1, container);
            AddGAInput("Generations", ref nudGenerations, 100, 20000, 1000, 1, container);
            AddGAInput("Crossover Rate", ref nudCrossoverRate, 0, 1, 0.7m, 0.01m, container);
            AddGAInput("Mutation Rate", ref nudMutationRate, 0, 1, 0.1m, 0.01m, container);

            leftPanel.Controls.Add(container);
        }

        private void CreateTechRangeRow(Control container, string label, out NumericUpDown min, out NumericUpDown max)
        {
            Panel row = new Panel
            {
                Width = 300,
                Height = 30
            };

            Label lbl = new Label
            {
                Text = label,
                Width = 120,
                ForeColor = Color.White,
                TextAlign = ContentAlignment.MiddleLeft,
                Location = new Point(0, 5)
            };

            min = new NumericUpDown
            {
                Minimum = 0,
                Maximum = 99,
                Value = 20, // Default min value
                Width = 60,
                Location = new Point(130, 3),
                BackColor = Color.FromArgb(40, 40, 40),
                ForeColor = Color.White
            };

            max = new NumericUpDown
            {
                Minimum = 0,
                Maximum = 99,
                Value = 99, // Default max value
                Width = 60,
                Location = new Point(200, 3),
                BackColor = Color.FromArgb(40, 40, 40),
                ForeColor = Color.White
            };

            row.Controls.Add(lbl);
            row.Controls.Add(min);
            row.Controls.Add(max);
            container.Controls.Add(row);
        }

        private void BuildScoringInputs(Control container)
        {
            void AddScoreInput(string label, ref NumericUpDown field, decimal min = -10, decimal max = 10, decimal def = 0)
            {
                Panel row = new Panel { Width = 300, Height = 30 };
                Label lbl = new Label
                {
                    Text = label,
                    Width = 180,
                    Location = new Point(0, 5),
                    ForeColor = Color.White
                };
                field = new NumericUpDown
                {
                    Minimum = min,
                    Maximum = max,
                    DecimalPlaces = 2,
                    Increment = 0.1M,
                    Value = def,
                    Width = 60,
                    Location = new Point(190, 3),
                    BackColor = Color.FromArgb(40, 40, 40),
                    ForeColor = Color.White
                };
                row.Controls.Add(lbl);
                row.Controls.Add(field);
                container.Controls.Add(row);
            }

            AddScoreInput("Shield Weight", ref nudScoreShield);
            AddScoreInput("Shield Regen Weight", ref nudScoreShieldRegen);
            AddScoreInput("DPS Weight", ref nudScoreDPS);
            AddScoreInput("Sustainable DPS Weight", ref nudScoreSustainableDPS);
            AddScoreInput("Resistances Weight", ref nudScoreResist);
            AddScoreInput("Energy Regen Weight", ref nudScoreElec);
            AddScoreInput("Hostility Weight", ref nudScoreHostility);
            AddScoreInput("Energy Amount Weight", ref nudScoreEnergy);
            AddScoreInput("Range Weight", ref nudScoreRange);
            AddScoreInput("Crit Chance Weight", ref nudScoreCritChance);
            AddScoreInput("Crit Damage Weight", ref nudScoreCritDamage);

            AddScoreInput("Min Weapon Sustainability", ref nudMinWeaponSustainability, 0, 300, 30);
            AddScoreInput("Min Elec Regen", ref nudMinElecRegen, 0, 100, 1);
            AddScoreInput("Additional Elec", ref nudAdditionalElec, -100, 100, 0);
            AddScoreInput("Additional DPS Stat", ref nudAdditionalDPSStat, -100, 100, 0);
        }

        private void AddGAInput(string label, ref NumericUpDown field, decimal min, decimal max, decimal def, decimal increment = 1, Control container = null)
        {
            Panel row = new Panel { Width = 300, Height = 30 };
            Label lbl = new Label
            {
                Text = label,
                Width = 180,
                Location = new Point(0, 5),
                ForeColor = Color.White
            };
            field = new NumericUpDown
            {
                Minimum = min,
                Maximum = max,
                DecimalPlaces = increment < 1 ? 2 : 0,
                Increment = increment,
                Value = def,
                Width = 60,
                Location = new Point(190, 3),
                BackColor = Color.FromArgb(40, 40, 40),
                ForeColor = Color.White
            };
            row.Controls.Add(lbl);
            row.Controls.Add(field);

            container?.Controls.Add(row); // ✅ this adds it to the container passed in
        }

        private void BuildOutputPanel(Panel outputPanel)
        {
            outputBox = new RichTextBox
            {
                Dock = DockStyle.Fill,
                Font = new Font("Consolas", 10),
                ReadOnly = true,
                WordWrap = false,
                BackColor = Color.FromArgb(15, 15, 15),
                ForeColor = Color.White,
                BorderStyle = BorderStyle.None,
                ScrollBars = RichTextBoxScrollBars.Both
            };

            progressLabel = new Label
            {
                Text = "Progress: Idle",
                ForeColor = Color.Yellow,
                Font = new Font("Segoe UI", 9, FontStyle.Italic),
                Height = 24,
                Dock = DockStyle.Bottom,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(5, 2, 0, 2)
            };

            outputPanel.Controls.Add(outputBox);
            outputPanel.Controls.Add(progressLabel);
        }

        private void ExportPreset()
        {
            // Create presets folder if it doesn't exist
            string presetFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ShipPlannerPresets");
            Directory.CreateDirectory(presetFolder);

            ShipPlannerPreset preset = new ShipPlannerPreset
            {
                MinShipTech = (int)shipTechMin.Value,
                MaxShipTech = (int)shipTechMax.Value,
                MinAugTech = (int)augTechMin.Value,
                MaxAugTech = (int)augTechMax.Value,
                MinWeaponTech = (int)weaponTechMin.Value,
                MaxWeaponTech = (int)weaponTechMax.Value,
                MinShieldTech = (int)shieldTechMin.Value,
                MaxShieldTech = (int)shieldTechMax.Value,
                MinEnergyTech = (int)energyTechMin.Value,
                MaxEnergyTech = (int)energyTechMax.Value,
                MinEngineTech = (int)engineTechMin.Value,
                MaxEngineTech = (int)engineTechMax.Value,
                MinCapacitorTech = (int)capacitorTechMin.Value,
                MaxCapacitorTech = (int)capacitorTechMax.Value,
                MinOverloaderTech = (int)overloaderTechMin.Value,
                MaxOverloaderTech = (int)overloaderTechMax.Value,
                MinChargerTech = (int)chargerTechMin.Value,
                MaxChargerTech = (int)chargerTechMax.Value,
                MinRadarTech = (int)radarTechMin.Value,
                MaxRadarTech = (int)radarTechMax.Value,
                MinCloakTech = (int)cloakTechMin.Value,
                MaxCloakTech = (int)cloakTechMax.Value,

                ScoreValue_Shield = (float)nudScoreShield.Value,
                ScoreValue_ShieldRegen = (float)nudScoreShieldRegen.Value,
                ScoreValue_Dps = (float)nudScoreDPS.Value,
                ScoreValue_SustainableDps = (float)nudScoreSustainableDPS.Value,
                ScoreValue_Resist = (float)nudScoreResist.Value,
                ScoreValue_Elec = (float)nudScoreElec.Value,
                ScoreValue_Hostility = (float)nudScoreHostility.Value,
                ScoreValue_Energy = (float)nudScoreEnergy.Value,
                ScoreValue_Range = (float)nudScoreRange.Value,
                ScoreValue_CritChance = (float)nudScoreCritChance.Value,
                ScoreValue_CritDamage = (float)nudScoreCritDamage.Value,

                MinWeaponSustainability = (float)nudMinWeaponSustainability.Value,
                MinElecRegen = (float)nudMinElecRegen.Value,
                AdditionalElec = (float)nudAdditionalElec.Value,
                AdditionalDpsStat = (float)nudAdditionalDPSStat.Value
            };

            var json = JsonSerializer.Serialize(preset, new JsonSerializerOptions { WriteIndented = true });

            using SaveFileDialog dlg = new SaveFileDialog
            {
                Filter = "JSON Files (*.json)|*.json",
                InitialDirectory = presetFolder,
                FileName = "shipplanner_preset.json"
            };

            if (dlg.ShowDialog() == DialogResult.OK)
            {
                File.WriteAllText(dlg.FileName, json);
                MessageBox.Show("Preset exported successfully.");
            }
        }

        private void ImportPreset()
        {
            string presetFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ShipPlannerPresets");
            Directory.CreateDirectory(presetFolder);

            using OpenFileDialog dlg = new OpenFileDialog
            {
                Filter = "JSON Files (*.json)|*.json",
                InitialDirectory = presetFolder,
                Title = "Import Ship Planner Preset"
            };

            if (dlg.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    var json = File.ReadAllText(dlg.FileName);
                    var preset = JsonSerializer.Deserialize<ShipPlannerPreset>(json, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });

                    shipTechMin.Value = preset.MinShipTech;
                    shipTechMax.Value = preset.MaxShipTech;
                    augTechMin.Value = preset.MinAugTech;
                    augTechMax.Value = preset.MaxAugTech;
                    weaponTechMin.Value = preset.MinWeaponTech;
                    weaponTechMax.Value = preset.MaxWeaponTech;
                    shieldTechMin.Value = preset.MinShieldTech;
                    shieldTechMax.Value = preset.MaxShieldTech;
                    energyTechMin.Value = preset.MinEnergyTech;
                    energyTechMax.Value = preset.MaxEnergyTech;
                    engineTechMin.Value = preset.MinEngineTech;
                    engineTechMax.Value = preset.MaxEngineTech;
                    overloaderTechMin.Value = preset.MinOverloaderTech;
                    overloaderTechMax.Value = preset.MaxOverloaderTech;
                    capacitorTechMin.Value = preset.MinCapacitorTech;
                    capacitorTechMax.Value = preset.MaxCapacitorTech;
                    chargerTechMin.Value = preset.MinChargerTech;
                    chargerTechMax.Value = preset.MaxChargerTech;
                    radarTechMin.Value = preset.MinRadarTech;
                    radarTechMax.Value = preset.MaxRadarTech;
                    cloakTechMin.Value = preset.MinCloakTech;
                    cloakTechMax.Value = preset.MaxCloakTech;

                    nudScoreShield.Value = (decimal)preset.ScoreValue_Shield;
                    nudScoreShieldRegen.Value = (decimal)preset.ScoreValue_ShieldRegen;
                    nudScoreDPS.Value = (decimal)preset.ScoreValue_Dps;
                    nudScoreSustainableDPS.Value = (decimal)preset.ScoreValue_SustainableDps;
                    nudScoreResist.Value = (decimal)preset.ScoreValue_Resist;
                    nudScoreElec.Value = (decimal)preset.ScoreValue_Elec;
                    nudScoreHostility.Value = (decimal)preset.ScoreValue_Hostility;
                    nudScoreEnergy.Value = (decimal)preset.ScoreValue_Energy;
                    nudScoreRange.Value = (decimal)preset.ScoreValue_Range;
                    nudScoreCritChance.Value = (decimal)preset.ScoreValue_CritChance;
                    nudScoreCritDamage.Value = (decimal)preset.ScoreValue_CritDamage;

                    nudMinWeaponSustainability.Value = (decimal)preset.MinWeaponSustainability;
                    nudMinElecRegen.Value = (decimal)preset.MinElecRegen;
                    nudAdditionalElec.Value = (decimal)preset.AdditionalElec;
                    nudAdditionalDPSStat.Value = (decimal)preset.AdditionalDpsStat;

                    MessageBox.Show("Preset imported successfully.");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Failed to import preset:\n" + ex.Message);
                }
            }
        }

        private void ExportManualSelectionPreset()
        {
            string presetFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ShipPlannerPresets");
            Directory.CreateDirectory(presetFolder);

            ManualItemSelectionPreset preset = new ManualItemSelectionPreset
            {
                Ship = cbShipSelect.SelectedItem?.ToString(),
                Weapon = cbWeaponSelect.SelectedItem?.ToString(),
                Shield = cbShieldSelect.SelectedItem?.ToString(),
                Energy = cbEnergySelect.SelectedItem?.ToString(),
                Engine = cbEngineSelect.SelectedItem?.ToString(),
                Capacitor = cbCapacitorSelect.SelectedItem?.ToString(),
                Expander = cbExpanderSelect.SelectedItem?.ToString(),
                Overloader = cbOverloaderSelect.SelectedItem?.ToString(),
                Charger = cbChargerSelect.SelectedItem?.ToString(),
                Radar = cbRadarSelect.SelectedItem?.ToString(),
                Cloak = cbCloakSelect.SelectedItem?.ToString(),
                Aug1 = cbAug1Select.SelectedItem?.ToString(),
                Aug2 = cbAug2Select.SelectedItem?.ToString(),
                Aug3 = cbAug3Select.SelectedItem?.ToString(),
                Aug4 = cbAug4Select.SelectedItem?.ToString()
            };

            var json = JsonSerializer.Serialize(preset, new JsonSerializerOptions { WriteIndented = true });

            using SaveFileDialog dlg = new SaveFileDialog
            {
                Filter = "JSON Files (*.json)|*.json",
                InitialDirectory = presetFolder,
                FileName = "manual_item_selection_preset.json"
            };

            if (dlg.ShowDialog() == DialogResult.OK)
            {
                File.WriteAllText(dlg.FileName, json);
                MessageBox.Show("Manual item selection preset exported successfully.");
            }
        }

        private void ImportManualSelectionPreset()
        {
            string presetFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ShipPlannerPresets");
            Directory.CreateDirectory(presetFolder);

            using OpenFileDialog dlg = new OpenFileDialog
            {
                Filter = "JSON Files (*.json)|*.json",
                InitialDirectory = presetFolder,
                Title = "Import Manual Item Selection Preset"
            };

            if (dlg.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    var json = File.ReadAllText(dlg.FileName);
                    var preset = JsonSerializer.Deserialize<ManualItemSelectionPreset>(json, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });

                    cbShipSelect.SelectedItem = preset.Ship;
                    cbWeaponSelect.SelectedItem = preset.Weapon;
                    cbShieldSelect.SelectedItem = preset.Shield;
                    cbEnergySelect.SelectedItem = preset.Energy;
                    cbExpanderSelect.SelectedItem = preset.Expander;
                    cbEngineSelect.SelectedItem = preset.Engine;
                    cbCapacitorSelect.SelectedItem = preset.Capacitor;
                    cbOverloaderSelect.SelectedItem = preset.Overloader;
                    cbChargerSelect.SelectedItem = preset.Charger;
                    cbRadarSelect.SelectedItem = preset.Radar;
                    cbCloakSelect.SelectedItem = preset.Cloak;
                    cbAug1Select.SelectedItem = preset.Aug1;
                    cbAug2Select.SelectedItem = preset.Aug2;
                    cbAug3Select.SelectedItem = preset.Aug3;
                    cbAug4Select.SelectedItem = preset.Aug4;

                    MessageBox.Show("Manual item selection preset imported successfully.");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Failed to import manual item selection preset:\n" + ex.Message);
                }
            }
        }

        private void BuildManualSelectionPanel(Panel manualPanel)
        {
            Label sectionHeader(string text) => new Label
            {
                Text = text,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = Color.Cyan,
                AutoSize = true,
                Margin = new Padding(0, 10, 0, 5)
            };

            TableLayoutPanel container = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                ColumnCount = 3,
                AutoSize = true,
                Padding = new Padding(5)
            };

            // Set column widths to evenly split the space
            container.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33f));
            container.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33f));
            container.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34f));

            int row = 0;

            // Manual Item Selection header
            var manualHeader = sectionHeader("Manual Item Selection");
            container.Controls.Add(manualHeader, 0, row);
            container.SetColumnSpan(manualHeader, 2); // span cols 0 & 1
                                                   

            CreateSearchableCombo(container, "Class:", out cbClassSelect,
                Enum.GetNames(typeof(CharacterClass)), row, 0);
            row++;

            row++;
            CreateSearchableCombo(container, "Ship:", out cbShipSelect, ItemDatabase.ships.Select(s => s.name).ToArray(), row, 0);
            CreateSearchableCombo(container, "Weapon:", out cbWeaponSelect, ItemDatabase.weapons.Select(w => w.name).ToArray(), row, 1);
            CreateSearchableCombo(container, "Shield:", out cbShieldSelect, ItemDatabase.shields.Select(s => s.name).ToArray(), row, 2);

            row++;
            CreateSearchableCombo(container, "Energy:", out cbEnergySelect, ItemDatabase.energies.Select(e => e.name).ToArray(), row, 0);
            CreateSearchableCombo(container, "Engine:", out cbEngineSelect, ItemDatabase.engines.Select(e => e.name).ToArray(), row, 1);
            CreateSearchableCombo(container, "Capacitor:", out cbCapacitorSelect, ItemDatabase.capacitors.Select(c => c.name).ToArray(), row, 2);

            row++;
            CreateSearchableCombo(container, "Charger:", out cbChargerSelect, ItemDatabase.shieldchargers.Select(c => c.name).ToArray(), row, 0);
            CreateSearchableCombo(container, "Radar:", out cbRadarSelect, ItemDatabase.radars.Select(r => r.name).ToArray(), row, 1);
            CreateSearchableCombo(container, "Cloak:", out cbCloakSelect, ItemDatabase.cloaks.Select(c => c.name).ToArray(), row, 2);

            row++;
            CreateSearchableCombo(container, "Overloader:", out cbOverloaderSelect, ItemDatabase.overloaders.Select(a => a.name).ToArray(), row, 0);
            CreateSearchableCombo(container, "Expander:", out cbExpanderSelect, ItemDatabase.expanders.Select(a => a.name).ToArray(), row, 1);

            //++;
            //container.Controls.Add(sectionHeader("Augmenters"), 0, row);
            //container.SetColumnSpan(container.Controls[container.Controls.Count - 1], 3); // Span header across 3 columns

            row++;
            CreateSearchableCombo(container, "Augmenter 1:", out cbAug1Select, ItemDatabase.augmenters.Select(a => a.name).ToArray(), row, 0);
            CreateSearchableCombo(container, "Augmenter 2:", out cbAug2Select, ItemDatabase.augmenters.Select(a => a.name).ToArray(), row, 1);
            CreateSearchableCombo(container, "Augmenter 3:", out cbAug3Select, ItemDatabase.augmenters.Select(a => a.name).ToArray(), row, 2);

            row++;
            CreateSearchableCombo(container, "Augmenter 4:", out cbAug4Select, ItemDatabase.augmenters.Select(a => a.name).ToArray(), row, 0);
            

            // Build button beside Augmenter 4 in column 1
            btnBuildShip = new Button
            {
                Text = "Build Ship",
                Width = 120,
                Height = 30,
                BackColor = Color.FromArgb(50, 50, 50),
                ForeColor = Color.Lime,
                FlatStyle = FlatStyle.Flat,
                Margin = new Padding(0),
                Anchor = AnchorStyles.Right
            };
            btnBuildShip.FlatAppearance.BorderColor = Color.Lime;
            btnBuildShip.FlatAppearance.BorderSize = 1;
            btnBuildShip.Click += ManualBuildButton_Click;

            // Wrap in panel to position properly
            Panel btnPanel = new Panel
            {
                Height = 32,
                Dock = DockStyle.Fill,
                Padding = new Padding(0, 0, 0, 0)
            };
            btnPanel.Controls.Add(btnBuildShip);
            container.Controls.Add(btnPanel, 1, row); // 👉 Place it in col 1

            // Initial disable
            cbAug2Select.Enabled = false;
            cbAug3Select.Enabled = false;
            cbAug4Select.Enabled = false;

            cbShipSelect.SelectedIndexChanged += (s, e) =>
            {
                var shipName = cbShipSelect.SelectedItem?.ToString();
                var ship = ItemDatabase.ships.FirstOrDefault(sh => sh.name == shipName);
                if (ship != null)
                {
                    int slots = ship.augSlots;
                    cbAug1Select.Enabled = slots >= 1;
                    cbAug2Select.Enabled = slots >= 2;
                    cbAug3Select.Enabled = slots >= 3;
                    cbAug4Select.Enabled = slots >= 4;
                }
                else
                {
                    cbAug1Select.Enabled = cbAug2Select.Enabled = cbAug3Select.Enabled = cbAug4Select.Enabled = false;
                }
            };

            manualPanel.Controls.Add(container);
        }

        private void CreateSearchableCombo(TableLayoutPanel table, string label, out ComboBox comboBox, string[] items, int row, int col)
        {
            Panel rowPanel = new Panel { Height = 32, Dock = DockStyle.Top };

            Label lbl = new Label
            {
                Text = label,
                Width = 120,
                Location = new Point(0, 6),
                ForeColor = Color.White
            };

            comboBox = new ComboBox
            {
                Width = 180,
                Location = new Point(130, 2),
                DropDownStyle = ComboBoxStyle.DropDown,
                AutoCompleteMode = AutoCompleteMode.SuggestAppend,
                AutoCompleteSource = AutoCompleteSource.ListItems,
                BackColor = Color.FromArgb(40, 40, 40),
                ForeColor = Color.White
            };
            comboBox.Items.AddRange(items);

            rowPanel.Controls.Add(lbl);
            rowPanel.Controls.Add(comboBox);

            table.Controls.Add(rowPanel, col, row);
        }

        private void ManualBuildButton_Click(object sender, EventArgs e)
        {

            var className = cbClassSelect.SelectedItem?.ToString();
            CharacterClass? selectedClass = null;
            if (Enum.TryParse(className, out CharacterClass parsed)) selectedClass = parsed;

            string overloaderName = cbOverloaderSelect.SelectedItem?.ToString();
            string shipName = cbShipSelect.SelectedItem?.ToString();
            string weaponName = cbWeaponSelect.SelectedItem?.ToString();
            string shieldName = cbShieldSelect.SelectedItem?.ToString();
            string energyName = cbEnergySelect.SelectedItem?.ToString();
            string engineName = cbEngineSelect.SelectedItem?.ToString();
            string capacitorName = cbCapacitorSelect.SelectedItem?.ToString();
            string expanderName = cbExpanderSelect.SelectedItem?.ToString();
            string chargerName = cbChargerSelect.SelectedItem?.ToString();
            string radarName = cbRadarSelect.SelectedItem?.ToString();
            string cloakName = cbCloakSelect.SelectedItem?.ToString();
            string aug1 = cbAug1Select.SelectedItem?.ToString();
            string aug2 = cbAug2Select.SelectedItem?.ToString();
            string aug3 = cbAug3Select.SelectedItem?.ToString();
            string aug4 = cbAug4Select.SelectedItem?.ToString();

            // Lookup items
            var ship = ItemDatabase.ships.FirstOrDefault(x => x.name == shipName);
            var weapon = ItemDatabase.weapons.FirstOrDefault(x => x.name == weaponName);
            var shield = ItemDatabase.shields.FirstOrDefault(x => x.name == shieldName);
            var energy = ItemDatabase.energies.FirstOrDefault(x => x.name == energyName);
            var engine = ItemDatabase.engines.FirstOrDefault(x => x.name == engineName);
            var capacitor = ItemDatabase.capacitors.FirstOrDefault(x => x.name == capacitorName);
            var expander = ItemDatabase.expanders.FirstOrDefault(x => x.name == expanderName);
            var overloader = ItemDatabase.overloaders.FirstOrDefault(x => x.name == overloaderName);
            var charger = ItemDatabase.shieldchargers.FirstOrDefault(x => x.name == chargerName);
            var radar = ItemDatabase.radars.FirstOrDefault(x => x.name == radarName);
            var cloak = ItemDatabase.cloaks.FirstOrDefault(x => x.name == cloakName);
            var aug1Item = ItemDatabase.augmenters.FirstOrDefault(x => x.name == aug1);
            var aug2Item = ItemDatabase.augmenters.FirstOrDefault(x => x.name == aug2);
            var aug3Item = ItemDatabase.augmenters.FirstOrDefault(x => x.name == aug3);
            var aug4Item = ItemDatabase.augmenters.FirstOrDefault(x => x.name == aug4);

            if (ship == null)
            {
                MessageBox.Show("Please select a valid ship.", "Ship Planner", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Create planner
            runningPlanner = new ShipPlanner
            {
                minShipTech = (int)shipTechMin.Value,
                maxShipTech = (int)shipTechMax.Value,
                minAugTech = (int)augTechMin.Value,
                scoreValue_shield = (float)nudScoreShield.Value,
                scoreValue_shieldRegen = (float)nudScoreShieldRegen.Value,
                scoreValue_dps = (float)nudScoreDPS.Value,
                scoreValue_sustainableDps = (float)nudScoreSustainableDPS.Value,
                scoreValue_resist = (float)nudScoreResist.Value,
                scoreValue_elec = (float)nudScoreElec.Value,
                scoreValue_hostility = (float)nudScoreHostility.Value,
                scoreValue_energy = (float)nudScoreEnergy.Value,
                scoreValue_range = (float)nudScoreRange.Value,
                scoreValue_critChance = (float)nudScoreCritChance.Value,
                scoreValue_critDamage = (float)nudScoreCritDamage.Value,
                minWeaponSustainability = (float)nudMinWeaponSustainability.Value,
                minElecRegen = (float)nudMinElecRegen.Value,
                additionalElec = (float)nudAdditionalElec.Value,
                additionalDPSStat = (float)nudAdditionalDPSStat.Value
            };

            if (weapon != null)
                runningPlanner.inputWeapons.Add(weapon);

            // Create and score the build
            var build = new ShipPlanner.Build
            {
                ship = ship,
                shield = shield,
                energy = energy,
                engine = engine,
                capacitor = capacitor,
                overloader = overloader,
                expander = expander,
                charger = charger,
                radar = radar,
                cloak = cloak,
                augmenter1 = aug1Item,
                augmenter2 = aug2Item,
                augmenter3 = aug3Item,
                augmenter4 = aug4Item
            };

            build.AddWeapon(weapon);
            if (selectedClass.HasValue)
            {
                build._class = selectedClass.Value;
                // Only keep the next line if ShipPlanner has this property and it's NOT nullable:
                runningPlanner.AllowedClass = selectedClass.Value;
            }
            build.SumMultipliers(runningPlanner);
            build.CalculateStats(runningPlanner);
            build.score = build.GetBuildScore(runningPlanner);

            // Display output
            outputBox.SelectionColor = Color.Cyan;
            outputBox.AppendText("=== Manual Build ===\r\n");

            void Add(string label, string value, Color? color = null)
            {
                outputBox.SelectionColor = Color.White;
                outputBox.AppendText($"{label}: ");
                outputBox.SelectionColor = color ?? Color.Lime;
                outputBox.AppendText($"{value}\r\n");
            }
            Add("Class", className);
            Add("Ship", shipName);
            Add("Weapon", weaponName);
            Add("Shield", shieldName);
            Add("Energy", energyName);
            Add("Engine", engineName);
            Add("Capacitor", capacitorName);
            Add("Expander", expanderName);
            Add("Charger", chargerName);
            Add("Radar", radarName);
            Add("Cloak", cloakName);
            Add("Augmenter 1", aug1);
            Add("Augmenter 2", aug2);
            Add("Augmenter 3", aug3);
            Add("Augmenter 4", aug4);

            outputBox.AppendText("\r\n");
            outputBox.SelectionColor = Color.Cyan;
            outputBox.AppendText("== Calculated Stats ==\r\n");

            Color GetColor(double val, double mid = 50, double high = 100)
            {
                if (val >= high) return Color.LimeGreen;
                if (val >= mid) return Color.Yellow;
                return Color.OrangeRed;
            }

            // helper to print a group header
            void PrintHeader(string title)
            {
                outputBox.SelectionColor = Color.Cyan;
                outputBox.AppendText($"\r\n== {title} ==\r\n");
                outputBox.SelectionColor = Color.White;
            }

            // 1) Core Stats
            PrintHeader("Core Stats");
            Add("Shield", build.stats.shield.ToString("F2"), GetColor(build.stats.shield));
            Add("Shield Regen", build.stats.shieldRegen.ToString("F2"), GetColor(build.stats.shieldRegen));
            Add("Energy", build.stats.energy.ToString("F2"), GetColor(build.stats.energy));
            Add("Energy Regen", build.stats.energyRegen.ToString("F2"), GetColor(build.stats.energyRegen));

            // 2) Weapon Stats
            PrintHeader("Weapon Stats");
            float period = 1f / build.stats.firingRate;
            Add("Rate of Fire (s)", build.stats.firingRate.ToString("F2"), GetColor(build.stats.firingRate, /*mid*/0.2, /*high*/0.1));
            Add("Shots/sec", build.stats.firingCooldownDivider.ToString("F2"), Color.LightGray);
            Add("Range", build.stats.range.ToString("F2"), GetColor(build.stats.range));
            Add("Crit Chance", build.stats.critChance.ToString("P2"), GetColor(build.stats.critChance * 100, 10, 20));
            Add("Crit Damage", build.stats.critDamage.ToString("F2"), GetColor(build.stats.critDamage, 1.5, 2.5));
            Add("DPS", build.stats.dps.ToString("F2"), GetColor(build.stats.dps, 500, 1000));
            Add("Crit DPS", build.stats.critDps.ToString("F2"), GetColor(build.stats.critDps, 200, 400));
            Add("Sustainable DPS", build.stats.sustainableDps.ToString("F2"), GetColor(build.stats.sustainableDps, 400, 800));
            Add("HPS", build.stats.hps.ToString("F2"), GetColor(build.stats.hps, 50, 100));
            Add("Sustainable HPS", build.stats.sustainableHps.ToString("F2"), GetColor(build.stats.sustainableHps, 40, 80));

            // 3) Mobility Stats
            PrintHeader("Mobility Stats");
            Add("Capacity", build.stats.capacity.ToString("F2"), GetColor(build.stats.capacity));
            Add("Speed", build.stats.speed.ToString("F2"), GetColor(build.stats.speed));
            Add("Thrust", build.stats.thrust.ToString("F2"), GetColor(build.stats.thrust));
            Add("Turning", build.stats.turning.ToString("F2"), GetColor(build.stats.turning));
            Add("Weight", build.stats.weight.ToString("F2"), Color.LightGray);
            Add("Visibility", build.stats.visibility.ToString("F2"), Color.LightGray);

            // 4) Defense Stats
            PrintHeader("Defense Stats");
            Add("Resistances", build.stats.resistances.ToString("F2"), GetColor(build.stats.resistances, 30, 50));
            Add("Tracking", build.stats.tracking.ToString("F2"), GetColor(build.stats.tracking));
            Add("Radar", build.stats.radar.ToString("F2"), GetColor(build.stats.radar));
            Add("Hostility", build.stats.hostility.ToString("F2"), Color.LightGray);
            Add("Inertial Dampening", build.stats.inertialDampening.ToString("F2"), Color.LightGray);

            // 5) Transference
            PrintHeader("Transference");
            Add("Transf. Power", build.stats.transferencePower.ToString("F2"), Color.LightGray);
            Add("Transf. Efficiency", build.stats.transferenceEfficiency.ToString("F2"), Color.LightGray);

            // 6) Misc
            PrintHeader("Misc");
            Add("Additional Energy Regen", build.stats.additionalEnergyRegen.ToString("F2"), GetColor(build.stats.additionalEnergyRegen));
            Add("Passive Energy Drain", build.stats.passiveEnergyDrain.ToString("F2"), Color.LightGray);
            Add("Energy Use Multiplier", build.stats.energyUseMultiplier.ToString("F2"), Color.LightGray);
            Add("Score", build.score.ToString("F2"), Color.Gold);

            // Optionally:
            // outputBox.AppendText("\r\n");
            // outputBox.SelectionColor = Color.Cyan;
            //PrintMultiplierBreakdown(build);
        }

        private void PrintMultiplierBreakdown(ShipPlanner.Build build)
        {
            // 1) Raw (bsum) multipliers
            outputBox.SelectionColor = Color.Cyan;
            outputBox.AppendText("== Raw Multipliers from SumMultipliers ==\r\n");
            outputBox.SelectionColor = Color.White;
            foreach (var kv in build.RawMultipliers)
            {
                outputBox.AppendText($"  {kv.Key.PadRight(20)}: ");
                outputBox.SelectionColor = Color.Lime;
                outputBox.AppendText($"{kv.Value:F6}\r\n");
                outputBox.SelectionColor = Color.White;
            }
            outputBox.AppendText("\r\n");

            // 2) Breakdown
            outputBox.SelectionColor = Color.Cyan;
            outputBox.AppendText("== Breakdown by source ==\r\n");
            outputBox.SelectionColor = Color.White;

            // Gather your gear
            var gear = new ItemDatabase.ItemData[]
            {
        build.ship, build.shield, build.shield2,
        build.energy, build.energy2,
        build.engine, build.engine2,
        build.capacitor, build.capacitor2,
        build.charger, build.charger2,
        build.radar, build.cloak,
        build.expander, build.expander2,
        build.overloader, build.overloader2,
        build.augmenter1, build.augmenter2,
        build.augmenter3, build.augmenter4,
        build.augmenter5, build.augmenter6
            };

            // Helper: extract gear additive entries
            List<(string src, float add)> GetGearAdds(
                Func<ItemDatabase.Multipliers, ItemDatabase.Multipliers.Multiplier> sel)
            {
                var list = new List<(string, float)>();
                foreach (var it in gear)
                {
                    if (it == null || !it.hasAnyMultipiers) continue;
                    var m = sel(it.multipliers);
                    foreach (var a in m.additive ?? Enumerable.Empty<float>())
                        list.Add((it.name, a));
                }
                return list;
            }

            // Helper: extract ALL skill multipliers (no additive skills)
            List<(string src, float factor)> GetAllSkillMults(
                Func<ItemDatabase.Multipliers, ItemDatabase.Multipliers.Multiplier> sel)
            {
                var result = new List<(string, float)>();

                // general skills
                foreach (var sk in GeneralSkills.All)
                {
                    var m = sel(sk.Multipliers);
                    // each additive entry becomes ×(1+add)
                    foreach (var a in m.additive ?? Enumerable.Empty<float>())
                        result.Add((sk.Name, 1f + a));
                    // each explicit multiplicative entry
                    foreach (var mu in m.multiplicative ?? Enumerable.Empty<float>())
                        result.Add((sk.Name, mu));
                }

                // class skills
                if (build._class.HasValue && build.ship != null
                    && ClassData.All.TryGetValue(build._class.Value, out var cd))
                {
                    var shipType = build.ship.shipType;
                    foreach (var sk in cd.classSkills)
                    {
                        var m = sel(sk.GetMultipliers(shipType));
                        foreach (var a in m.additive ?? Enumerable.Empty<float>())
                            result.Add((sk.name, 1f + a));
                        foreach (var mu in m.multiplicative ?? Enumerable.Empty<float>())
                            result.Add((sk.name, mu));
                    }
                }

                return result;
            }

            // Printer for one stat
            void PrintStat(
                string label,
                string rawKey,
                ItemDatabase.Multipliers.Multiplier finalMult,
                Func<ItemDatabase.Multipliers, ItemDatabase.Multipliers.Multiplier> sel)
            {
                float raw = build.RawMultipliers.TryGetValue(rawKey, out var r) ? r : 0f;
                float final = finalMult.GetFinalValue();

                // header with raw vs. final
                outputBox.SelectionColor = Color.White;
                outputBox.AppendText($"{label.PadRight(30)}: ");
                outputBox.SelectionColor = Color.Lime;
                outputBox.AppendText($"{final:F6}");
                outputBox.SelectionColor = Color.Gray;
                outputBox.AppendText($"   (base {raw:F6})\r\n");
                outputBox.SelectionColor = Color.White;

                // + additive gear
                foreach (var (src, a) in GetGearAdds(sel))
                {
                    outputBox.SelectionColor = Color.Gray;
                    outputBox.AppendText($"   + {src}: +{a:F6} additive\r\n");
                }

                // × all skills
                foreach (var (src, f) in GetAllSkillMults(sel))
                {
                    outputBox.SelectionColor = Color.Gray;
                    outputBox.AppendText($"   + {src}: ×{f:F6} multiplicative\r\n");
                }

                outputBox.AppendText("\r\n");
                outputBox.SelectionColor = Color.White;
            }

            // finally, call with the matching RawMultipliers keys:
            var tm = build.totalMultipliers;

            // Core combat stats
            PrintStat("Shield Multiplier", "shield", tm.shield, m => m.shield);
            PrintStat("Energy Multiplier", "energy", tm.energy, m => m.energy);
            PrintStat("Shield Regen Multiplier", "shieldRegen", tm.shieldRegen, m => m.shieldRegen);
            PrintStat("Energy Regen Multiplier", "energyRegen", tm.energyRegen, m => m.energyRegen);
            PrintStat("Energy Use Multiplier", "energyUseMultiplier", tm.energyUseMultiplier, m => m.energyUseMultiplier);
            PrintStat("Damage Multiplier", "damage", tm.damage, m => m.damage);
            PrintStat("Range Multiplier", "range", tm.range, m => m.range);
            PrintStat("Fire Rate Divider", "firingCooldownDivider", tm.firingCooldownDivider, m => m.firingCooldownDivider);

            // Raw defensive/offensive extras
            PrintStat("Hostility Multiplier", "hostility", tm.hostility, m => m.hostility);
            PrintStat("Resistance Multiplier", "resistances", tm.resistances, m => m.resistances);
            PrintStat("Crit Chance Multiplier", "critChance", tm.critChance, m => m.critChance);
            PrintStat("Crit Damage Multiplier", "critDamage", tm.critDamage, m => m.critDamage);
            PrintStat("Speed Multiplier", "speed", tm.speed, m => m.speed);

            // Transference (if you’re using them)
            PrintStat("Transf. Power Multiplier", "transferencePower", tm.transferencePower, m => m.transferencePower);
            PrintStat("Transf. Eff. Multiplier", "transferenceEfficiency", tm.transferenceEfficiency, m => m.transferenceEfficiency);

            // Mobility & handling
            PrintStat("Projectile Velocity", "projectileVelocity", tm.projectileVelocity, m => m.projectileVelocity);
            PrintStat("Max Speed Multiplier", "maxSpeed", tm.maxSpeed, m => m.maxSpeed);
            PrintStat("Thrust Multiplier", "thrust", tm.thrust, m => m.thrust);
            PrintStat("Turning Multiplier", "turning", tm.turning, m => m.turning);
            PrintStat("Inertial Dampening", "inertialDampening", tm.inertialDampening, m => m.inertialDampening);

            // Utility & support
            PrintStat("Weight Multiplier", "weight", tm.weight, m => m.weight);
            PrintStat("Capacity Multiplier", "capacity", tm.capacity, m => m.capacity);
            PrintStat("Tracking Multiplier", "tracking", tm.tracking, m => m.tracking);
            PrintStat("Radar Multiplier", "radar", tm.radar, m => m.radar);
            PrintStat("Visibility Multiplier", "visibility", tm.visibility, m => m.visibility);

            // Special slots / other
            PrintStat("Weapon Hold Multiplier", "weaponHold", tm.weaponHold, m => m.weaponHold);
            PrintStat("Docking Speed Multiplier", "dockingSpeed", tm.dockingSpeed, m => m.dockingSpeed);
            PrintStat("Multifiring Multiplier", "multifiring", tm.multifiring, m => m.multifiring);
            PrintStat("Reflectivity Multiplier", "reflectivity", tm.reflectivity, m => m.reflectivity);
            PrintStat("Weapons Slots Multiplier", "weaponsSlots", tm.weaponsSlots, m => m.weaponsSlots);
            PrintStat("Tractor Power Multiplier", "tractorPower", tm.tractorPower, m => m.tractorPower);
            PrintStat("Tractor Range Multiplier", "tractorRange", tm.tractorRange, m => m.tractorRange);
            PrintStat("Inertial Dampening Multiplier", "inertialDampening", tm.inertialDampening, m => m.inertialDampening);
            // (If you have both ‘tratorPower’ and ‘tractorPower’ fields, include both as needed)
            PrintStat("Trator Power Multiplier", "tratorPower", tm.tratorPower, m => m.tratorPower);
        }

        private async void GenerateButton_Click(object sender, EventArgs e)
        {
            if (currentScanningState == ScanningState.Running)
            {
                runningPlanner?.Cancel();
                currentScanningState = ScanningState.Aborted;
                btnGenerate.Text = "Generate Builds";
                progressLabel.Text = "Progress: Scanning aborted.";
                return;
            }

            outputBox.Text = "Generating builds... please wait...";
            progressLabel.Text = "Progress: Starting build generation...";

            currentScanningState = ScanningState.Running;
            btnGenerate.Text = "Abort Scanning";

            // Instantiate planner with all your score & tech settings
            runningPlanner = new ShipPlanner
            {
                minShipTech = (int)shipTechMin.Value,
                maxShipTech = (int)shipTechMax.Value,
                minAugTech = (int)augTechMin.Value,
                scoreValue_shield = (float)nudScoreShield.Value,
                scoreValue_shieldRegen = (float)nudScoreShieldRegen.Value,
                scoreValue_dps = (float)nudScoreDPS.Value,
                scoreValue_sustainableDps = (float)nudScoreSustainableDPS.Value,
                scoreValue_resist = (float)nudScoreResist.Value,
                scoreValue_elec = (float)nudScoreElec.Value,
                scoreValue_hostility = (float)nudScoreHostility.Value,
                scoreValue_energy = (float)nudScoreEnergy.Value,
                scoreValue_range = (float)nudScoreRange.Value,
                scoreValue_critChance = (float)nudScoreCritChance.Value,
                scoreValue_critDamage = (float)nudScoreCritDamage.Value,
                minWeaponSustainability = (float)nudMinWeaponSustainability.Value,
                minElecRegen = (float)nudMinElecRegen.Value,
                additionalElec = (float)nudAdditionalElec.Value,
                additionalDPSStat = (float)nudAdditionalDPSStat.Value
            };

            // Read and parse the “Allowed Class” dropdown,
            // mapping names like “Shield Monkey” → enum ShieldMonkey, etc.
            var chosenClass = cbAllowedClass.SelectedItem?.ToString();
            if (!string.IsNullOrEmpty(chosenClass))
            {
                var enumName = chosenClass.Replace(" ", "");
                var cls = (CharacterClass)Enum.Parse(typeof(CharacterClass), enumName);
                runningPlanner.AllowedClass = cls;
                runningPlanner.classes = new List<CharacterClass> { cls };
            }
            else
            {
                // fallback to all classes
                runningPlanner.classes = Enum.GetValues(typeof(CharacterClass)).Cast<CharacterClass>().ToList();
            }

            // Now apply all of your tech filters:
            runningPlanner.inputWeapons = ItemDatabase.weapons
                .Where(w => w.tech >= (int)weaponTechMin.Value && w.tech <= (int)weaponTechMax.Value)
                .ToList();
            runningPlanner.ships = ItemDatabase.ships
                .Where(s => s.tech >= (int)shipTechMin.Value && s.tech <= (int)shipTechMax.Value)
                .ToList();
            runningPlanner.augmenters = ItemDatabase.augmenters
                .Where(a => a.tech >= (int)augTechMin.Value && a.tech <= (int)augTechMax.Value)
                .ToList();
            runningPlanner.shields = ItemDatabase.shields
                .Where(s => s.tech >= (int)shieldTechMin.Value && s.tech <= (int)shieldTechMax.Value)
                .ToList();
            runningPlanner.energies = ItemDatabase.energies
                .Where(e => e.tech >= (int)energyTechMin.Value && e.tech <= (int)energyTechMax.Value)
                .ToList();
            runningPlanner.engines = ItemDatabase.engines
                .Where(e => e.tech >= (int)engineTechMin.Value && e.tech <= (int)engineTechMax.Value)
                .ToList();
            runningPlanner.capacitors = ItemDatabase.capacitors
                .Where(c => c.tech >= (int)capacitorTechMin.Value && c.tech <= (int)capacitorTechMax.Value)
                .ToList();
            runningPlanner.chargers = ItemDatabase.shieldchargers
                .Where(c => c.tech >= (int)chargerTechMin.Value && c.tech <= (int)chargerTechMax.Value)
                .ToList();
            runningPlanner.overloaders = ItemDatabase.overloaders
                .Where(c => c.tech >= (int)overloaderTechMin.Value && c.tech <= (int)overloaderTechMax.Value)
                .ToList();
            runningPlanner.radars = ItemDatabase.radars
                .Where(r => r.tech >= (int)radarTechMin.Value && r.tech <= (int)radarTechMax.Value)
                .ToList();
            runningPlanner.cloaks = ItemDatabase.cloaks
                .Where(c => c.tech >= (int)cloakTechMin.Value && c.tech <= (int)cloakTechMax.Value)
                .ToList();

            // Compute expected total combinations
            long possibleBuilds = runningPlanner.GetPossibleCombinations();
            outputBox.Clear();

            // Print out item counts & combinations...
            void WriteStatLine(string label, string value, Color lcol, Color vcol)
            {
                outputBox.SelectionColor = lcol;
                outputBox.AppendText(label);
                outputBox.SelectionColor = vcol;
                outputBox.AppendText(value + "\r\n");
            }

            outputBox.SelectionColor = Color.DeepSkyBlue;
            outputBox.AppendText("Filtered Item Counts:\r\n");
            outputBox.SelectionColor = Color.Gray;
            outputBox.AppendText("---------------------\r\n");

            WriteStatLine("Weapons:     ", $"{runningPlanner.inputWeapons.Count}", Color.White, Color.Lime);
            WriteStatLine("Ships:       ", $"{runningPlanner.ships.Count}", Color.White, Color.Lime);
            WriteStatLine("Shields:     ", $"{runningPlanner.shields.Count}", Color.White, Color.Lime);
            WriteStatLine("Energies:    ", $"{runningPlanner.energies.Count}", Color.White, Color.Lime);
            WriteStatLine("Engines:     ", $"{runningPlanner.engines.Count}", Color.White, Color.Lime);
            WriteStatLine("Capacitors:  ", $"{runningPlanner.capacitors.Count}", Color.White, Color.Lime);
            WriteStatLine("Overloaders: ", $"{runningPlanner.overloaders.Count}", Color.White, Color.Lime);
            WriteStatLine("Chargers:    ", $"{runningPlanner.chargers.Count}", Color.White, Color.Lime);
            WriteStatLine("Radars:      ", $"{runningPlanner.radars.Count}", Color.White, Color.Lime);
            WriteStatLine("Cloaks:      ", $"{runningPlanner.cloaks.Count}", Color.White, Color.Lime);
            WriteStatLine("Augmenters:  ", $"{runningPlanner.augmenters.Count}", Color.White, Color.Lime);

            outputBox.AppendText("\r\n");
            WriteStatLine("Total Possible Build Combinations: ", $"{possibleBuilds:N0}", Color.Gold, Color.Yellow);

            if (possibleBuilds == 0)
            {
                outputBox.Text = "No possible builds found. Check your tech level filters.";
                progressLabel.Text = "Progress: Build generation aborted.";
                currentScanningState = ScanningState.Idle;
                btnGenerate.Text = "Generate Builds";
                return;
            }

            // Progress reporter
            var progressIndicator = new Progress<ShipPlanner.GAProgressInfo>(info =>
            {
                progressLabel.Text = $"Progress: {info.CurrentGeneration}/{info.TotalGenerations} " +
                                     $"({info.CurrentGeneration / (float)info.TotalGenerations:P1}), " +
                                     $"last imp {info.IterationsSinceLastImprovement} gens / {info.SecondsSinceLastImprovement:F1}s ago, " +
                                     $"window improvements: {info.ImprovementsInWindow}";
            });

            try
            {
                // Hook up GA parameters
                runningPlanner.GeneticPopulationSize = (int)nudPopulationSize.Value;
                runningPlanner.GeneticGenerations = (int)nudGenerations.Value;
                runningPlanner.GeneticCrossoverRate = (float)nudCrossoverRate.Value;
                runningPlanner.GeneticMutationRate = (float)nudMutationRate.Value;

                // Run it!
                var bestBuilds = await runningPlanner.GetBestBuildsGenetic(runningPlanner, 5, progressIndicator);

                if (currentScanningState == ScanningState.Aborted)
                {
                    progressLabel.Text = "Progress: Scanning aborted.";
                    return;
                }

                if (bestBuilds.Count == 0)
                {
                    outputBox.Text = "No builds found.";
                    progressLabel.Text = "Progress: No builds found.";
                }
                else
                {
                    // Save to files & display summary
                    for (int i = 0; i < bestBuilds.Count; i++)
                        bestBuilds[i].SaveToFile(runningPlanner, $"Build_{i + 1}");

                    outputBox.Clear();
                    foreach (var build in bestBuilds)
                    {
                        outputBox.SelectionColor = Color.Cyan;
                        outputBox.AppendText("=== Generated Build ===\r\n");

                        void Add(string lbl, string val, Color? col = null)
                        {
                            outputBox.SelectionColor = Color.White;
                            outputBox.AppendText($"{lbl}: ");
                            outputBox.SelectionColor = col ?? Color.Lime;
                            outputBox.AppendText($"{val}\r\n");
                        }

                        Color GetColor(double v, double mid = 50, double hi = 100)
                            => v >= hi ? Color.LimeGreen : v >= mid ? Color.Yellow : Color.OrangeRed;


                        Add("Class", build._class?.ToString());
                        Add("Ship", build.ship?.name);
                        Add("Shield", build.shield?.name);
                        if (build.itemSlots.shieldSlots >= 2 && build.shield2 != null)
                            Add("Shield 2", build.shield2.name);
                        Add("Energy", build.energy?.name);
                        if (build.itemSlots.energySlots >= 2 && build.energy2 != null)
                            Add("Energy 2", build.energy2.name);
                        Add("Engine", build.engine?.name);
                        Add("Capacitor", build.capacitor?.name);
                        if (build.itemSlots.capacitorSlots >= 2 && build.capacitor2 != null)
                            Add("Capacitor 2", build.capacitor2.name);
                        Add("Charger", build.charger?.name);
                        Add("Radar", build.radar?.name);
                        Add("Cloak", build.cloak?.name);
                        Add("Augmenters", string.Join(", ", new[] {
                    build.augmenter1?.name,
                    build.augmenter2?.name,
                    build.augmenter3?.name,
                    build.augmenter4?.name
                }.Where(n => !string.IsNullOrEmpty(n))));

                        outputBox.AppendText("\r\n");
                        outputBox.SelectionColor = Color.Cyan;
                        outputBox.AppendText("== Calculated Stats ==\r\n");

                        Add("Score", build.score.ToString("F2"), Color.Gold);
                        Add("DPS", build.stats.dps.ToString("F2"), GetColor(build.stats.dps, 500, 1000));
                        Add("Sustainable DPS", build.stats.sustainableDps.ToString("F2"), GetColor(build.stats.sustainableDps, 400, 800));
                        Add("Shield", build.stats.shield.ToString("F2"), GetColor(build.stats.shield));
                        Add("Energy", build.stats.energy.ToString("F2"), GetColor(build.stats.energy));
                        Add("Shield Regen", build.stats.shieldRegen.ToString("F2"), GetColor(build.stats.shieldRegen));
                        Add("Energy Regen", build.stats.energyRegen.ToString("F2"), GetColor(build.stats.energyRegen));
                        outputBox.AppendText("\r\n\r\n");
                    }
                    progressLabel.Text = "Progress: Build generation complete.";
                }
            }
            catch (Exception ex)
            {
                outputBox.Text = "Error: " + ex.Message;
                progressLabel.Text = "Progress: Error encountered.";
            }
            finally
            {
                currentScanningState = ScanningState.Idle;
                btnGenerate.Text = "Generate Builds";
                runningPlanner = null;
            }
        }





    }
    public class ShipPlannerPreset
    {
        public int MinShipTech { get; set; }
        public int MaxShipTech { get; set; }
        public int MinAugTech { get; set; }
        public int MaxAugTech { get; set; }
        public int MinWeaponTech { get; set; }
        public int MaxWeaponTech { get; set; }
        public int MinShieldTech { get; set; }
        public int MaxShieldTech { get; set; }
        public int MinEnergyTech { get; set; }
        public int MaxEnergyTech { get; set; }
        public int MinEngineTech { get; set; }
        public int MaxEngineTech { get; set; }
        public int MinCapacitorTech { get; set; }
        public int MaxCapacitorTech { get; set; }

        public int MinOverloaderTech { get; set; }

        public int MaxOverloaderTech { get; set; }
        public int MinChargerTech { get; set; }
        public int MaxChargerTech { get; set; }
        public int MinRadarTech { get; set; }
        public int MaxRadarTech { get; set; }
        public int MinCloakTech { get; set; }
        public int MaxCloakTech { get; set; }

        public float ScoreValue_Shield { get; set; }
        public float ScoreValue_ShieldRegen { get; set; }
        public float ScoreValue_Dps { get; set; }
        public float ScoreValue_SustainableDps { get; set; }
        public float ScoreValue_Resist { get; set; }
        public float ScoreValue_Elec { get; set; }
        public float ScoreValue_Hostility { get; set; }
        public float ScoreValue_Energy { get; set; }
        public float ScoreValue_Range { get; set; }
        public float ScoreValue_CritChance { get; set; }
        public float ScoreValue_CritDamage { get; set; }

        public float MinWeaponSustainability { get; set; }
        public float MinElecRegen { get; set; }
        public float AdditionalElec { get; set; }
        public float AdditionalDpsStat { get; set; }
    }

    public class ManualItemSelectionPreset
    {
        public string Ship { get; set; }
        public string Weapon { get; set; }
        public string Shield { get; set; }
        public string Energy { get; set; }
        public string Engine { get; set; }
        public string Capacitor { get; set; }

        public string Expander { get; set; }

        public string Overloader { get; set; }
        public string Charger { get; set; }
        public string Radar { get; set; }
        public string Cloak { get; set; }
        public string Aug1 { get; set; }
        public string Aug2 { get; set; }
        public string Aug3 { get; set; }
        public string Aug4 { get; set; }
    }
}