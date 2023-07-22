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
    public partial class SetAiForm: Form {
        private BotInstance? targetBot;
        public SetAiForm() {
            InitializeComponent();
            comboBox1.Items.Clear();
            // Use reflection to get AI types
            var aiTypes = typeof(AI).Assembly.GetTypes().Where(t => t.IsSubclassOf(typeof(AI)));
            foreach(var aiType in aiTypes) {
                comboBox1.Items.Add(aiType.Name);
            }
        }

        internal void SetBot(BotInstance bot) {
            targetBot = bot;
            label1.Text = "Set AI for " + bot.name + " (" + bot.playerEntity?.name + ")";
        }

        private void button1_Click(object sender, EventArgs e) {
            if(targetBot != null) {
                // Get selected AI type
                var aiType = typeof(AI).Assembly.GetTypes().Where(t => t.IsSubclassOf(typeof(AI))).FirstOrDefault(t => t.Name == comboBox1.SelectedItem.ToString());
                if(aiType == null) {
                    MessageBox.Show("Please select an AI type");
                    return;
                }
                var method = typeof(BotInstance).GetMethod("SetAI");
                var generic = method.MakeGenericMethod(aiType);
                generic.Invoke(targetBot, new object[] { false });
                targetBot.Log("Set AI to " + aiType.Name);
            }
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e) {
            targetBot?.UnsetAI();
            this.Hide();
        }

        private void SetAiForm_Load(object sender, EventArgs e) {

        }
    }
}
