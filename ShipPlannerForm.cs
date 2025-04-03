using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace ssbot_6_cs
{
    public partial class ShipPlannerForm : Form
    {
        // Tech range controls for each item type.
        private NumericUpDown shipTechMin, shipTechMax, augTechMin, augTechMax;
        private NumericUpDown shieldTechMin, shieldTechMax, energyTechMin, energyTechMax;
        private NumericUpDown engineTechMin, engineTechMax, capacitorTechMin, capacitorTechMax;
        private NumericUpDown chargerTechMin, chargerTechMax, radarTechMin, radarTechMax;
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

        private Button generateButton;
        private TextBox outputBox;
        private Label progressLabel;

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
            this.BackColor = Color.FromArgb(25, 25, 25);
            this.ForeColor = Color.White;
            this.Font = new Font("Segoe UI", 10);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Size = new Size(800, 1200);

            // Define margins and column positions.
            int leftMargin = 20;      // left column margin for tech range stuff
            int leftWidth = 350;      // approximate width for left column
            int rightColumnX = leftMargin + leftWidth + 20;  // right column starts 20px after left column
            int rowY = 20;            // starting vertical position for left column
            int spacingY = 40;        // vertical spacing between rows

            // ----------------------------
            // LEFT COLUMN: Tech Range Inputs
            // ----------------------------

            // Allowed Classes at the top.
            Label lblAllowedClasses = new Label()
            {
                Text = "Allowed Classes:",
                Location = new Point(leftMargin, rowY),
                ForeColor = Color.Cyan,
                AutoSize = true
            };

            // Create a CheckedListBox for allowed classes.
            CheckedListBox allowedClassesList = new CheckedListBox()
            {
                Location = new Point(leftMargin + 180, rowY - 2), // adjust to right of label
                Width = 150,
                Height = 100,
                BackColor = Color.FromArgb(40, 40, 40),
                ForeColor = Color.White
            };

            string[] classes = new[] { "Sniper", "Gunner", "Engineer", "Shield Monkey", "Fleet Commander", "Speed Demon", "Berserker", "Seer" };
            allowedClassesList.Items.AddRange(classes);
            for (int i = 0; i < allowedClassesList.Items.Count; i++)
            {
                allowedClassesList.SetItemChecked(i, true);
            }

            this.Controls.Add(lblAllowedClasses);
            this.Controls.Add(allowedClassesList);
            rowY += spacingY + 80; // leave space for allowed classes

            // Header for Tech Range Table.
            Label lblItemTypeHeader = new Label()
            {
                Text = "Item Type",
                Location = new Point(leftMargin, rowY),
                ForeColor = Color.Cyan,
                AutoSize = true
            };
            Label lblMinHeader = new Label()
            {
                Text = "Minimum",
                Location = new Point(leftMargin + 180, rowY),
                ForeColor = Color.Cyan,
                AutoSize = true
            };
            Label lblMaxHeader = new Label()
            {
                Text = "Maximum",
                Location = new Point(leftMargin + 280, rowY),
                ForeColor = Color.Cyan,
                AutoSize = true
            };
            this.Controls.Add(lblItemTypeHeader);
            this.Controls.Add(lblMinHeader);
            this.Controls.Add(lblMaxHeader);
            rowY += spacingY;

            // Create tech range rows for each item type on left column.
            CreateTechRangeRow("Ship Tech:", ref rowY, out shipTechMin, out shipTechMax, leftMargin);
            CreateTechRangeRow("Weapon Tech:", ref rowY, out weaponTechMin, out weaponTechMax, leftMargin);
            CreateTechRangeRow("Aug Tech:", ref rowY, out augTechMin, out augTechMax, leftMargin);
            CreateTechRangeRow("Shield Tech:", ref rowY, out shieldTechMin, out shieldTechMax, leftMargin);
            CreateTechRangeRow("Energy Tech:", ref rowY, out energyTechMin, out energyTechMax, leftMargin);
            CreateTechRangeRow("Engine Tech:", ref rowY, out engineTechMin, out engineTechMax, leftMargin);
            CreateTechRangeRow("Capacitor Tech:", ref rowY, out capacitorTechMin, out capacitorTechMax, leftMargin);
            CreateTechRangeRow("Charger Tech:", ref rowY, out chargerTechMin, out chargerTechMax, leftMargin);
            CreateTechRangeRow("Radar Tech:", ref rowY, out radarTechMin, out radarTechMax, leftMargin);
            CreateTechRangeRow("Cloak Tech:", ref rowY, out cloakTechMin, out cloakTechMax, leftMargin);

            // ----------------------------
            // NEW: LEFT COLUMN: Score Settings Panel
            // ----------------------------
            GroupBox scoreGroupBox = new GroupBox()
            {
                Text = "Build Score Settings",
                ForeColor = Color.Cyan,
                Location = new Point(leftMargin, rowY),
                Size = new Size(320, 500)
            };
            int scoreRowY = 25;
            int scoreSpacingY = 30;
            int scoreLabelX = 10;
            int scoreControlX = 150;

            // For each score parameter, create a label and a NumericUpDown.
            Label lblScoreShield = new Label() { Text = "Score Shield:", Location = new Point(scoreLabelX, scoreRowY), AutoSize = true, ForeColor = Color.Cyan };
            nudScoreShield = new NumericUpDown() { Minimum = -10, Maximum = 10, DecimalPlaces = 2, Increment = 0.1M, Value = 0, Location = new Point(scoreControlX, scoreRowY - 3), Width = 60, BackColor = Color.FromArgb(40, 40, 40), ForeColor = Color.White };
            scoreGroupBox.Controls.Add(lblScoreShield);
            scoreGroupBox.Controls.Add(nudScoreShield);
            scoreRowY += scoreSpacingY;

            Label lblScoreShieldRegen = new Label() { Text = "Score Shield Regen:", Location = new Point(scoreLabelX, scoreRowY), AutoSize = true, ForeColor = Color.Cyan };
            nudScoreShieldRegen = new NumericUpDown() { Minimum = -10, Maximum = 10, DecimalPlaces = 2, Increment = 0.1M, Value = 0, Location = new Point(scoreControlX, scoreRowY - 3), Width = 60, BackColor = Color.FromArgb(40, 40, 40), ForeColor = Color.White };
            scoreGroupBox.Controls.Add(lblScoreShieldRegen);
            scoreGroupBox.Controls.Add(nudScoreShieldRegen);
            scoreRowY += scoreSpacingY;

            Label lblScoreDPS = new Label() { Text = "Score DPS:", Location = new Point(scoreLabelX, scoreRowY), AutoSize = true, ForeColor = Color.Cyan };
            nudScoreDPS = new NumericUpDown() { Minimum = -10, Maximum = 10, DecimalPlaces = 2, Increment = 0.1M, Value = 0, Location = new Point(scoreControlX, scoreRowY - 3), Width = 60, BackColor = Color.FromArgb(40, 40, 40), ForeColor = Color.White };
            scoreGroupBox.Controls.Add(lblScoreDPS);
            scoreGroupBox.Controls.Add(nudScoreDPS);
            scoreRowY += scoreSpacingY;

            Label lblScoreSustDPS = new Label() { Text = "Score Sust DPS:", Location = new Point(scoreLabelX, scoreRowY), AutoSize = true, ForeColor = Color.Cyan };
            nudScoreSustainableDPS = new NumericUpDown() { Minimum = -10, Maximum = 10, DecimalPlaces = 2, Increment = 0.1M, Value = 0, Location = new Point(scoreControlX, scoreRowY - 3), Width = 60, BackColor = Color.FromArgb(40, 40, 40), ForeColor = Color.White };
            scoreGroupBox.Controls.Add(lblScoreSustDPS);
            scoreGroupBox.Controls.Add(nudScoreSustainableDPS);
            scoreRowY += scoreSpacingY;

            Label lblScoreResist = new Label() { Text = "Score Resist:", Location = new Point(scoreLabelX, scoreRowY), AutoSize = true, ForeColor = Color.Cyan };
            nudScoreResist = new NumericUpDown() { Minimum = -10, Maximum = 10, DecimalPlaces = 2, Increment = 0.1M, Value = 0, Location = new Point(scoreControlX, scoreRowY - 3), Width = 60, BackColor = Color.FromArgb(40, 40, 40), ForeColor = Color.White };
            scoreGroupBox.Controls.Add(lblScoreResist);
            scoreGroupBox.Controls.Add(nudScoreResist);
            scoreRowY += scoreSpacingY;

            Label lblScoreElec = new Label() { Text = "Score Energy Regen:", Location = new Point(scoreLabelX, scoreRowY), AutoSize = true, ForeColor = Color.Cyan };
            nudScoreElec = new NumericUpDown() { Minimum = -10, Maximum = 10, DecimalPlaces = 2, Increment = 0.1M, Value = 0, Location = new Point(scoreControlX, scoreRowY - 3), Width = 60, BackColor = Color.FromArgb(40, 40, 40), ForeColor = Color.White };
            scoreGroupBox.Controls.Add(lblScoreElec);
            scoreGroupBox.Controls.Add(nudScoreElec);
            scoreRowY += scoreSpacingY;

            Label lblScoreHostility = new Label() { Text = "Score Hostility:", Location = new Point(scoreLabelX, scoreRowY), AutoSize = true, ForeColor = Color.Cyan };
            nudScoreHostility = new NumericUpDown() { Minimum = -10, Maximum = 10, DecimalPlaces = 2, Increment = 0.1M, Value = 0, Location = new Point(scoreControlX, scoreRowY - 3), Width = 60, BackColor = Color.FromArgb(40, 40, 40), ForeColor = Color.White };
            scoreGroupBox.Controls.Add(lblScoreHostility);
            scoreGroupBox.Controls.Add(nudScoreHostility);
            scoreRowY += scoreSpacingY;

            Label lblScoreEnergy = new Label() { Text = "Score Energy:", Location = new Point(scoreLabelX, scoreRowY), AutoSize = true, ForeColor = Color.Cyan };
            nudScoreEnergy = new NumericUpDown() { Minimum = -10, Maximum = 10, DecimalPlaces = 2, Increment = 0.1M, Value = 0, Location = new Point(scoreControlX, scoreRowY - 3), Width = 60, BackColor = Color.FromArgb(40, 40, 40), ForeColor = Color.White };
            scoreGroupBox.Controls.Add(lblScoreEnergy);
            scoreGroupBox.Controls.Add(nudScoreEnergy);
            scoreRowY += scoreSpacingY;

            Label lblScoreRange = new Label() { Text = "Score Range:", Location = new Point(scoreLabelX, scoreRowY), AutoSize = true, ForeColor = Color.Cyan };
            nudScoreRange = new NumericUpDown() { Minimum = -10, Maximum = 10, DecimalPlaces = 2, Increment = 0.1M, Value = 0, Location = new Point(scoreControlX, scoreRowY - 3), Width = 60, BackColor = Color.FromArgb(40, 40, 40), ForeColor = Color.White };
            scoreGroupBox.Controls.Add(lblScoreRange);
            scoreGroupBox.Controls.Add(nudScoreRange);
            scoreRowY += scoreSpacingY;

            Label lblScoreCritChance = new Label() { Text = "Score Crit Chance:", Location = new Point(scoreLabelX, scoreRowY), AutoSize = true, ForeColor = Color.Cyan };
            nudScoreCritChance = new NumericUpDown() { Minimum = -10, Maximum = 10, DecimalPlaces = 2, Increment = 0.1M, Value = 0, Location = new Point(scoreControlX, scoreRowY - 3), Width = 60, BackColor = Color.FromArgb(40, 40, 40), ForeColor = Color.White };
            scoreGroupBox.Controls.Add(lblScoreCritChance);
            scoreGroupBox.Controls.Add(nudScoreCritChance);
            scoreRowY += scoreSpacingY;

            Label lblScoreCritDamage = new Label() { Text = "Score Crit Damage:", Location = new Point(scoreLabelX, scoreRowY), AutoSize = true, ForeColor = Color.Cyan };
            nudScoreCritDamage = new NumericUpDown() { Minimum = -10, Maximum = 10, DecimalPlaces = 2, Increment = 0.1M, Value = 0, Location = new Point(scoreControlX, scoreRowY - 3), Width = 60, BackColor = Color.FromArgb(40, 40, 40), ForeColor = Color.White };
            scoreGroupBox.Controls.Add(lblScoreCritDamage);
            scoreGroupBox.Controls.Add(nudScoreCritDamage);
            scoreRowY += scoreSpacingY;

            // Additional build parameters.
            Label lblMinWeaponSustainability = new Label() { Text = "Min Weapon Sustain:", Location = new Point(scoreLabelX, scoreRowY), AutoSize = true, ForeColor = Color.Cyan };
            nudMinWeaponSustainability = new NumericUpDown() { Minimum = 0, Maximum = 300, DecimalPlaces = 1, Increment = 0.5M, Value = 30, Location = new Point(scoreControlX, scoreRowY - 3), Width = 60, BackColor = Color.FromArgb(40, 40, 40), ForeColor = Color.White };
            scoreGroupBox.Controls.Add(lblMinWeaponSustainability);
            scoreGroupBox.Controls.Add(nudMinWeaponSustainability);
            scoreRowY += scoreSpacingY;

            Label lblMinElecRegen = new Label() { Text = "Min Elec Regen:", Location = new Point(scoreLabelX, scoreRowY), AutoSize = true, ForeColor = Color.Cyan };
            nudMinElecRegen = new NumericUpDown() { Minimum = 0, Maximum = 100, DecimalPlaces = 1, Increment = 0.5M, Value = 1, Location = new Point(scoreControlX, scoreRowY - 3), Width = 60, BackColor = Color.FromArgb(40, 40, 40), ForeColor = Color.White };
            scoreGroupBox.Controls.Add(lblMinElecRegen);
            scoreGroupBox.Controls.Add(nudMinElecRegen);
            scoreRowY += scoreSpacingY;

            Label lblAdditionalElec = new Label() { Text = "Additional Elec:", Location = new Point(scoreLabelX, scoreRowY), AutoSize = true, ForeColor = Color.Cyan };
            nudAdditionalElec = new NumericUpDown() { Minimum = -100, Maximum = 100, DecimalPlaces = 1, Increment = 0.5M, Value = 0, Location = new Point(scoreControlX, scoreRowY - 3), Width = 60, BackColor = Color.FromArgb(40, 40, 40), ForeColor = Color.White };
            scoreGroupBox.Controls.Add(lblAdditionalElec);
            scoreGroupBox.Controls.Add(nudAdditionalElec);
            scoreRowY += scoreSpacingY;

            Label lblAdditionalDPS = new Label() { Text = "Additional DPS:", Location = new Point(scoreLabelX, scoreRowY), AutoSize = true, ForeColor = Color.Cyan };
            nudAdditionalDPSStat = new NumericUpDown() { Minimum = -100, Maximum = 100, DecimalPlaces = 1, Increment = 0.5M, Value = 0, Location = new Point(scoreControlX, scoreRowY - 3), Width = 60, BackColor = Color.FromArgb(40, 40, 40), ForeColor = Color.White };
            scoreGroupBox.Controls.Add(lblAdditionalDPS);
            scoreGroupBox.Controls.Add(nudAdditionalDPSStat);
            scoreRowY += scoreSpacingY;

            this.Controls.Add(scoreGroupBox);
            rowY += scoreGroupBox.Height + 20; // update left column rowY after the score panel

            // ----------------------------
            // RIGHT COLUMN: Console/Control Area
            // ----------------------------
            int rightY = 20; // start at top of right column

            generateButton = new Button()
            {
                Text = "Generate Builds",
                Location = new Point(rightColumnX, rightY),
                Width = 150,
                Height = 35,
                BackColor = Color.FromArgb(50, 50, 50),
                ForeColor = Color.Lime,
                FlatStyle = FlatStyle.Flat
            };
            generateButton.FlatAppearance.BorderColor = Color.Lime;
            generateButton.FlatAppearance.BorderSize = 1;
            generateButton.Click += GenerateButton_Click;
            this.Controls.Add(generateButton);

            rightY += 50;
            progressLabel = new Label()
            {
                Text = "Progress: Idle",
                Location = new Point(rightColumnX, rightY),
                ForeColor = Color.Yellow,
                AutoSize = true
            };
            this.Controls.Add(progressLabel);

            rightY += 40;
            outputBox = new TextBox()
            {
                Multiline = true,
                ScrollBars = ScrollBars.Both,
                Location = new Point(rightColumnX, rightY),
                Width = 250,
                Height = 600,
                ReadOnly = true,
                Font = new Font("Consolas", 10, FontStyle.Bold),
                BackColor = Color.FromArgb(10, 10, 10),
                ForeColor = Color.Lime
            };
            this.Controls.Add(outputBox);
        }

        // Updated CreateTechRangeRow helper that accepts a left margin to position controls in the left column.
        private void CreateTechRangeRow(string itemLabel, ref int rowY, out NumericUpDown minControl, out NumericUpDown maxControl, int leftMargin)
        {
            int labelX = leftMargin;
            int minInputX = leftMargin + 180; // adjust relative to left margin
            int maxInputX = leftMargin + 280;
            int spacingY = 40;

            Label lbl = new Label()
            {
                Text = itemLabel,
                Location = new Point(labelX, rowY),
                ForeColor = Color.Cyan,
                AutoSize = true
            };
            this.Controls.Add(lbl);

            minControl = new NumericUpDown()
            {
                Minimum = 0,
                Maximum = 99,
                Value = 20,
                Location = new Point(minInputX, rowY - 2),
                Width = 60,
                BackColor = Color.FromArgb(40, 40, 40),
                ForeColor = Color.White
            };
            this.Controls.Add(minControl);

            maxControl = new NumericUpDown()
            {
                Minimum = 0,
                Maximum = 99,
                Value = 99,
                Location = new Point(maxInputX, rowY - 2),
                Width = 60,
                BackColor = Color.FromArgb(40, 40, 40),
                ForeColor = Color.White
            };
            this.Controls.Add(maxControl);
            rowY += spacingY;
        }


        private async void GenerateButton_Click(object sender, EventArgs e)
        {
            // If scanning is running, user wants to abort.
            if (currentScanningState == ScanningState.Running)
            {
                // Signal cancellation and update state.
                currentScanningState = ScanningState.Aborted;
                cts.Cancel();
                generateButton.Text = "Resume Scanning";
                progressLabel.Text = "Progress: Scanning aborted.";
                return;
            }
            // If scanning is aborted (or idle), then start a new scanning process.
            if (currentScanningState == ScanningState.Aborted || currentScanningState == ScanningState.Idle)
            {
                // Create a new cancellation token source and update state.
                cts = new CancellationTokenSource();
                currentScanningState = ScanningState.Running;
                generateButton.Text = "Abort Scanning";
            }

            outputBox.Text = "Generating builds... please wait...";
            progressLabel.Text = "Progress: Starting build generation...";

            // Create and initialize the planner using UI values.
            // (Note: these fields come from the ShipPlanner SETUP region.)
            ShipPlanner planner = new ShipPlanner
            {
                minShipTech = (int)shipTechMin.Value,
                maxShipTech = (int)shipTechMax.Value,
                minAugTech = (int)augTechMin.Value,
                // Score settings:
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

            // Filter items using the tech ranges from the UI for every category.
            // (For items other than ships and augmenters, we're now using the corresponding UI controls.)
            planner.inputWeapons = ItemDatabase.weapons.Where(w => w.tech >= (int)weaponTechMin.Value && w.tech <= (int)weaponTechMax.Value).ToList();
            planner.ships = ItemDatabase.ships.Where(s => s.tech >= (int)shipTechMin.Value && s.tech <= (int)shipTechMax.Value).ToList();
            planner.augmenters = ItemDatabase.augmenters.Where(s => s.tech >= (int)augTechMin.Value && s.tech <= (int)augTechMax.Value).ToList();
            planner.shields = ItemDatabase.shields.Where(s => s.tech >= (int)shieldTechMin.Value && s.tech <= (int)shieldTechMax.Value).ToList();
            planner.energies = ItemDatabase.energies.Where(s => s.tech >= (int)energyTechMin.Value && s.tech <= (int)energyTechMax.Value).ToList();
            planner.engines = ItemDatabase.engines.Where(s => s.tech >= (int)engineTechMin.Value && s.tech <= (int)engineTechMax.Value).ToList();
            planner.capacitors = ItemDatabase.capacitors.Where(s => s.tech >= (int)capacitorTechMin.Value && s.tech <= (int)capacitorTechMax.Value).ToList();
            planner.chargers = ItemDatabase.shieldchargers.Where(s => s.tech >= (int)chargerTechMin.Value && s.tech <= (int)chargerTechMax.Value).ToList();
            planner.radars = ItemDatabase.radars.Where(s => s.tech >= (int)radarTechMin.Value && s.tech <= (int)radarTechMax.Value).ToList();
            planner.cloaks = ItemDatabase.cloaks.Where(s => s.tech >= (int)cloakTechMin.Value && s.tech <= (int)cloakTechMax.Value).ToList();

            // (If you need to update the planner's internal filtering via UpdateViableItems,
            // you might remove that call here since you already filtered using the UI values.)
            // planner.UpdateViableItems();

            var summary = $@"
Filtered Item Counts:
---------------------
Weapons:     {planner.inputWeapons.Count}
Ships:       {planner.ships.Count}
Shields:     {planner.shields.Count}
Energies:    {planner.energies.Count}
Engines:     {planner.engines.Count}
Capacitors:  {planner.capacitors.Count}
Chargers:    {planner.chargers.Count}
Radars:      {planner.radars.Count}
Cloaks:      {planner.cloaks.Count}
Augmenters:  {planner.augmenters.Count}
";
            outputBox.Text = summary;

            long possibleBuilds = planner.GetPossibleCombinations();
            if (possibleBuilds == 0)
            {
                outputBox.Text = "No possible builds found. Check your tech level filters.";
                progressLabel.Text = "Progress: Build generation aborted.";
                currentScanningState = ScanningState.Idle;
                generateButton.Text = "Generate Builds";
                return;
            }

            // Start the genetic algorithm scanning process, passing the cancellation token.
            var progressIndicator = new Progress<int>(gen =>
            {
                // Since you set Generations = 1000, update the label accordingly.
                progressLabel.Text = $"Progress: {gen}/1000 ({(gen / 1000f) * 100:F1}%)";
            });

            // Start the genetic algorithm scan with progress reporting.
            var task = planner.GetBestBuildsGenetic(5, cts.Token, progressIndicator);

            while (!task.IsCompleted)
            {
                await Task.Delay(1000);
                if (cts.Token.IsCancellationRequested)
                    break;
                progressLabel.Text = $"Progress: {planner.GetProgressString()}";
                Application.DoEvents(); // keep UI responsive
            }

            if (cts.Token.IsCancellationRequested)
            {
                progressLabel.Text = "Progress: Scanning aborted.";
                // Remain in Aborted state so user can resume.
                return;
            }

            // Scanning completed normally; reset state.
            currentScanningState = ScanningState.Idle;
            generateButton.Text = "Generate Builds";

            if (task.IsFaulted)
            {
                Exception ex = task.Exception?.InnerException ?? task.Exception;
                outputBox.Text = "Error: " + ex.Message;
                progressLabel.Text = "Progress: Error encountered.";
                return;
            }

            var bestBuilds = task.Result;
            if (bestBuilds.Count == 0)
            {
                outputBox.Text = "No builds found.";
                progressLabel.Text = "Progress: No builds found.";
                return;
            }

            // Save each build to a file.
            for (int i = 0; i < bestBuilds.Count; i++)
            {
                bestBuilds[i].SaveToFile(planner, $"Build_{i + 1}");
            }

            outputBox.Text = string.Join("\r\n\r\n", bestBuilds.Select(b => FormatBuild(b)));
            progressLabel.Text = "Progress: Build generation complete.";
        }

        private string FormatBuild(ShipPlanner.Build build)
        {
            return
            $@"Ship: {build.ship?.name}
Shield: {build.shield?.name}
Energy: {build.energy?.name}
Engine: {build.engine?.name}
Capacitor: {build.capacitor?.name}
Charger: {build.charger?.name}
Radar: {build.radar?.name}
Cloak: {build.cloak?.name}
Augmenters: {string.Join(", ", new[] {
    build.augmenter1?.name,
    build.augmenter2?.name,
    build.augmenter3?.name,
    build.augmenter4?.name
}.Where(a => !string.IsNullOrEmpty(a)))}

Score: {build.score:F2}
DPS: {build.stats.dps:F2}
Sustainable DPS: {build.stats.sustainableDps:F2}
Shield: {build.stats.shield:F2}
Energy: {build.stats.energy:F2}
Shield Regen: {build.stats.shieldRegen:F2}
Energy Regen: {build.stats.energyRegen:F2}";
        }
    }
}
