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
                Mode.OpenAlts => "Enter Character Names",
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
                    async void run(string characterName, int delay)
                    {
                        await Task.Delay(delay);

                        // 1) look up the real login and index
                        var account = Program.Accounts
                                             .FirstOrDefault(a => a.Character == characterName);
                        if (account == null)
                            throw new ArgumentException($"Unknown character: {characterName}");

                        // 2) launch & attach
                        var p = Process.Start(Program.gameExecutablePath);
                        await Task.Delay(2000);
                        var bot = Program.CreateNewBotInstance((uint)p.Id);
                        await Task.Delay(2000);
                        bot.memory.UpdateAddresses();

                        // 3) type the **login** username
                        bot.memory.WriteWString(account.Username, bot.memory.loginInput);
                        await Task.Delay(1000);

                        // 4) click “Connect” instead of pressing Enter
                        //    BotInstance has an async LeftClick(Vector2) – use its pos class
                        await bot.LeftClick(new Vector2(1284, 700));

                        // 5) wait for the “choose account” menu
                        await Task.Delay(1000);

                        // 6) press the index key (’1’–’5’)
                        var keyChar = account.Index.ToString()[0];
                        await bot.SendKey(keyChar);
                        // 7) wait 1 second, then click at (67, 1515)
                        await Task.Delay(1000);
                        await bot.LeftClick(new Vector2(67, 1365));
                    }

                    // update your caller to pass *character* instead of raw username:
                    lock (Program.bots)
                    {
                        var lines = textBox1.Text
                                            .Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
                        for (int i = 0; i < lines.Length; i++)
                        {
                            var character = lines[i].Trim();
                            run(character, i * 3000);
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
