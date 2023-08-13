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

        public static bool autoBrake;

        private const float idleDistance = 99999999f;
        private const float combatDistance = 99999999f;
        public bool scoopLoots;

        public enum Role { None, Tank, DPS, Healer, Engi, FC, Gunner }
        public Role role;
        public bool allowAutoTargeting;
        public uint priorityTargetId;

        // ===== Leader
        public static string leaderName = "";
        private Vector2 leaderLastPosition;
        private Entity? leaderEntity;

        private enum LookForLeaderState { None, ProbablyWarped, ProbablyDocked, LeaderMoved, ProbablyLoggedOff }
        private LookForLeaderState lookForLeaderState;
        private string lostLeaderInGal = "";
        private bool checkingGalForLeader;

        // ===== State
        private enum State { Idle, Combat }
        private State state;

        // ===== Overrides
        public override void Start(BotInstance bot) {
            base.Start(bot);
            bot.onSystemChangedAndLoaded += Bot_onSystemChangedAndLoaded;
            role = Role.DPS;
            if(leaderName == "") {
                Program.Log("Warning: AI assist has no leader set");
            }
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

        #region ===== Utils
        public static BotInstance? GetLeaderBot() {
            if(leaderName == "") {
                return null;
            }
            lock(Program.bots) {
                foreach(var bot in Program.bots) {
                    if(bot.playerEntity != null && bot.playerEntity.name == leaderName) return bot;
                }
            }
            return null;
        }
        #endregion
        // ===== Update
        public override void Update() {
            base.Update();

            if(bot!.IsDead) {
                LogAction("Dead");
                bot.StopShip();
                return;
            }
            state = State.Idle;

            if(GetLeaderBot() == bot) return;

            leaderEntity = bot!.entityList.FindByName(leaderName, ref bot.entityList.allShips);
            //if(leaderEntity == null) {
            //    if(lookForLeaderState == LookForLeaderState.None) {
            //        lostLeaderInGal = bot.currentLocation!.name!;
            //        lookForLeaderState = LookForLeaderState.ProbablyWarped;
            //    }
            //    if(lookForLeaderState == LookForLeaderState.ProbablyWarped) {
            //        // Get wormhole within 500 distance of last leader position
            //        var wormhole = bot.entityList.GetNearest(bot.entityList.wormholes, leaderLastPosition, 500);
            //        if(wormhole != null) {
            //            LogAction("Checking if leader warped through " + wormhole.name);
            //            // Leader likely warped through this wormhole
            //            checkingGalForLeader = true;
            //            bot.TryUseSpeedUp(wormhole);
            //            bot.WarpThrough(wormhole);
            //        } else {
            //            lookForLeaderState = LookForLeaderState.ProbablyDocked;
            //        }
            //    } else if(lookForLeaderState == LookForLeaderState.ProbablyDocked) {
            //        var station = bot.entityList.GetNearest(bot.entityList.bases, leaderLastPosition, 500);
            //        if(station != null) {
            //            // Wait for leader to undock
            //            LogAction("Waiting for leader to undock");
            //        } else {
            //            lookForLeaderState = LookForLeaderState.LeaderMoved;
            //        }
            //    } else if(lookForLeaderState == LookForLeaderState.LeaderMoved) {
            //        string targetGal = "";
            //        // Search through other bot clients to find leader
            //        lock(Program.bots) {
            //            foreach(var bot in Program.bots) {
            //                if(bot.playerEntity != null && bot.playerEntity.name == leaderName) {
            //                    targetGal = bot.currentLocation!.name!;
            //                }
            //            }
            //        }
            //        if(targetGal == "" || targetGal == bot.currentLocation!.name)
            //            lookForLeaderState = LookForLeaderState.ProbablyLoggedOff;
            //        else {
            //            LogAction("Catching up to leader position");
            //            bot.SetPathTo(targetGal);
            //            bot.TraversePath();
            //        }
            //    } else if(lookForLeaderState == LookForLeaderState.ProbablyLoggedOff) {
            //        LogAction("Waiting for leader to log in");
            //    }
            //    return;
            //}
            if(leaderEntity == null) return;
            leaderLastPosition = leaderEntity.position;

            bool hasLootTarget = false;
            bool moved = false;
            if(scoopLoots) {
                hasLootTarget = bot.ScoopLoot(combatDistance, out moved, true, null, leaderEntity.position);
                if(hasLootTarget) state = State.Combat;
            }

            switch(role) {
                case Role.None:
                    // Just do nothing
                    break;
                case Role.Tank:
                    break;
                case Role.DPS:
                    if(priorityTargetId != 0) {
                        bot!.combatai!.SetPriorityTarget(priorityTargetId);
                        var priorityTarget = bot.entityList.GetEntityByID(priorityTargetId);
                        if(priorityTarget != null && bot.combatai.Update(!moved, out moved, combatDistance)) state = State.Combat;
                    }
                    break;
                case Role.Healer:
                    break;
                case Role.Engi:
                    break;
                case Role.FC:
                    break;
                case Role.Gunner:
                    break;
                default:
                    break;
            }

            if(state == State.Idle && Vector2.Distance(bot.playerEntity.position, leaderEntity.position) > idleDistance) {
                bot.Autopilot(ref leaderEntity);
                moved = true;
            }else if(state == State.Combat && Vector2.Distance(bot.playerEntity.position, leaderEntity.position) > combatDistance) {
                bot.Autopilot(ref leaderEntity);
                moved = true;
            }

            if(!moved && autoBrake && !bot.IsAutopilotOn() && player.speed > 0) {
                bot.StopShip();
            }
        }
    }
}
