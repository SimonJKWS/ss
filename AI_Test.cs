using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ssbot_6_cs {
    internal class AI_Test: AI {
        public override string? name => "Test";

        private GalaxyClaim? claim;
        private string initialdg;
        private string targetDg;
        private bool a;

        public override void Start(BotInstance bot) {
            base.Start(bot);
            a = false;
        }

        public override void Update() {
            base.Update();

            // Get cursor position
            //var cursorPos = Cursor.Position;
            //LogAction(cursorPos.ToString());
            //LogAction(Program.GetDPIScaling().ToString());


            //if(!a) {
            //    var address = 0x16C56E58;
            //    var start = bot.memory.Read<int>(address);
            //    var list = bot.memory.ReadList1(start);

            //    string str = "";
            //    string str2 = "";
            //    string str3 = "";
            //    foreach(var item in list) {
            //        try {
            //            string owned = bot.memory.ReadWString(item + 0x0);
            //            string name = bot.memory.ReadWString(item + 0x80);
            //            string tech = bot.memory.ReadWString(item + 0x90);
            //            string size = bot.memory.ReadWString(item + 0x100);
            //            string buy = bot.memory.ReadWString(item + 0x140);
            //            string sell = bot.memory.ReadWString(item + 0x180);
            //            // Trim whitespaces from all strings
            //            owned = owned.Trim();
            //            name = name.Trim();
            //            tech = tech.Trim();
            //            size = size.Trim();
            //            buy = buy.Trim();
            //            sell = sell.Trim();
            //            str += $"owned[{owned}] name[{name}] tech[{tech}] size[{size}] buy[{buy}] sell[{sell}]\r\n";
            //            if(buy == "" || sell == "") continue;
            //            var buyParsed = buy.Replace(",", "");
            //            var sellParsed = sell.Replace(",", "");
            //            long lbuy = buy != "-" ? long.Parse(buyParsed) : 0;
            //            long lsell = sell != "-" ? long.Parse(sellParsed) : 0;
            //            if(lbuy == 0 || lsell == 0) {
            //                str3 += "Skipped " + name + " due to 0 buy or sell\r\n";
            //                continue;
            //            }
            //            if(name == "Rations" || name == "Space Oats") continue;
            //            str2 += Utils.GenerateTradeImport(lbuy - 1, lsell + 1, 2147483646, 0, 9999999, name) + "\r\n";
            //        }catch(System.Exception e) {
            //            Program.LogException(e);
            //        }
            //    }
            //    // Create file "dump.txt"
            //    System.IO.File.WriteAllText("dump.txt", str);
            //    System.IO.File.WriteAllText("dump2.txt", str2);
            //    System.IO.File.WriteAllText("dump3.txt", str3);
            //    a = true;

            //if(!a) {
            //    var start = bot.memory.Read<int>(bot.memory.guiStart.finalAddress);
            //    a = true;
            //    SSGuiElement b = new();
            //    b.Read(bot.memory, start);
            //    string dumpStr = "";
            //    b.MapBelow(bot.memory, 4, "0x38, 0x20", ref dumpStr);

            //    File.WriteAllText("dump.txt", dumpStr);
            //}

            if(!a) {
                a = true;

                // open ship stats window and then read this
                //var weaponStatsGui = SSGuiElement.FindByName(bot.memory, "weaponStatList", 5);
                //nint listAddress = bot.memory.Read<int>(weaponStatsGui.address + 0x890);
                //var statsList = bot.memory.ReadList1(listAddress);

                //foreach(var item in statsList) {
                //    var weaponName = bot.memory.ReadWString(item + 0x40);
                //    var weaponDps = bot.memory.ReadWString(item + 0x80);
                //    var weaponRange = bot.memory.ReadWString(item + 0x180);

                //    Program.Log($"Weapon: {weaponName} DPS: {weaponDps} Range: {weaponRange}");
                //}

                //foreach(var item in bot.weapons) {
                //    Program.Log($"Weapon: {item.name} DPS: {item.dps} Range: {item.range}");
                //}

                ShipPlanner.score_dps = 1000;
                ShipPlanner.score_shield = 0.01f;
                ShipPlanner.score_resist = 0.01f;

                var test = ShipPlanner.GetBestBuilds();

                Program.Log("finished");
            }
        }
    }
}
