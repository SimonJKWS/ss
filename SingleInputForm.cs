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
    public partial class SingleInputForm: Form {
        public enum Mode { SetAssistApTarget }
        public Mode mode;
        public SingleInputForm() {
            InitializeComponent();
        }

        public void UpdateLabel() {
            label1.Text = mode switch {
                Mode.SetAssistApTarget => "Enter Assist AP Target",
                _ => "Unknown mode"
            };
        }

        private void button1_Click(object sender, EventArgs e) {
            switch(mode) {
                case Mode.SetAssistApTarget:
                    lock(Program.bots) {
                        foreach(var bot in Program.bots) {
                            if(bot.ai is not AI_Assist assistAi) continue;
                            bot.forceMoveToGalaxy = textBox1.Text;
                        }
                    }
                    break;
                default:
                    break;
            }
        }
    }
}
