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
            //ScoopLoot(1000, true);
            //var targetId = bot.GetSelectedTargetID();
            //var target = bot.entityList.GetEntityByID(targetId);
            //if(target == null) return;
            //var direction = target.position - bot.playerEntity.position;
            //var v = new Vector2(bot.playerEntity.velocity.x, bot.playerEntity.velocity.y).normalized;
            //var dot = Vector2.Dot(direction.normalized, v);
            //LogAction(dot.ToString("F3"));

            //var i = bot.memory.Read<byte>(target.baseAddress + Memory.Offsets.entity_isTractored);
            //// display i as binary
            //var str = Convert.ToString(i, 2);
            //LogAction(str);

            //// Get third bit of i
            //var bit = (i & (1 << 2)) != 0;
            //LogAction(bit.ToString());

            //LogAction("docked at: " + bot.DockedAt());

            // Get cursor position
            //var cursorPos = Cursor.Position;
            //LogAction(cursorPos.ToString());
            //LogAction(Program.GetDPIScaling().ToString());

            //if(claim == null) {
            //    initialdg = UniverseMap.GetNearestDungeon(currentLocation, new Vector2(0, 500), bot, out claim, null);
            //    targetDg = UniverseMap.GetNearestDungeon(currentLocation, new Vector2(0, 500), bot, out var _);
            //} else {
            //    claim.RefreshClaim();
            //}

            //if(claim != null) {
            //    LogAction($"got claim on {claim.galaxy}, target dg is set to {targetDg} with initial dg {initialdg}");
            //}
            if(!a) {
                var address = 0x16C56E58;
                var start = bot.memory.Read<int>(address);
                var list = bot.memory.ReadList1(start);

                string str = "";
                string str2 = "";
                string str3 = "";
                foreach(var item in list) {
                    try {
                        string owned = bot.memory.ReadWString(item + 0x0);
                        string name = bot.memory.ReadWString(item + 0x80);
                        string tech = bot.memory.ReadWString(item + 0x90);
                        string size = bot.memory.ReadWString(item + 0x100);
                        string buy = bot.memory.ReadWString(item + 0x140);
                        string sell = bot.memory.ReadWString(item + 0x180);
                        // Trim whitespaces from all strings
                        owned = owned.Trim();
                        name = name.Trim();
                        tech = tech.Trim();
                        size = size.Trim();
                        buy = buy.Trim();
                        sell = sell.Trim();
                        str += $"owned[{owned}] name[{name}] tech[{tech}] size[{size}] buy[{buy}] sell[{sell}]\r\n";
                        if(buy == "" || sell == "") continue;
                        var buyParsed = buy.Replace(",", "");
                        var sellParsed = sell.Replace(",", "");
                        long lbuy = buy != "-" ? long.Parse(buyParsed) : 0;
                        long lsell = sell != "-" ? long.Parse(sellParsed) : 0;
                        if(lbuy == 0 || lsell == 0) {
                            str3 += "Skipped " + name + " due to 0 buy or sell\r\n";
                            continue;
                        }
                        if(name == "Rations" || name == "Space Oats") continue;
                        str2 += Utils.GenerateTradeImport(lbuy - 1, lsell + 1, 2147483646, 0, 9999999, name) + "\r\n";
                    }catch(System.Exception e) {
                        Program.LogException(e);
                    }
                }
                // Create file "dump.txt"
                System.IO.File.WriteAllText("dump.txt", str);
                System.IO.File.WriteAllText("dump2.txt", str2);
                System.IO.File.WriteAllText("dump3.txt", str3);
                a = true;
            }
        }
    }
}
