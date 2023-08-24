using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ssbot_6_cs {
    internal class BotSettings {
        [JsonIgnore] public BotInstance bot;
        public Vector2 dgDfRange = new(130, 200);
        public List<string> dgLayers = new() { "EarthForce Space" };

        public string ai = "";
        public string combatAi = "";
        public AI_Assist.Role squadRole = AI_Assist.Role.DPS;

        public string focusElec = "";
        public string focusHeal = "";

        private const string BOT_SETTINGS_FOLDER = "Bot Settings";

        public bool HasSettings() {
            var path = System.IO.Path.Combine(BOT_SETTINGS_FOLDER, bot.selectedCharacter + ".json");
            return System.IO.File.Exists(path);
        }

        public void Generate() {
            if(!System.IO.Directory.Exists(BOT_SETTINGS_FOLDER)) {
                System.IO.Directory.CreateDirectory(BOT_SETTINGS_FOLDER);
            }
            var path = System.IO.Path.Combine(BOT_SETTINGS_FOLDER, bot.selectedCharacter + ".json");

            var jsonsettings = new JsonSerializerSettings();
            jsonsettings.PreserveReferencesHandling = PreserveReferencesHandling.None;
            jsonsettings.ReferenceLoopHandling = ReferenceLoopHandling.Ignore;

            var json = Newtonsoft.Json.JsonConvert.SerializeObject(this, Formatting.Indented, jsonsettings);
            System.IO.File.WriteAllText(path, json);
        }
        public void Save() {
            var path = System.IO.Path.Combine(BOT_SETTINGS_FOLDER, bot.selectedCharacter + ".json"); 
            var json = Newtonsoft.Json.JsonConvert.SerializeObject(this, Newtonsoft.Json.Formatting.Indented);
            System.IO.File.WriteAllText(path, json);
        }
        public void Load() {
            var path = System.IO.Path.Combine(BOT_SETTINGS_FOLDER, bot.selectedCharacter + ".json");
            if(!System.IO.File.Exists(path)) return;
            var json = System.IO.File.ReadAllText(path);
            var settings = Newtonsoft.Json.JsonConvert.DeserializeObject<BotSettings>(json);
            this.dgDfRange = settings.dgDfRange;
            this.dgLayers = settings.dgLayers;
            this.ai = settings.ai;
            this.combatAi = settings.combatAi;
            this.squadRole = settings.squadRole;
            this.focusElec = settings.focusElec;
            this.focusHeal = settings.focusHeal;

            // Get AI type from string
            var aiType = Type.GetType(ai);
            if(aiType == null) {
                if(ai != "") bot.LogError($"Could not find AI type [{ai}]");
            } else {
                // Invoke bot.SetAI
                var setAiMethod = typeof(BotInstance).GetMethod("SetAI");
                setAiMethod = setAiMethod.MakeGenericMethod(aiType);
                setAiMethod.Invoke(bot, null);
            }
            // Get combat AI type from string
            var combatAiType = Type.GetType(combatAi);
            if(combatAiType == null) {
                if(combatAi != "") bot.LogError($"Could not find combat AI type [{combatAi}]");
            } else {
                // Invoke bot.SetCombatAI
                var setCombatAiMethod = typeof(BotInstance).GetMethod("SetCombatAI");
                setCombatAiMethod = setCombatAiMethod.MakeGenericMethod(combatAiType);
                setCombatAiMethod.Invoke(bot, null);
            }
        }
    }
}
