using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace ssbot_6_cs
{
    public partial class ShipPlannerForm : Form
    {
        private ComboBox classSelector;
        private NumericUpDown shipTechMin, augTechMin;
        private NumericUpDown shieldTechMin, energyTechMin, engineTechMin, capacitorTechMin, chargerTechMin, radarTechMin, cloakTechMin;
        private Button generateButton;
        private TextBox outputBox;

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
            this.Size = new Size(700, 800);

            int labelX = 20, inputX = 200, rowY = 20, spacingY = 40;

            Label lblClass = new Label() { Text = "Class:", Location = new Point(labelX, rowY), ForeColor = Color.Cyan, AutoSize = true };
            classSelector = new ComboBox() { Location = new Point(inputX, rowY - 2), Width = 180, DropDownStyle = ComboBoxStyle.DropDownList, BackColor = Color.FromArgb(40, 40, 40), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            classSelector.Items.AddRange(new[] { "Sniper", "Gunner", "Engineer", "Shield Monkey", "Fleet Commander", "Speed Demon", "Berserker", "Seer" });
            classSelector.SelectedIndex = 0;

            rowY += spacingY;
            shipTechMin = CreateTechInput("Min Ship Tech:", labelX, inputX, rowY);
            rowY += spacingY;
            augTechMin = CreateTechInput("Min Aug Tech:", labelX, inputX, rowY);
            rowY += spacingY;
            shieldTechMin = CreateTechInput("Min Shield Tech:", labelX, inputX, rowY);
            rowY += spacingY;
            energyTechMin = CreateTechInput("Min Energy Tech:", labelX, inputX, rowY);
            rowY += spacingY;
            engineTechMin = CreateTechInput("Min Engine Tech:", labelX, inputX, rowY);
            rowY += spacingY;
            capacitorTechMin = CreateTechInput("Min Capacitor Tech:", labelX, inputX, rowY);
            rowY += spacingY;
            chargerTechMin = CreateTechInput("Min Charger Tech:", labelX, inputX, rowY);
            rowY += spacingY;
            radarTechMin = CreateTechInput("Min Radar Tech:", labelX, inputX, rowY);
            rowY += spacingY;
            cloakTechMin = CreateTechInput("Min Cloak Tech:", labelX, inputX, rowY);

            rowY += spacingY;
            generateButton = new Button() { Text = "Generate Builds", Location = new Point(labelX, rowY), Width = 180, Height = 35, BackColor = Color.FromArgb(50, 50, 50), ForeColor = Color.Lime, FlatStyle = FlatStyle.Flat };
            generateButton.FlatAppearance.BorderColor = Color.Lime;
            generateButton.FlatAppearance.BorderSize = 1;
            generateButton.Click += GenerateButton_Click;

            outputBox = new TextBox() { Multiline = true, ScrollBars = ScrollBars.Both, Location = new Point(20, rowY + 50), Width = 640, Height = 500, ReadOnly = true, Font = new Font("Consolas", 10, FontStyle.Bold), BackColor = Color.FromArgb(10, 10, 10), ForeColor = Color.Lime };

            this.Controls.Add(lblClass);
            this.Controls.Add(classSelector);
            this.Controls.Add(generateButton);
            this.Controls.Add(outputBox);
        }

        private NumericUpDown CreateTechInput(string label, int labelX, int inputX, int y)
        {
            Label lbl = new Label() { Text = label, Location = new Point(labelX, y), ForeColor = Color.Cyan, AutoSize = true };
            NumericUpDown nud = new NumericUpDown() { Minimum = 0, Maximum = 23, Location = new Point(inputX, y - 2), Width = 60, BackColor = Color.FromArgb(40, 40, 40), ForeColor = Color.White };
            this.Controls.Add(lbl);
            this.Controls.Add(nud);
            return nud;
        }

        private async void GenerateButton_Click(object sender, EventArgs e)
        {
            outputBox.Text = "Generating builds... please wait...";

            ShipPlanner planner = new ShipPlanner
            {
                minShipTech = (int)shipTechMin.Value,
                maxShipTech = 23,
                minAugTech = (int)augTechMin.Value,
                scoreValue_shield = 1,
                scoreValue_dps = 0.5f,
                scoreValue_sustainableDps = 1.25f,
                scoreValue_energy = 1,
                scoreValue_shieldRegen = 1,
                scoreValue_hostility = -0.5f,
                minWeaponSustainability = 30f
            };

            // Filter
            planner.inputWeapons = ItemDatabase.weapons.Where(w => w.tech >= planner.minShipTech && w.tech <= planner.maxShipTech).ToList();
            planner.shields = ItemDatabase.shields.Where(s => s.tech >= (int)shieldTechMin.Value).ToList();
            planner.energies = ItemDatabase.energies.Where(s => s.tech >= (int)energyTechMin.Value).ToList();
            planner.engines = ItemDatabase.engines.Where(s => s.tech >= (int)engineTechMin.Value).ToList();
            planner.capacitors = ItemDatabase.capacitors.Where(s => s.tech >= (int)capacitorTechMin.Value).ToList();
            planner.chargers = ItemDatabase.shieldchargers.Where(s => s.tech >= (int)chargerTechMin.Value).ToList();
            planner.radars = ItemDatabase.radars.Where(s => s.tech >= (int)radarTechMin.Value).ToList();
            planner.cloaks = ItemDatabase.cloaks.Where(s => s.tech >= (int)cloakTechMin.Value).ToList();
            planner.augmenters = ItemDatabase.augmenters.Where(s => s.tech >= planner.minAugTech && s.tech <= planner.maxShipTech).ToList();
            planner.ships = ItemDatabase.ships.Where(s => s.tech >= planner.minShipTech && s.tech <= planner.maxShipTech).ToList();

            planner.UpdateViableItems();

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
                return;
            }

            var task = planner.GetBestBuildsGenetic(planner, 5);
            while (!task.IsCompleted)
            {
                await Task.Delay(1000);
                outputBox.Text = $"Calculating... {planner.GetProgressString()}";
                Application.DoEvents(); // keep UI responsive
            }

            if (task.IsFaulted)
            {
                Exception ex = task.Exception?.InnerException ?? task.Exception;
                outputBox.Text = "Error: " + ex.Message;
                return;
            }

            var bestBuilds = task.Result;
            if (bestBuilds.Count == 0)
            {
                outputBox.Text = "No builds found.";
                return;
            }

            // Save each build to a file
            for (int i = 0; i < bestBuilds.Count; i++)
            {
                bestBuilds[i].SaveToFile(planner, $"Build_{i + 1}");
            }

            outputBox.Text = string.Join("\r\n\r\n", bestBuilds.Select(b => FormatBuild(b)));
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