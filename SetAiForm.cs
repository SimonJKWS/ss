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
        private bool forAll;
        public SetAiForm() {
            InitializeComponent();
            comboBox1.Items.Clear();
            // Use reflection to get AI types
            var aiTypes = typeof(AI).Assembly.GetTypes().Where(t => t.IsSubclassOf(typeof(AI)));
            comboBox1.Items.Add("None");
            foreach(var aiType in aiTypes) {
                comboBox1.Items.Add(aiType.Name);
            }
            var aiTypes2 = typeof(CombatAI).Assembly.GetTypes().Where(t => t.IsSubclassOf(typeof(CombatAI)));
            foreach(var aiType in aiTypes2) {
                comboBox2.Items.Add(aiType.Name);
            }
        }

        internal void SetBot(BotInstance bot) {
            targetBot = bot;
            forAll = false;
            label1.Text = "Set AI for " + bot.name + " (" + bot.playerEntity?.name + ")";
        }
        internal void SetForAll() {
            targetBot = null;
            forAll = true;
            label1.Text = "Set AI for all bots";
        }

        private void button1_Click(object sender, EventArgs e) {
            if(targetBot != null) {
                // Get selected AI type
                var aiType = typeof(AI).Assembly.GetTypes().Where(t => t.IsSubclassOf(typeof(AI))).FirstOrDefault(t => t.Name == comboBox1.SelectedItem.ToString());
                if(aiType == null) {
                    MessageBox.Show("Select an AI type");
                    return;
                }
                var method = typeof(BotInstance).GetMethod("SetAI");
                var generic = method.MakeGenericMethod(aiType);
                generic.Invoke(targetBot, new object[] { false });
                targetBot.Log("Set AI to " + aiType.Name);
                if(comboBox2.SelectedItem != null) {
                    if(comboBox2.SelectedItem.ToString() == "None") {
                        targetBot.UnsetCombatAI();
                    } else {
                        var combatAiType = typeof(CombatAI).Assembly.GetTypes().Where(t => t.IsSubclassOf(typeof(CombatAI))).FirstOrDefault(t => t.Name == comboBox2.SelectedItem.ToString());
                        if(combatAiType != null) {
                            var method2 = typeof(BotInstance).GetMethod("SetCombatAI");
                            var generic2 = method2.MakeGenericMethod(combatAiType);
                            generic2.Invoke(targetBot, null);
                            targetBot.Log("Set combat AI to " + combatAiType.Name);
                        }
                    }
                }
            } else if(forAll) {
                lock(Program.bots) {
                    foreach(var bot in Program.bots) {
                        // Get selected AI type
                        var aiType = typeof(AI).Assembly.GetTypes().Where(t => t.IsSubclassOf(typeof(AI))).FirstOrDefault(t => t.Name == comboBox1.SelectedItem.ToString());
                        if(aiType == null) {
                            MessageBox.Show("Please select an AI type");
                            return;
                        }
                        var method = typeof(BotInstance).GetMethod("SetAI");
                        var generic = method.MakeGenericMethod(aiType);
                        generic.Invoke(bot, new object[] { false });
                        bot.Log("Set AI to " + aiType.Name);
                        if(comboBox2.SelectedItem != null) {
                            if(comboBox2.SelectedItem.ToString() == "None") {
                                targetBot.UnsetCombatAI();
                            } else {
                                var combatAiType = typeof(CombatAI).Assembly.GetTypes().Where(t => t.IsSubclassOf(typeof(CombatAI))).FirstOrDefault(t => t.Name == comboBox2.SelectedItem.ToString());
                                if(combatAiType != null) {
                                    var method2 = typeof(BotInstance).GetMethod("SetCombatAI");
                                    var generic2 = method2.MakeGenericMethod(combatAiType);
                                    generic2.Invoke(bot, null);
                                    bot.Log("Set combat AI to " + combatAiType.Name);
                                }
                            }
                        }
                    }
                }
            }
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e) {
            if(targetBot != null) targetBot.UnsetAI();
            else if(forAll) {
                lock(Program.bots) {
                    foreach(var bot in Program.bots) {
                        bot.UnsetAI();
                    }
                }
            }
            this.Hide();
        }

        private void SetAiForm_Load(object sender, EventArgs e) {

        }
    }
}
