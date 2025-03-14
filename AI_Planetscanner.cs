using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ssbot_6_cs {
    internal class AI_Planetscanner : AI {
        public override string? name => "Scanning planets";
        public bool hasScanner;

        private Galaxy? currentTargetGalaxy;
        private Entity? currentTargetSolarbody;
        private List<uint> unscannedSolarbodies = new();
        private List<uint> scannedSolarbodies = new();
        private List<string> ignoredSystems = new();

        private GalaxyScanData currentScanData = new();

        public override void CancelCurrentTarget() {
            if(currentTargetGalaxy == null) return;
            ignoredSystems.Add(currentTargetGalaxy.name);
            currentTargetGalaxy = null;
        }

        public class SolarbodyScanData {
            public enum Type { Moon, Planet }
            public Type type;
            public string typeName = "";
            public string name = "";
            public string scanString = "";

            public List<string> contains = new();
        }

        public class GalaxyScanData {
            public string galaxy = "";
            public List<SolarbodyScanData> planetScans = new();
            public float score;
            public float neighbourScore;
            public float totalScore;
        }

        public override void Start(BotInstance bot) {
            base.Start(bot);
            if(bot.inventory.GetItem(Program.PlanetScanners) == null) {
                bot.LogError("Ship does not have planetscanner, can't start scanning planets");
                hasScanner = false;
            } else {
                hasScanner = true;
            }

            GetTargets();

            bot.onSystemChangedAndLoaded += Bot_onSystemChangedAndLoaded;
            bot.gameChat.onNewChatMessage += GameChat_onNewChatMessage;
            bot.onCannotJump += Bot_onCannotJump;
        }

        private void Bot_onCannotJump(string arg1, string arg2) {
            if(currentTargetGalaxy == null) return;
            bot.inaccessibleGalaxies.Add(currentTargetGalaxy.name);
            currentTargetGalaxy = null;
            rescanCooldown = 0;
        }

        private void Bot_onSystemChangedAndLoaded() {
            if(bot.currentLocation != currentTargetGalaxy) return;
            if(bot.currentLocation.ownedBy != null && bot.currentLocation.ownedBy != "") {
                rescanCooldown = 0;
                currentTargetGalaxy = null;
                return;
            }
            GetTargets();
        }

        private void GameChat_onNewChatMessage(GameChat.ChatMessage message) {
            if(message.message.StartsWith("Scan: ")) {
                SolarbodyScanData scan = new();
                if(currentTargetSolarbody.type == Entity.EntityTypes.planet) {
                    scan.type = SolarbodyScanData.Type.Planet;
                } else if(currentTargetSolarbody.type == Entity.EntityTypes.moon) {
                    scan.type = SolarbodyScanData.Type.Moon;
                } else {
                    bot.LogError("Unknown solarbody type: " + currentTargetSolarbody.type);
                    return;
                }
                scan.typeName = scan.type.ToString();
                scan.name = currentTargetSolarbody.name;
                scan.scanString = message.message;
                scannedSolarbodies.Add(currentTargetSolarbody.id);
                unscannedSolarbodies.Remove(currentTargetSolarbody.id);
                currentScanData.planetScans.Add(scan);
                currentTargetSolarbody = null;
            }
        }
        private void GetTargets() {
            if(bot.currentLocation.ownedBy != null && bot.currentLocation.ownedBy != "") {
                rescanCooldown = 0;
                currentTargetGalaxy = null;
                return;
            }
            var solarbodies = bot.entityList.solarbodies;
            unscannedSolarbodies.Clear();
            foreach(var sb in solarbodies) {
                if(sb.type != Entity.EntityTypes.planet && sb.type != Entity.EntityTypes.moon) continue;
                if(sb.name.StartsWith("Comet")) continue;
                unscannedSolarbodies.Add(sb.id);
            }
        }

        private long rescanCooldown;
        public override void Update() {
            base.Update();
            // Get target
            if(currentTargetGalaxy == null) {
                if(Program.time > rescanCooldown) {
                    rescanCooldown = Program.time + 5000;
                    UniverseMap.AstarSearch(bot!.currentLocation!, gal => {
                        if(scannedSystems.Find(s => s.galaxy == gal.name) != null) return true;
                        if(string.IsNullOrEmpty(gal.layer) || gal.layer != "Wild Space") return true;
                        if(gal.ownedBy != null && gal.ownedBy != "") return true;
                        if(gal.explored && gal.planets == 0 && gal.moons == 0) return true;
                        if(bot.inaccessibleGalaxies.Contains(gal.name)) return true;
                        currentTargetGalaxy = gal;
                        currentScanData.galaxy = gal.name;
                        return false;
                    }, ignoredSystems);
                }

                if(currentTargetGalaxy == null) {
                    LogAction("No system to scan");
                    bot.StopSilent();
                }
                return;
            }


            // Go to target
            if(bot.currentLocation != currentTargetGalaxy) {
                LogAction("Moving to [" + currentTargetGalaxy.name + "]");
                bot.SetPathTo(currentTargetGalaxy);
                bot.TraversePath();
                return;
            }

            // Check if has target
            if(currentTargetSolarbody == null) {
                if(unscannedSolarbodies.Count == 0) {
                    // Complete scan
                    if(currentScanData.galaxy != "") scannedSystems.Add(currentScanData);
                    currentScanData = new();
                    scannedSolarbodies.Clear();
                    unscannedSolarbodies.Clear();
                    currentTargetGalaxy = null;
                    SaveScannedSystems();
                    return;
                } else {
                    // Get new target
                    Entity nearest = null;
                    float nearestDistance = 0;
                    bot.entityList.Enumerate(e => { 
                        if(e.type != Entity.EntityTypes.planet && e.type != Entity.EntityTypes.moon) return true;
                        if(!unscannedSolarbodies.Contains(e.id)) return true;
                        var dist = Vector2.SqrDistance(bot.playerEntity.position, e.position);
                        if(nearest == null || dist < nearestDistance) {
                            nearest = e;
                            nearestDistance = dist;
                        }
                        return true;
                    }, bot.entityList.solarbodies);
                    currentTargetSolarbody = nearest;
                }
            }

            // Scan target
            var dist = Vector2.Distance(bot.playerEntity.position, currentTargetSolarbody.position);
            if(dist > 500) {
                LogAction("Flying to [" + currentTargetSolarbody.name + "]");
                bot.Autopilot(currentTargetSolarbody);
            } else {
                LogAction("Scanning [" + currentTargetSolarbody.name + "]");
                bot.SelectTarget(ref currentTargetSolarbody);
                var scanner = bot.inventory.GetItem(Program.PlanetScanners);
                bot.inventory.UseItem(scanner);
            }
        }

        public static List<GalaxyScanData> scannedSystems = new();
        const string path = "data/systemscans.json";
        public static void LoadScannedSystems() {
            scannedSystems.Clear();
            if(!System.IO.File.Exists(path)) return;
            using(var file = File.OpenText(path)) {
                var json = file.ReadToEnd();
                scannedSystems = JsonConvert.DeserializeObject<List<GalaxyScanData>>(json);
                file.Close();
            }
        }
        public static void SaveScannedSystems() {
            var dir = System.IO.Path.GetDirectoryName(path);
            if(!System.IO.Directory.Exists(dir)) {
                System.IO.Directory.CreateDirectory(dir);
            }
            // save with json to "data/systemscans.json"
            using(var file = File.CreateText(path)) {
                var json = JsonConvert.SerializeObject(scannedSystems, Formatting.Indented);
                file.Write(json.ToString());
                file.Close();
            }
        }
    }
}
