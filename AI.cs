using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ssbot_6_cs {
    internal abstract class AI {
        public abstract string? name { get; }
        public bool paused;
        public BotInstance? bot;
        public Entity player => bot.playerEntity;
        public Galaxy? currentLocation => bot.currentLocation;

        protected Entity targetDebris;
        protected long lastTargetDebrisSetAt;
        protected long lastScoopHoldStartTime;

        public List<string> actionStack { get; private set; } = new();
        
        public void Log(string msg) => bot!.Log(msg);
        public void LogError(string msg) => bot!.LogError(msg);
        public void LogSpecial(string msg) => bot!.LogSpecial(msg);
        // ===== Core
        public virtual void Start(BotInstance bot) {
            this.bot = bot;
            bot.LoadData();
        }
        public virtual void Update() { actionStack.Clear(); }
        public virtual void CancelCurrentTarget() {
            Program.LogError("Cancel not implemented for AI type " + name);
        }
        /// <summary>
        /// Return true if AI can be cleaned up, false if it needs to finish its task before being deleted
        /// </summary>
        /// <returns></returns>
        public virtual bool End() { return true; }
        public string ReadActionStack() => string.Join(", ", actionStack);
        // ===== Internal methods
        public void LogAction(string action) {
            actionStack.Add(action);
        }

        public bool TraversePath() => bot!.TraversePath();
        public void SetPathTo(string destination) => bot!.SetPathTo(destination);

        public bool ScoopLoot(float maxDistance, out bool moved, bool allowMovement = false) {
            moved = false;
            if(targetDebris == null) targetDebris = null;
            if(this.targetDebris != null) {
                this.targetDebris = bot.entityList.GetEntityByID(targetDebris.id);
                if(this.targetDebris == null) {
                    this.targetDebris = null;
                }
            }
            // See if can get new target debris
            if(targetDebris == null || Program.time > lastTargetDebrisSetAt + 2) {
                var nearestDebris = bot.entityList.GetNearestLoot(player.position);
                if(nearestDebris != null && Vector2.Distance(nearestDebris.position, player.position) < maxDistance) {
                    targetDebris = nearestDebris;
                    lastTargetDebrisSetAt = Program.time;
                }
            }
            // Scoop target debris
            if(targetDebris == null) return false;
            // Count other debris within 300 distance of this debris
            var filtered = bot.entityList.GetLootInRange(targetDebris.position, 300);
            var debrisMovingTowardsPlayer = false;
            var directionFromDebrisToPlayer = (targetDebris.position - player.position).normalized;
            var dot = Vector2.Dot(targetDebris.velocity.normalized, directionFromDebrisToPlayer);
            debrisMovingTowardsPlayer = dot > 0.95f;
            if(allowMovement && (bot.entityList.debris.Count > 1 || Program.time > lastTargetDebrisSetAt + 10000 || (targetDebris.speed < 10 && Program.time > lastTargetDebrisSetAt + 1000)) 
                || Vector2.Distance(targetDebris.position, player.position) > 1000) { // Replace 1000 with tractor range
                moved = true;
                bot.TryUseSpeedUp(targetDebris);
                bot.Autopilot(ref targetDebris);
            }
            if(Program.time > lastScoopHoldStartTime + 500 && bot.isScooping) {
                bot.ScoopUnhold();
                Thread.Sleep(50);
            }
            if(!bot.tractorUsedThisFrame) {
                bot.SelectTarget(ref targetDebris);
                bot.Tractor(targetDebris);
            }
            //bot.SelectTarget(0);
            bot.isScooping = true;
            if(Program.time > lastScoopHoldStartTime + 800) {
                bot.ScoopHold();
                lastScoopHoldStartTime = Program.time;
            }
            LogAction("Scooping loot");
            return true;
        }

    }
}
