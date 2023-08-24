using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ssbot_6_cs {
    public partial class SingleDropdownForm: Form {
        public enum Mode { None, SetCombatAi, SetAssistRole }
        private Mode mode;
        private Mode lastMode;
        private BotInstance? targetBot;
        public SingleDropdownForm() {
            InitializeComponent();
        }
        internal void SetMode(BotInstance bot, Mode mode) {
            this.mode = mode;
            var cursorPos = Cursor.Position;
            this.Location = new Point(cursorPos.X - this.Width / 2, cursorPos.Y - this.Height / 2);

            targetBot = bot;
            if(mode == lastMode) return;
            lastMode = mode;
            comboBox1.Items.Clear();
            switch(mode) {
                case Mode.SetCombatAi:
                    label1.Text = "Set combat AI for " + bot.name + " (" + bot.playerEntity?.name + ")";
                    var aiTypes = typeof(CombatAI).Assembly.GetTypes().Where(t => t.IsSubclassOf(typeof(CombatAI)));
                    foreach(var aiType in aiTypes) {
                        comboBox1.Items.Add(aiType.Name);
                    }
                    break;
                case Mode.SetAssistRole:
                    label1.Text = "Set assist role for " + bot.name + " (" + bot.playerEntity?.name + ")";
                    // Get role types from AI_Assist
                    var roleTypes = Enum.GetValues(typeof(AI_Assist.Role));
                    foreach(var roleType in roleTypes) {
                        comboBox1.Items.Add(roleType.ToString());
                    }
                    break;
                default:
                    break;
            }
        }

        private void button1_Click(object sender, EventArgs e) {
            if(targetBot == null) {
                Program.LogError("SIngleDropdownForm: TargetBot is null");
                return;
            }
            switch(mode) {
                case Mode.SetCombatAi:
                    // Get selected AI type
                    var aiType = typeof(CombatAI).Assembly.GetTypes().Where(t => t.IsSubclassOf(typeof(CombatAI))).FirstOrDefault(t => t.Name == comboBox1.SelectedItem.ToString());
                    if(aiType == null) {
                        MessageBox.Show("Please select a combat AI type");
                        return;
                    }
                    var method = typeof(BotInstance).GetMethod("SetCombatAI");
                    var generic = method.MakeGenericMethod(aiType);
                    generic.Invoke(targetBot, null);
                    targetBot.Log("Set combat AI to " + aiType.Name);
                    break;
                case Mode.SetAssistRole:
                    // Get role from string
                    var role = (AI_Assist.Role)Enum.Parse(typeof(AI_Assist.Role), comboBox1.SelectedItem.ToString());
                    targetBot.botSettings.squadRole = role;
                    targetBot.botSettings.Save();
                    break;
                default:
                    break;
            }
            this.Hide();
        }
    }
}
