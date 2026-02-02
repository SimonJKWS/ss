using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ssbot_6_cs
{
    /// <summary>
    /// AI for scouting and logging ships of interest.
    /// </summary>
    internal class AI_ScoutFarm : AI
    {
        public override string? name => "Scouting";

        // Magic strings moved to static readonly fields for maintainability
        private static readonly HashSet<string> WatchTeams = new(StringComparer.OrdinalIgnoreCase)
        {
            "The Forgotten Colonies",
            "Adamantiumized Souls",
            "Eminence Front",
            "Star Revolution X",
            "Traders",
            "Aidelon",
            "MisFits",
            "Zygort Traders",
            "The Lonely Mountain",
            "Solo Leveling",
            "Deep Space Federation",
            "Languid Pace",
            "Zygort Traders",
            "Primitives",
            "Commonwealth"
        };

        private static readonly string[] PartialNames = {
            "Facilitator",
            "Coordinator",
            "Orchestrator",
            "Administrator"
        };

        private static readonly HashSet<string> PriorityTeams = new(StringComparer.OrdinalIgnoreCase)
        {
            "Traders",
            "The Forgotten Colonies"
        };

        private static readonly HashSet<string> UberNames = new(StringComparer.OrdinalIgnoreCase)
        {
            "Cybernetic Gonzales",
            "Angre",
            "Test"
        };

        private static readonly string[] UnwantedPrefixes = { "CB", "TB", "WB" };

        // remembers which names we've already logged during this appearance
        private readonly HashSet<string> loggedNames = new();
        // tracks who was visible last frame
        private readonly HashSet<string> lastSeenNames = new();

        /// <inheritdoc/>
        public override void Start(BotInstance bot)
        {
            base.Start(bot);
            Program.Log("[ScoutFarm] AI started.");
        }

        /// <inheritdoc/>
        public override void Update()
        {
            base.Update();

            var ships = bot.entityList.allShips;

            // 1) Gather all currently visible names
            var currentSeenNames = new HashSet<string>(
                ships.Where(IsValidShip)
                     .Select(ship => ship!.name)
            );

            // 2) Remove logged names for ships that vanished since last tick
            loggedNames.ExceptWith(lastSeenNames.Except(currentSeenNames));

            // 3) Update lastSeenNames for next frame
            lastSeenNames.Clear();
            foreach (var name in currentSeenNames)
                lastSeenNames.Add(name);

            // 4) Process each valid ship once
            foreach (var ship in ships)
            {
                if (!IsValidShip(ship))
                    continue;

                if (HasUnwantedPrefix(ship.name))
                    continue;

                if (loggedNames.Contains(ship.name))
                    continue;

                // Logging logic
                if (PriorityTeams.Contains(ship.teamname))
                {
                    LogAndSelectTarget(Program.LogRed, $"{player.name} Traders spotted: {ship.name} in {currentLocation}", ship.id);
                }
                else if (UberNames.Contains(ship.name))
                {
                    LogAndSelectTarget(Program.LogWhite, $"{player.name} Uber spotted: {ship.name} in {currentLocation}", ship.id);
                    LogAndSelectTarget(Program.LogWhite, $"{player.name} Uber spotted: {ship.name} in {currentLocation}", ship.id);
                    LogAndSelectTarget(Program.LogWhite, $"{player.name} Uber spotted: {ship.name} in {currentLocation}", ship.id);
                    LogAndSelectTarget(Program.LogWhite, $"{player.name} Uber spotted: {ship.name} in {currentLocation}", ship.id);
                }
                else if (WatchTeams.Contains(ship.teamname))
                {
                    Program.LogBlue($"{player.name} Saw: {ship.teamname} — {ship.name}");
                }
                else if (PartialNames.Any(term => ship.name.Contains(term, StringComparison.OrdinalIgnoreCase)))
                {
                    Program.LogGreen($"{player.name} Partial-match spotted: {ship.name} in {currentLocation}");
                }
                else
                {
                    continue;
                }

                // remember that we’ve logged this one
                loggedNames.Add(ship.name);
            }
        }

        /// <summary>
        /// Checks if a ship is valid for processing.
        /// </summary>
        private static bool IsValidShip(Entity? ship)
        {
            return ship != null && !string.IsNullOrWhiteSpace(ship.name) && ship.id != 0;
        }

        /// <summary>
        /// Checks if the ship name starts with any unwanted prefix.
        /// </summary>
        private static bool HasUnwantedPrefix(string name)
        {
            foreach (var prefix in UnwantedPrefixes)
            {
                if (name.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
                    return true;
            }
            return false;
        }

        /// <summary>
        /// Logs a message and selects the target ship.
        /// </summary>
        private void LogAndSelectTarget(Action<string> logAction, string message, uint shipId)
        {
            logAction(message);
            bot.SelectTarget(shipId);
        }
    }
}