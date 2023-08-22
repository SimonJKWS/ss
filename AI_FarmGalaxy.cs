using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ssbot_6_cs {
    internal class AI_FarmGalaxy: AI {
        public override string? name => "Farming galaxy " + bot?.currentLocation!;

        public override void Update() {
            base.Update();
            bot!.ScoopLoot(5000, out var moved, true);
            if(bot.combatai == null) return;
            bot.combatai!.Update(moved, moved, out moved, 5000);
            if(!moved && !bot.IsAutopilotOn()) bot.StopShip();
        }
    }
}
