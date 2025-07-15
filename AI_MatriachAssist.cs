using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ssbot_6_cs
{
    /// <summary>
    /// AI for tractoring specified entities and un-tractoring when out of range or after timeout.
    /// </summary>
    internal class AI_MatriachAssist : AI
    {
        public override string? name => "MatriachAssist";

        // Keep track of the currently tractored target (nullable uint)
        private uint? currentTargetId;
        // Timestamp when tractor engaged
        private DateTime tractorStartTime;
        // Maximum tractor duration
        private readonly TimeSpan maxTractorDuration = TimeSpan.FromSeconds(1);
        // Tractor range threshold
        private const float TractorRange = 750f;

        /// <inheritdoc/>
        public override void Start(BotInstance bot)
        {
            base.Start(bot);
            currentTargetId = null;
            Program.Log("MatriachAssist started");
        }

        /// <inheritdoc/>
        public override void Update()
        {
            base.Update();

            // If we have an active target, check for release conditions
            if (currentTargetId.HasValue)
            {
                var prev = bot.entityList.allEntities
                    .FirstOrDefault(e => e.id == currentTargetId.Value);

                if (prev != null)
                {
                    float dist = bot.playerEntity.Distance(prev);
                    var elapsed = DateTime.UtcNow - tractorStartTime;

                    // Release if out of range or if held longer than max duration
                    if (dist > TractorRange || elapsed > maxTractorDuration)
                    {
                        bot.LogAction($"Un-tractoring {prev.name}, distance {dist}, held {elapsed.TotalSeconds:F2}s");
                        bot.Untractor(prev);
                        currentTargetId = null;
                    }
                    // Still within conditions: do nothing until next update
                    return;
                }
                else
                {
                    // Target disappeared: clear state
                    currentTargetId = null;
                }
            }

            // No active target: look for a new one
            // Define names to test for tractor/untractor
            var targetNames = new HashSet<string>
            {
                "Nullifier Mine",
                "Ion Cannon",
                "Curse",
                "Sedative",
                "Ice Lake",
                "Paracetamol",
                "Morphine"
            };

            // Gather all matching entities
            var candidates = bot.entityList.allEntities
                .Where(e => targetNames.Contains(e.name))
                .ToList();

            // Find the closest candidate within range
            Entity closest = null;
            float closestDistance = float.MaxValue;
            foreach (var e in candidates)
            {
                float dist = bot.playerEntity.Distance(e);
                if (dist < closestDistance)
                {
                    closestDistance = dist;
                    closest = e;
                }
            }

            // Engage tractor if candidate within range
            if (closest != null && closestDistance <= TractorRange)
            {
                bot.LogAction($"Tractoring {closest.name} at distance {closestDistance}");
                bot.Tractor(closest);
                currentTargetId = closest.id;
                tractorStartTime = DateTime.UtcNow;
            }
        }
    }
}
