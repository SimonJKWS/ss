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
    public partial class SetCombatAiForm: Form {
        private BotInstance? targetBot;
        public SetCombatAiForm() {
            InitializeComponent();
            comboBox1.Items.Clear();
            // Use reflection to get AI types
            var aiTypes = typeof(CombatAI).Assembly.GetTypes().Where(t => t.IsSubclassOf(typeof(CombatAI)));
            foreach(var aiType in aiTypes) {
                comboBox1.Items.Add(aiType.Name);
            }
        }
        internal void SetBot(BotInstance bot) {
            targetBot = bot;
            label1.Text = "Set combat AI for " + bot.name + " (" + bot.playerEntity?.name + ")";
        }

        private void button1_Click(object sender, EventArgs e) {
            if(targetBot != null) {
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
            }
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e) {
            targetBot?.UnsetAI();
            this.Close();
        }
    }
}
