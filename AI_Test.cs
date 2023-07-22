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

            if(claim == null) {
                initialdg = UniverseMap.GetNearestDungeon(currentLocation, new Vector2(0, 500), bot, out claim, null);
                targetDg = UniverseMap.GetNearestDungeon(currentLocation, new Vector2(0, 500), bot, out var _);
            } else {
                claim.RefreshClaim();
            }

            if(claim != null) {
                LogAction($"got claim on {claim.galaxy}, target dg is set to {targetDg} with initial dg {initialdg}");
            }
        }
    }
}
