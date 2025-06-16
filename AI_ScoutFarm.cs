using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ssbot_6_cs {
    internal class AI_ScoutFarm : AI
    {
        public override string? name => "Scouting";

        private static readonly HashSet<string> WatchTeams = new()
    {
        "The Forgotten Colonies",
        "Adamantiumized Souls",
        "Eminence Front",
        "Star Revolution X",
        "Aidelon"
    };
        public override void Start(BotInstance bot)
        {
            base.Start(bot);
            Program.Log("[ScoutFarm] AI started.");
        }

        private readonly Dictionary<string, int> logCountByName = new();
        private readonly HashSet<string> lastSeenNames = new();

        private uint lastTargetId;
        public override void Update()
        {
            base.Update();

            var ships = bot.entityList.allShips;
            var currentSeenNames = new HashSet<string>();

            foreach (var ship in ships)
            {
                if (ship == null || string.IsNullOrWhiteSpace(ship.name) || ship.id == 0)
                    continue;

                currentSeenNames.Add(ship.name);

                bool matches = ship.name == "Traders" || WatchTeams.Contains(ship.teamname);
                if (!matches) continue;

                if (!logCountByName.TryGetValue(ship.name, out int count))
                    count = 0;

                if (count < 3)
                {
                    if (ship.name == "Traders")
                        Program.LogRed($"{player.name} Traders spotted: {ship.name}");
                    else
                        Program.LogBlue($"{player.name} Saw: {ship.teamname} — {ship.name}");

                    logCountByName[ship.name] = count + 1;
                    if (ship.name == "Traders")
                    {
                        bot.SelectTarget(ship.id);
                    }
                    }
                }

            // Reset counts for ships no longer visible
            var disappeared = lastSeenNames.Except(currentSeenNames).ToList();
            foreach (var name in disappeared)
            {
                logCountByName.Remove(name);
            }

            lastSeenNames.Clear();
            foreach (var name in currentSeenNames)
            {
                lastSeenNames.Add(name);
            }
        }
    }
}
