using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ssbot_6_cs
{
    internal class AI_FarmGalaxy : AI
    {
        public override string? name => "Farming the dark";

        private uint lastTargetId;
        public override void Update()
        {
            base.Update();
            if (bot!.combatai == null)
            {
                LogAction("Need a combat AI, preferably sniper AI");
                return;
            }
            if (bot.playerEntity.hullMax - bot.playerEntity.hullUsed < 5)
            {
                LogAction("Ship full");
                bot.StopSilent();
                return;
            }
            //if(bot.currentLocation.name != "The Dark") {
            //    bot.SetPathTo("The Dark");
            //    bot.TraversePath();
            //    return;
            //}
            bot.ScoopLoot(10000, out var moved, true);
            // Find ships of type darkhole or darkerhole
            var filteredShips = bot!.entityList.allShips.Where(e => e.shipname == "Hoplite I" || e.shipname == "Perioikoi" || e.shipname == "Helot" || e.shipname == "Ekdromoi I" || e.shipname == "Banausos").ToList();
            var nearest = bot.entityList.GetNearest(filteredShips, player.position, 10000);
            if (nearest == null)
            {
                LogAction("Waiting for AI");
                if (!moved) bot.StopSilent();
                bot.Shoot(false);
                return;
            }

            if (!moved && Vector2.Distance(player.position, nearest.position) > 500)
            {
                bot.Autopilot(ref nearest);
                moved = true;
            }

            bot.combatai.SetPriorityTarget(nearest.id);
            bot.combatai.Update(!moved, !moved, out moved, 10000);
            if (lastTargetId != nearest.id) bot.MarkAsEnemy();
            lastTargetId = nearest.id;
        }
    }
}
