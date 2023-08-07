using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ssbot_6_cs {
    internal class AI_BossKiller : AI {
        public override string? name => "Boss killer";
        public bool fallbackToDg = true;

        public override void Update() {
            base.Update();

            if(bot!.combatai == null) {
                LogAction("No combat AI set");
                return;
            }

            if(bot!.currentBossScript == null && Program.time > bot.bossScriptRescanCooldown) {
                bot.bossScriptRescanCooldown = Program.time + 5000;
                bot.GetAvailableBossScript();
            }

            if(bot.currentBossScript == null) {
                LogAction("No bosses left to kill");
                bot.StopSilent();
                return;
            }

            if(bot.currentBossScript != null) {
                LogAction("Doing " + bot.currentBossScript.name);
                if (bot.currentBossScript.Update()) {
                    bot.GetAvailableBossScript();
                    LogSpecial("Finished boss script " + bot.currentBossScript.name);
                    bot.currentBossScript = null;
                }
            }
        }
    }
}
