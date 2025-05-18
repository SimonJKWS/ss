using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;  // add at top

namespace ssbot_6_cs {
    internal abstract class AI {
        public abstract string? name { get; }
        public bool paused;
        public BotInstance? bot;
        public Entity player => bot.playerEntity;
        public Galaxy? currentLocation => bot.currentLocation;
        protected GalaxyClaim claim { get => bot.galaxyClaim; set { bot.galaxyClaim = value; } }

        
        public void Log(string msg) => bot!.Log(msg);
        public void LogError(string msg) => bot!.LogError(msg);
        public void LogSpecial(string msg) => bot!.LogSpecial(msg);
        // ===== Core
        public virtual void Start(BotInstance bot) {
            this.bot = bot;
            bot.LoadData();
        }
        public virtual void Update()
        {
            //Log($"[DEBUG] AI Running: {name}, Current Task: {bot.ReadActionStack()}");
        }
        public virtual void CancelCurrentTarget() {
            Program.LogError("Cancel not implemented for AI type " + name);
        }
        /// <summary>
        /// Return true if AI can be cleaned up, false if it needs to finish its task before being deleted
        /// </summary>
        /// <returns></returns>
        public virtual bool End() { return true; }
        // ===== Internal methods
        public void LogAction(string action) => bot.LogAction(action);
        // new two-param
        public bool TraversePath() => bot!.TraversePath();
        public bool SetPathTo(string destination) => bot!.SetPathTo(destination);

        public bool ScoopLoot(float maxDistance, out bool moved, bool allowMovement = false) => bot.ScoopLoot(maxDistance, out moved, allowMovement);
    }
}
