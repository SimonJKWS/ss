using System;
using System.Drawing;
using System.Windows.Forms;

namespace ssbot_6_cs
{
    public partial class CommandPanelForm : Form
    {
        public CommandPanelForm()
        {
            InitializeComponent();
            CreateCommandButtons();
        }

        private void CreateCommandButtons()
        {
            // Clear only the dynamic commands panel.
            this.pnlDynamicCommands.Controls.Clear();

            // Layout parameters for dynamic command buttons.
            int buttonWidth = 260;
            int buttonHeight = 30;
            int spacing = 10;
            int startX = 10;
            int startY = 10;

            // For F1 through F12.
            for (int i = 1; i <= 12; i++)
            {
                Keys key = (Keys)Enum.Parse(typeof(Keys), "F" + i.ToString());

                Button btn = new Button();
                btn.Size = new Size(buttonWidth, buttonHeight);
                btn.Location = new Point(startX, startY + (i - 1) * (buttonHeight + spacing));
                // Set button text using command description from CommandRegistry.CommandEntries.
                string description = GetCommandDescription(key);
                btn.Text = $"{key} - {description}";
                btn.ForeColor = Color.DarkBlue;
                btn.UseVisualStyleBackColor = true;

                // Wire up the click event to call ExecuteCommand with the key.
                btn.Click += (s, e) =>
                {
                    CommandRegistry.ExecuteCommand(key);
                };

                this.pnlDynamicCommands.Controls.Add(btn);
            }
        }

        private string GetCommandDescription(Keys key)
        {
            foreach (var entry in CommandRegistry.CommandEntries)
            {
                if (entry.Key == key)
                    return entry.Description;
            }
            return "";
        }

        private void btnToggleFCAmplifier_Click(object sender, EventArgs e)
        {
            CombatAI_SquadFC.FieldAmplifierEnabled = !CombatAI_SquadFC.FieldAmplifierEnabled;
            btnToggleFCAmplifier.Text = CombatAI_SquadFC.FieldAmplifierEnabled ? "FC Amplifier: ON" : "FC Amplifier: OFF";
        }

        private void btnLayDrones_Click(object sender, EventArgs e)
        {
            CommandRegistry.CommandLayHealerDrones();
        }

        private void btnScoopOwnedDrones_Click(object sender, EventArgs e)
        {
            CommandRegistry.CommandScoopOwnedDrones();
        }

        private void btnEnableTravelAura_Click(object sender, EventArgs e)
        {
            // flip the travel-aura flag for both roles
            var newState = !CombatAI_Gunner.TravelAuraEnabled;
            CombatAI_Gunner.TravelAuraEnabled = newState;
            CombatAI_SquadFC.TravelAuraEnabled = newState;

            btnEnableTravelAura.Text = newState ? "Travel Aura: ON" : "Travel Aura: OFF";
            btnEnableTravelAura.BackColor = newState ? Color.DarkGreen : Color.FromArgb(80, 80, 80);
        }

        private void btnCombatAuras_Click(object sender, EventArgs e)
        {
            var newState = !CombatAI_Gunner.CombatAurasEnabled;
            CombatAI_Gunner.CombatAurasEnabled = newState;
            CombatAI_SquadFC.CombatAurasEnabled = newState;

            btnCombatAuras.Text = newState ? "Combat Auras: ON" : "Combat Auras: OFF";
            btnCombatAuras.BackColor = newState ? Color.DarkGreen : Color.FromArgb(80, 80, 80);
        }
    }
}
