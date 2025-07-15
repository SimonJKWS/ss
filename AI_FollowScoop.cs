using System;
using System.Linq;
using ssbot_6_cs;

namespace ssbot_6_cs
{
    /// <summary>
    /// AI that follows a running bot named "Methadone" and scoops debris near it,
    /// warping between galaxies as needed.
    /// </summary>
    internal class AI_FollowScoop : AI
    {
        public override string? name => "FollowScoop";

        public override void Start(BotInstance bot)
        {
            base.Start(bot);
            Program.Log("FollowScoop started");
        }

        public override void Update()
        {
            base.Update();
            if (bot.IsDead)
            {
                bot.statusLabel.ForeColor = Color.Red;
                Program.Log("DEAD");
                Program.Log("DEAD");
                Program.Log("DEAD");
                Program.Log("DEAD");
                Program.Log("DEAD");
                Program.Log("DEAD");
                Program.Log("DEAD");
                Program.Log("DEAD");
                Program.Log("DEAD");
                Program.Log("DEAD");
                Program.Log("DEAD");
                Program.Log("DEAD");
                bot.Pause();
            }
            // Locate the bot to follow
            var followBot = Program.bots
                .FirstOrDefault(b => b.playerEntity.name == "Methadone");
            if (followBot == null)
                return;  // No such bot attached fileciteturn10file2

            // Warp to its galaxy if different
            var here = bot.currentLocation?.name ?? string.Empty;
            var targetLoc = followBot.currentLocation?.name ?? string.Empty;
            if (here != targetLoc)
            {
                bot.LogAction($"Warping to follow Methadone to {targetLoc}");
                bot.SetPathTo(targetLoc);
                bot.TraversePath();
                return;
            }


            bot.ScoopLoot(10000, out var moved, true);
        }
    }
}
