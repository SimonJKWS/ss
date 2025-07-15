using System;
using System.Linq;
using System.Collections.Generic;
using ssbot_6_cs;
using static ssbot_6_cs.Entity;
using static ssbot_6_cs.ShipPlanner;

namespace ssbot_6_cs
{
    /// <summary>
    /// AI that mines asteroids by shooting them when in range,
    /// only activates if there are at least 4 asteroids present.
    /// </summary>
    internal class AI_MineAsteroids : AI
    {
        public override string? name => "MineAsteroids";

        public override void Start(BotInstance bot)
        {
            base.Start(bot);
            Program.Log("MineAsteroids started");
        }

        public override void Update()
        {
            base.Update();

            // 1) Gather valid normal asteroids
            var asteroids = bot.entityList.asteroids
                .Where(a => a.isValid && a.debrisType == Entity.DebrisTypes.normalAsteroid)
                .ToList();

            // 1a) If fewer than 4 asteroids, do nothing
            if (asteroids.Count < 4)
                return;

            // 2) Find the closest target
            Entity closest = null;
            float closestDist = float.MaxValue;
            foreach (var ast in asteroids)
            {
                float d = bot.playerEntity.Distance(ast);
                if (d < closestDist)
                {
                    closestDist = d;
                    closest = ast;
                }
            }

            if (closest == null)
                return;

            // 3) Compute weapon range (hardcoded for now)
            const float weaponRange = 1800f;
            bot.SelectTarget(0);
            // 4) Autopilot towards and shoot
            bot.Autopilot(ref closest);

            // Hold space to fire continuously
            bot.SendKey((char)0x20);

            // Placeholder: select target by ID if needed
            // bot.SelectTarget(closest.id);
        }
    }
}
