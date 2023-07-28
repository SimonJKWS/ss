using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace ssbot_6_cs {
    internal class AI_Assist: AI {
        public override string? name => "Assist";

        // ===== Settings
        public bool scoopLoots;

        private const float idleDistance = 300;
        private const float combatDistance = 1000;

        // ===== Leader
        public string leaderName = "Aggravation Augmenter";
        private Vector2 leaderLastPosition;
        private Entity? leaderEntity;

        private enum LookForLeaderState { None, ProbablyWarped, ProbablyDocked, LeaderMoved, ProbablyLoggedOff }
        private LookForLeaderState lookForLeaderState;
        private string lostLeaderInGal = "";
        private bool checkingGalForLeader;

        // ===== Overrides
        public override void Start(BotInstance bot) {
            base.Start(bot);
            bot.onSystemChangedAndLoaded += Bot_onSystemChangedAndLoaded;
        }
        public override bool End() {
            bot!.onSystemChangedAndLoaded -= Bot_onSystemChangedAndLoaded;
            return base.End();
        }

        // ===== Callbacks
        private void Bot_onSystemChangedAndLoaded() {
            if(checkingGalForLeader) {
                leaderEntity = bot!.entityList.FindByName(leaderName, ref bot.entityList.allShips);
                if(leaderEntity == null) lookForLeaderState = LookForLeaderState.ProbablyDocked;
                checkingGalForLeader = false;
            }
        }

        // ===== Update
        public override void Update() {
            base.Update();

            if(bot!.IsDead) {
                LogAction("Dead");
                return;
            }

            leaderEntity = bot!.entityList.FindByName(leaderName, ref bot.entityList.allShips);
            if(leaderEntity == null) {
                if(lookForLeaderState == LookForLeaderState.None) {
                    lostLeaderInGal = bot.currentLocation!.name!;
                    lookForLeaderState = LookForLeaderState.ProbablyWarped;
                }
                if(lookForLeaderState == LookForLeaderState.ProbablyWarped) {
                    // Get wormhole within 500 distance of last leader position
                    var wormhole = bot.entityList.GetNearest(bot.entityList.wormholes, leaderLastPosition, 500);
                    if(wormhole != null) {
                        LogAction("Checking if leader warped through " + wormhole.name);
                        // Leader likely warped through this wormhole
                        checkingGalForLeader = true;
                        bot.TryUseSpeedUp(wormhole);
                        bot.WarpThrough(wormhole);
                    } else {
                        lookForLeaderState = LookForLeaderState.ProbablyDocked;
                    }
                } else if(lookForLeaderState == LookForLeaderState.ProbablyDocked) {
                    var station = bot.entityList.GetNearest(bot.entityList.bases, leaderLastPosition, 500);
                    if(station != null) {
                        // Wait for leader to undock
                        LogAction("Waiting for leader to undock");
                    } else {
                        lookForLeaderState = LookForLeaderState.LeaderMoved;
                    }
                } else if(lookForLeaderState == LookForLeaderState.LeaderMoved) {
                    string targetGal = "";
                    // Search through other bot clients to find leader
                    lock(Program.bots) {
                        foreach(var bot in Program.bots) {
                            if(bot.playerEntity != null && bot.playerEntity.name == leaderName) {
                                targetGal = bot.currentLocation!.name!;
                            }
                        }
                    }
                    if(targetGal == "" || targetGal == bot.currentLocation!.name)
                        lookForLeaderState = LookForLeaderState.ProbablyLoggedOff;
                    else {
                        LogAction("Catching up to leader position");
                        bot.SetPathTo(targetGal);
                        bot.TraversePath();
                    }
                } else if(lookForLeaderState == LookForLeaderState.ProbablyLoggedOff) {
                    LogAction("Waiting for leader to log in");
                }
                return;
            }
            leaderLastPosition = leaderEntity.position;

            if(Vector2.Distance(bot.playerEntity.position, leaderEntity.position) > idleDistance) {

            }
        }
    }
}
