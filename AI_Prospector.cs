using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ssbot_6_cs {
    internal class AI_Prospector : AI {
        public static List<long> ProspectTimestamps { get; private set; } = new();
        public static void UpdateProspectTimestamps() {
            // Delete older than 1h
            lock(ProspectTimestamps) {
                ProspectTimestamps.RemoveAll(e => e < Program.time - 60 * 60 * 1000);
            }
        }

        public override string? name => "Prospector";
        private List<string> availableResources = new();
        private List<string> extractedResources = new();
        private bool ok;
        private Galaxy? targetGalaxy;

        private List<string> resourcesOnTarget = new();
        private uint targetSolarbodyId;
        private List<uint> scannedSolarbodies = new();
        private List<uint> unscannedSolarbodies = new();

        private bool isSystemScanned;
        private bool isTargetScanned;
        private long breakTime;
        private bool isEscaping;
        private long minEscapeTime;
        private int scanFails;
        private bool waitingForScanToFinish;

        public override void Start(BotInstance bot) {
            base.Start(bot);
            ok = true;
            // Check if ship contains necessary equipment
            var systemScanner = bot.inventory.GetItem(Program.SystemScanners);
            var surfaceScanner = bot.inventory.GetItem(Program.SurfaceScanners);
            var prospectorBeam = bot.inventory.GetItem(Program.ProspectorBeams);
            if(systemScanner == null) {
                LogError("Can't start prospecting with no system scanner");
                ok = false;
                return;
            }
            if(surfaceScanner == null) {
                LogError("Can't start prospecting with no surface scanner");
                ok = false;
                return;
            }
            if(prospectorBeam == null) {
                LogError("Can't start prospecting with no prospector beam");
                ok = false;
                return;
            } else {
                if(!prospectorBeam.isEquipped) {
                    bot.inventory.UseItem(prospectorBeam);
                }
            }

            bot.gameChat.onNewChatMessage += OnNewChatMessage;
            bot.onSystemChanged += Bot_onSystemChanged;
            bot.onSystemChangedAndLoaded += Bot_onSystemChangedAndLoaded;
            bot.onCannotJump += Bot_onCannotJump;

            Bot_onSystemChangedAndLoaded();
        }
        public override bool End() {
            bot.gameChat.onNewChatMessage -= OnNewChatMessage;
            bot.onSystemChanged -= Bot_onSystemChanged;
            bot.onSystemChangedAndLoaded -= Bot_onSystemChangedAndLoaded;
            bot.onCannotJump -= Bot_onCannotJump;
            return base.End();
        }

        public override void CancelCurrentTarget() {
            if(targetGalaxy != null) {
                bot.inaccessibleGalaxies.Add(targetGalaxy.name);
                targetGalaxy = null;
            } else {
                Log("Nothing to cancel");
            }
        }

        private void OnNewChatMessage(GameChat.ChatMessage message) {
            if(targetGalaxy == null) return;
            if(message.message.Contains("Scanning [")){
                waitingForScanToFinish = true;
            }
            if (message.message.Contains("Prospectable nodes detected in scan of") && message.message.Contains(targetGalaxy.name))
            {
                // Extract resources from string, resources start after the last : and are separated by comma
                var resources = message.message.Split(':').Last().Split(',');
                foreach (var resource in resources)
                {
                    var res = resource.Trim();
                    res = res.TrimEnd('.');
                    res = res.TrimStart('[').TrimEnd(']');
                    if (res == "") continue;
                    availableResources.Add(res);
                }
                // Remove ignored resources from available resources
                foreach (var ignoredResource in Program.IgnoredProspectableNodes)
                {
                    availableResources.RemoveAll(e => e.Contains(ignoredResource));
                }
                availableResources.Remove(".");
                isSystemScanned = true;
                waitingForScanToFinish = false;
                return;
            }
            if (message.message.Contains("Nothing detected in scan") || message.message.Contains("Droppable items on Comet")) {
                isTargetScanned = true;
            }
            if(message.message.Contains("Scanning failed")) {
                isEscaping = true;
                minEscapeTime = Program.time + 10 * 1000;
                waitingForScanToFinish = false;
            }
            if(message.message.Contains("You must target")) {
                scanFails++;
                if(scanFails > 10) {
                    var targetEntity = bot.entityList.GetEntityByID(targetSolarbodyId);
                    LogError("Too many scan fails, aborting scan of " + targetEntity?.name);
                    scannedSolarbodies.Add(targetSolarbodyId);
                    unscannedSolarbodies.Remove(targetSolarbodyId);
                    targetSolarbodyId = 0;
                }
            }
            if(message.message.Contains("Prospectable Nodes on")) {
                // Extract resources from string, resources start after the last : and are separated by comma
                var resources = message.message.Split(':').Last().Split(',');
                foreach(var resource in resources) {
                    var res = resource;
                    if(resource.Contains(" of ")) {
                        // Get string after " of "
                        res = resource.Split(" of ").Last().Trim();
                    }
                    res = res.Trim();
                    res = res.TrimEnd('.');
                    if(res == "") continue;
                    resourcesOnTarget.Add(res);
                }
                // Remove ignored resources
                foreach(var ignoredResource in Program.IgnoredProspectableNodes) {
                    resourcesOnTarget.RemoveAll(e => e.Contains(ignoredResource));
                }
                resourcesOnTarget.Remove(".");

                isTargetScanned = true;
            }

            if(message.message.Contains("No prospectable resources on")) {
                TargetExtracted();
            }
        }

        private void Bot_onSystemChanged() {
        }

        private void Bot_onSystemChangedAndLoaded() {
            unscannedSolarbodies.Clear();
            // Get IDs of all stars, planets and moons
            bot.entityList.Enumerate(e => {
                if(e.name.Contains("Comet-")) return true;
                unscannedSolarbodies.Add(e.id);
                return true;
            }, bot.entityList.stars, bot.entityList.planets, bot.entityList.moons);
        }


        private void Bot_onCannotJump(string wh, string msg) {
            if(UniverseMap.GetGalaxyNameFromWormhole(wh) == targetGalaxy.name) {
                targetGalaxy = null;
            }
        }

        private void TargetExtracted() {
            foreach(var resource in resourcesOnTarget) {
                availableResources.Remove(resource);
                extractedResources.Add(resource);
            }
            resourcesOnTarget.Clear();
            isTargetScanned = false;
            targetSolarbodyId = 0;
        }
        private void SystemProspected() {
            if(extractedResources.Count > 0) Log("Extracted resources in " + targetGalaxy.name + ": " + string.Join(", ", extractedResources));
            targetGalaxy.prospectingCooldown = Program.time + Program.ProspectingCooldown;
            UniverseMap.Save();
            GalaxyClaim.Unclaim(targetGalaxy, ref GalaxyClaim.prospecting);
            targetGalaxy = null;
            resourcesOnTarget.Clear();
            extractedResources.Clear();
            availableResources.Clear();
            unscannedSolarbodies.Clear();
            scannedSolarbodies.Clear();
            targetSolarbodyId = 0;
            isSystemScanned = false;
            lock(ProspectTimestamps) {
                ProspectTimestamps.Add(Program.time);
            }
        }

        private bool Escape() {
            LogAction("Escaping");
            // Move away from any hostiles
            var nearestHostile = bot.entityList.GetNearest(bot.entityList.allShips, player.position, 1500);
            if(nearestHostile == null) {
                if(player.speed > 40) bot.StopShip();
                else bot.Unstop();
                return false;
            }
            var distanceFromGalCenter = player.position.magnitude;
            if(nearestHostile != null && distanceFromGalCenter < 5000) {
                bot.Autopilot(player.position.normalized * 5000);
                return true;
            } else if(nearestHostile != null) {
                var direction = (nearestHostile.position - player.position).normalized;
                bot.Autopilot(-direction * 100000);
                return true;
            }
            return false;
        }

        public override void Update() {
            base.Update();
            if(!ok) {
                LogAction("Invalid equipment - can't run");
                return;
            }
            claim?.RefreshClaim();
            if(!bot.isCurrentSystemLoaded) return;
            // Handle death
            if(bot.IsDead) {
                LogAction("Dead");
                Entity myShip = null;
                bot.entityList.Enumerate(e => {
                    if(e.name == player.name && e.stasisType != 0) {
                        myShip = e;
                        return false;
                    }
                    return true;
                }, bot.entityList.allShips);
                if(myShip == null) {
                    LogAction("Can't find my ship");
                } else {
                    var shipDist = Vector2.Distance(player.position, myShip.position);
                    if(shipDist > 50) {
                        bot.Autopilot(ref myShip);
                    }else if(myShip.stasisType == 2) {
                        bot.DockAt(myShip);
                    }
                }
                bot.StopShip();
                return;
            }
            // Handle low shield
            if(bot.shieldPercent < 0.5f) {
                isEscaping = true;
            }
            if(Program.time < minEscapeTime) {
                Escape();
                return;
            }else if(isEscaping) {
                Escape();
                if(bot.shieldPercent > 0.9f) isEscaping = false;
                return;
            }
            if(bot.dumpLoots) {
                LogAction("Asked to dump loots");
                bot.BringLootsHome();
                return;
            }

            // Handle full inventory
            if(player.hullUsed >= player.hullMax - 3) {
                LogAction("No hull space left");
                bot.BringLootsHome();
                return;
            }else if(bot.IsDocked()) {
                bot.Undock();
                return;
            }
            // Handle break
            if(Program.time < breakTime) {
                LogAction("Taking a break");
                string selectedHomeGalaxy = Program.homeGalaxy;
                if (bot.playerEntity.teamname == "Eminence Front")
                {
                    selectedHomeGalaxy = Program.homeGalaxyEF;
                }
                var homeSystem = UniverseMap.GetGalaxyByName(selectedHomeGalaxy);
                if(homeSystem != null && currentLocation != homeSystem) {
                    LogAction("Going home");
                    bot.SetPathTo(homeSystem.name);
                    bot.TraversePath();
                } else {                   
                        bot.StopShip();
                    }               
                return;
            }
            // Get new target
            if(targetGalaxy == null) {
                targetGalaxy = UniverseMap.GetNearestProspectableGalaxy(currentLocation, bot, bot.inaccessibleGalaxies);
                if(targetGalaxy == null) {
                    // Get random number between 15 and 120
                    int randomMinutes = bot.Random(15, 120);
                    breakTime = Program.time + randomMinutes * 60 * 1000;
                    return;
                }

                claim = GalaxyClaim.FindClaim(targetGalaxy, ref GalaxyClaim.prospecting);
                claim?.RefreshClaim();
            }
            // Check if in the target galaxy
            if(currentLocation != null && currentLocation != targetGalaxy) {
                LogAction("Moving to " + targetGalaxy);
                bot.SetPathTo(targetGalaxy);
                bot.TraversePath();
                return;
            }
            var systemScanner = bot.inventory.GetItem(Program.SystemScanners);
            // Otherwise in target galaxy
            if(!isSystemScanned && unscannedSolarbodies.Count > 5 && (systemScanner.charge >= 1 || waitingForScanToFinish)) {
                LogAction("Scanning system " + targetGalaxy.name);
                if(currentLocation.dangerFactor > 300) {
                    if(Escape()) return;
                }

                // Slow ship down to <50
                if(player.speed > 45) {
                    bot.StopShip();
                    return;
                } else {
                    bot.Unstop();
                }
                LogAction((systemScanner?.charge * 100 ?? 0).ToString("F0") + "%");
                bot.inventory.UseItem(systemScanner);

                // Wait until scan is done
                return;
            }

            if((isSystemScanned || unscannedSolarbodies.Count == 0) && availableResources.Count == 0) {
                SystemProspected();
                return;
            }

            if(targetSolarbodyId == 0) {
                Entity nearest = null;
                double nearestDistance = double.MaxValue;
                bot.entityList.Enumerate(e => {
                    if(!unscannedSolarbodies.Contains(e.id)) return true;
                    var distance = Vector2.Distance(player.position, e.position);
                    if(distance < nearestDistance) {
                        nearest = e;
                        nearestDistance = distance;
                    }
                    return true;
                }, bot.entityList.stars, bot.entityList.planets, bot.entityList.moons);
                if(nearest != null) targetSolarbodyId = nearest.id;
            }

            if(targetSolarbodyId == 0) {
                LogError("No target solarbody found");
                var resourcesStr = string.Join(", ", availableResources.Select(r => r.ToString()));
                //LogError("Failed to extract resources from system: " + resourcesStr);
                SystemProspected();
                return;
            }

            var targetSolarbody = bot.entityList.GetEntityByID(targetSolarbodyId);
            if(targetSolarbody == null) {
                LogError("Target solarbody not found");
                targetSolarbodyId = 0;
                return;
            }
            var dist = Vector2.Distance(player.position, targetSolarbody.position);

            if(!isTargetScanned) {
                LogAction($"Scanning {targetSolarbody.name} ({targetSolarbodyId})");
                float percent = (scannedSolarbodies.Count / unscannedSolarbodies.Count);
                LogAction(percent.ToString("P0"));
                if(dist > bot.surfaceScannerRange * 0.9f) {
                    bot.Autopilot(ref targetSolarbody);
                } else {
                    bot.SelectTarget(ref targetSolarbody);
                    var item = bot.inventory.GetItem(Program.SurfaceScanners);
                    bot.inventory.UseItem(item);
                    if(!targetSolarbody.isVisible && dist < 100) {
                        LogSpecial($"Assuming entity is just invisible: {targetSolarbody.name}({targetSolarbody.id}) in {currentLocation}");
                        scannedSolarbodies.Add(targetSolarbodyId);
                        unscannedSolarbodies.Remove(targetSolarbodyId);
                        targetSolarbodyId = 0;
                    }
                }
                return;
            }else if(resourcesOnTarget.Count == 0) {
                scannedSolarbodies.Add(targetSolarbodyId);
                unscannedSolarbodies.Remove(targetSolarbodyId);
                targetSolarbodyId = 0;
                isTargetScanned = false;
                return;
            }
            var resourcesString = string.Join(", ", resourcesOnTarget.Select(r => r));
            LogAction($"Extracting { resourcesString } from {targetSolarbody.name} ({targetSolarbodyId})");
            if(dist > bot.prospectorTractorRange * 0.95f) {
                bot.Autopilot(targetSolarbody.position);
                return;
            } else if(dist < 0.5f && player.speed > 40f) {
                bot.StopShip();
            } else if(dist < 0.5f) {
                bot.Unstop();
            }

            if(dist <= bot.prospectorTractorRange && (!targetSolarbody.isTractored || player.isTractored)) {
                bot.Tractor(targetSolarbody);
                if(targetSolarbody.type == Entity.EntityTypes.star) {
                    // Stay close to tractor's range
                    bot.Autopilot(targetSolarbody.position + (player.position - targetSolarbody.position).normalized * bot.prospectorTractorRange * 0.9f);
                }
                // Wait for chat message
                return;
            }
        }
    }
}
