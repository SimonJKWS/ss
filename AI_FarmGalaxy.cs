using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ssbot_6_cs {
    internal class AI_FarmGalaxy: AI {
        public override string? name => "Farming galaxy " + farmLocation;

        private Galaxy? farmLocation;

        public override void Start(BotInstance bot) {
            base.Start(bot);
            farmLocation = bot.currentLocation;
        }

        public override void Update() {
            base.Update();

            if(player.hullMax - player.hullUsed < 10) {
                LogAction("Dumping loots");
                bot.BringLootsHome();
                return;
            }
            if(bot.currentLocation != farmLocation) {
                if(bot.IsDocked()) bot.Undock();
                LogAction("Going to farm location");
                bot.SetPathTo(farmLocation);
                bot.TraversePath();
                return;
            }

            bool moved = false;
            if(player.name == "Morphine") bot!.ScoopLoot(5000, out moved, true);
            if(bot.combatai != null) {
                bot.combatai!.Update(moved, moved, out moved, 5000);
            }
            if(!moved && !bot.IsAutopilotOn()) bot.StopShip();
        }
    }
}
