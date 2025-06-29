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
    internal class AI_MatriachAssist : AI
    {
        public override string? name => "Matriach";

        /// <inheritdoc/>
        public override void Start(BotInstance bot)
        {
            base.Start(bot);
            Program.Log("Bossing");
        }

        /// <inheritdoc/>
        public override void Update()
        {
            base.Update();

            var ships = bot.entityList.allShips;
            var player = bot.playerEntity;


            
            
        }
}