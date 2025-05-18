using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ssbot_6_cs {
    public partial class SingleInputForm: Form {
        private static SingleInputForm singleInputForm;
        public enum Mode { SetAssistApTarget, OpenAlts }
        public Mode mode;
        public SingleInputForm() {
            InitializeComponent();
        }

        public static void Prompt(Mode mode) {
            if(singleInputForm == null || singleInputForm.IsDisposed) {
                singleInputForm = new();
                singleInputForm.Show();
            } else {
                singleInputForm.Show();
            }
            singleInputForm.mode = mode;
            singleInputForm.UpdateLabel();
        }

        public void UpdateLabel() {
            label1.Text = mode switch {
                Mode.SetAssistApTarget => "Enter Assist AP Target",
                Mode.OpenAlts => "Enter account logins",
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
                case Mode.OpenAlts:
                    async void run(string alt, int delay)
                    {
                        await Task.Delay(delay);
                        var p = Process.Start(Program.gameExecutablePath);
                        await Task.Delay(5000);
                        var bot = Program.CreateNewBotInstance((uint)p.Id);
                        await Task.Delay(5000);
                        bot.memory.UpdateAddresses();
                        bot.memory.WriteWString(alt, bot.memory.loginInput);
                        await Task.Delay(1000);
                        await bot.SendKey((char)Keys.Enter);                       

                    }
                    lock(Program.bots) {
                        var lines = textBox1.Text.Split('\n');
                        for(int i = 0; i < lines.Length; i++) {
                            var line = lines[i];
                            if(line == "") continue;
                            run(line, i * 3000);
                        }
                    }
                    break;
                default:
                    break;
            }
            Hide();
        }
    }
}
