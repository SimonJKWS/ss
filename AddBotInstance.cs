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
    public partial class AddBotInstance: Form {
        List<uint> unassignedProcesses = new();
        public AddBotInstance() {
            InitializeComponent();
            List<uint> processList = new();
            Program.GetProcessList("Star Sonata.exe", ref processList);
            // Get a list of unassigned processes using linq
            lock(Program.bots) {
                unassignedProcesses = processList.Where(process => !Program.bots.Any(bot => bot.processID == process)).ToList();
            }
            BotInstance tempBot = new();
            comboBox1.Items.Clear();
            // Create temporary bot instance to read character names from each process
            foreach(uint process in unassignedProcesses) {
                tempBot.Attach(process, true);
                tempBot.UpdatePlayerData();
                comboBox1.Items.Add(process + " - " + tempBot.playerEntity?.name ?? "?");
            }
            tempBot.running = false;
        }

        private void button1_Click(object sender, EventArgs e) {
            // Attach to client
            if(comboBox1.SelectedIndex == -1) {
                MessageBox.Show("Please select a client to attach to.");
                return;
            }
            uint processID = unassignedProcesses[comboBox1.SelectedIndex];
            Program.CreateNewBotInstance(processID);
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e) {
            // Create with no client
            Program.CreateNewBotInstance();
            this.Close();
        }

        private void button3_Click(object sender, EventArgs e) {
            // Cancel
            this.Close();
        }
    }
}
