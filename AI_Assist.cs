using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace ssbot_6_cs {
    internal class AI_Assist: AI {
        public override string? name => "Assist";

        public string leader = "Aggravation Augmenter";

        private Vector3 leaderLastPosition;

        private const float idleDistance = 300;
        private const float combatDistance = 1000;

        private Entity? leaderEntity;

        public override void Update() {
            base.Update();

            leaderEntity = bot!.entityList.FindByName(leader);
            if(leaderEntity == null) {
                // try find leader
                return;
            }

            if(leaderEntity != null) {
                bot.RotateTowards(ref leaderEntity);
            }
        }
    }
}
