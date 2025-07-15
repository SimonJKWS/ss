using System.Text;

namespace ssbot_6_cs {
    internal class AI_Explore: AI {
        public override string? name => "Explorer";

        public string? targetGalaxyName;
        public Galaxy? targetGalaxy;

        private long repathCooldown;
        private short interdictionFails;

        public override void Start(BotInstance bot) {
            base.Start(bot);
            bot.onCannotJump += OnCannotJump;
            bot.onSystemChangedAndLoaded += Explored;
            bot.onWormholeLinkFixed += Fix;
            bot.gameChat.onNewChatMessage += OnNewChatMessage;
            bot.onLockoutAdded += Bot_onLockoutAdded;
        }
        public override bool End() {
            bot.onCannotJump -= OnCannotJump;
            bot.onSystemChangedAndLoaded -= Explored;
            bot.onWormholeLinkFixed -= Fix;
            bot.gameChat.onNewChatMessage -= OnNewChatMessage;
            bot.onLockoutAdded -= Bot_onLockoutAdded;
            return base.End();
        }


        private void Bot_onLockoutAdded(Lockouts.Lockout obj) {
            if(obj.lockoutGalaxy == targetGalaxy) {
                bot.inaccessibleGalaxies.Add(targetGalaxy);
                targetGalaxy = null;
            }
        }

        private void OnCannotJump(string obj, string reason) {
            if(UniverseMap.GetGalaxyNameFromWormhole(obj) == targetGalaxyName) {
                //var gal = UniverseMap.GetGalaxyByName(targetGalaxyName);
                //if(gal != null && !reason.Contains("skill in Warp Navigation")) {
                //    gal.requirements = reason;
                //    UniverseMap.Save();
                //}

                targetGalaxyName = "";
            }
        }

        private void Explored() {
            interdictionFails = 0;
            if(bot!.lastTargetWormhole != "") {
                var galName = UniverseMap.GetGalaxyNameFromWormhole(bot.lastTargetWormhole);
                if(galName == targetGalaxyName && galName != currentLocation!.name) {
                    targetGalaxy = null;
                    targetGalaxyName = "";
                    GalaxyClaim.Unclaim(claim!.galaxy!, ref GalaxyClaim.exploration);
                    var gal = UniverseMap.GetGalaxyByName(galName);
                    if(gal != null) UniverseMap.RemoveGalaxy(gal);
                    var specialWormhole = new Wormhole(bot.lastTargetWormhole);
                    specialWormhole.leadsTo = currentLocation!.name;
                    LogSpecial($"Got tricked into non existing gal [{gal}] from wormhole [{bot.lastTargetWormhole}]");
                    return;
                }
            }
            if(currentLocation!.name != targetGalaxyName) return;
            targetGalaxy = null;
            targetGalaxyName = "";
            GalaxyClaim.Unclaim(claim!.galaxy!, ref GalaxyClaim.exploration);
        }

        private void Fix(string obj) {
            if(targetGalaxyName == UniverseMap.GetGalaxyNameFromWormhole(obj)) {
                targetGalaxy = null;
                targetGalaxyName = "";
            }
        }

        private void OnNewChatMessage(GameChat.ChatMessage message) {
            if(message.message.Contains("under the effect of warp interdiction")) {
                interdictionFails++;
                var targetEntity = bot.GetSelectedTargetEntity();
                if(targetEntity.type == Entity.EntityTypes.wormhole && interdictionFails > 15) {
                    var gal = UniverseMap.GetGalaxyByName(UniverseMap.GetGalaxyNameFromWormhole(targetEntity.name));
                    if(gal != null && gal.name == targetGalaxyName) {
                        targetGalaxy = null;
                        targetGalaxyName = "";
                        bot.inaccessibleGalaxies.Add(gal.name);
                        interdictionFails = 0;
                        GalaxyClaim.Unclaim(claim!.galaxy!, ref GalaxyClaim.exploration);
                    }
                }
            }
        }
        private void IgnoreDueToPath() {
            LogSpecial("Path to " + targetGalaxy.name + " is invalid, ignoring it");
            bot.inaccessibleGalaxies.Add(targetGalaxyName);
            targetGalaxy = null;
            targetGalaxyName = "";
            GalaxyClaim.Unclaim(claim!.galaxy!, ref GalaxyClaim.exploration);
            return;
        }

        public override void Update() {
            base.Update();
            if(!bot!.isCurrentSystemLoaded || bot.IsDead) return;
            if(string.IsNullOrEmpty(targetGalaxyName)) {
                var inaccessibleGalaxies = new List<string>(bot.inaccessibleGalaxies);
                foreach(var bossSystem in Program.bossSystems) {
                    if(!inaccessibleGalaxies.Contains(bossSystem)) inaccessibleGalaxies.Add(bossSystem);
                }
                // Find a galaxy to explore
                targetGalaxy = UniverseMap.GetNearestUnexploredGalaxy(bot!.currentLocation!, bot, inaccessibleGalaxies);
                if (targetGalaxy != null)
                {
                    targetGalaxyName = targetGalaxy.name;

                    // Check if the galaxy name starts with an uppercase letter
                    if (!char.IsUpper(targetGalaxyName[0]))
                    {
                        LogSpecial($"Galaxy name '{targetGalaxyName}' invalid, reselecting...");
                        UniverseMap.RemoveGalaxy(targetGalaxy);
                        targetGalaxy = null;
                        targetGalaxyName = "";
                        return; // Will retry in the next update loop
                    }

                    bot.currentPath = UniverseMap.GetPath(bot!.currentLocation!, targetGalaxy, inaccessibleGalaxies);
                    if (!bot.currentPath.isValid)
                    {
                        IgnoreDueToPath();
                        return;
                    }

                    claim = GalaxyClaim.FindClaim(targetGalaxy, ref GalaxyClaim.exploration);
                    if (claim == null)
                    {
                        claim = GalaxyClaim.Claim(targetGalaxy, bot, ref GalaxyClaim.exploration);
                    }
                }
            }

            if(targetGalaxy != null && bot.GetCurrentSystemName() == targetGalaxy.name && targetGalaxy.explored) {
                targetGalaxy = null;
                targetGalaxyName = "";
                GalaxyClaim.Unclaim(claim!.galaxy!, ref GalaxyClaim.exploration);
            }

            if(targetGalaxy == null) {
                LogAction("No galaxy to explore");
                //bot.paused = true;
                return;
            } else if(bot.GetCurrentSystemName() == targetGalaxy.name) {
                LogAction("Waiting for galaxy to load");
                if(bot.currentLocation != null && bot.currentLocation.explored) {
                    targetGalaxy = null;
                    targetGalaxyName = "";
                    return;
                }
            } else {
                LogAction("Exploring " + targetGalaxy.name);
                claim!.RefreshClaim();
                if(!bot!.currentPath!.isCompleted && bot.currentPath.isValid) {
                    TraversePath();
                    return;
                } else if(bot!.currentPath.isCompleted) {
                    return;
                } else if(!bot.currentPath.isValid) {
                    LogAction("Path is invalid");
                    if(Program.time > repathCooldown) {
                        repathCooldown = Program.time + 10 * 1000;
                        UniverseMap.GetPath(bot.currentLocation, targetGalaxy, bot.inaccessibleGalaxies);
                        if(!bot.currentPath.isValid) {
                            IgnoreDueToPath();
                        }
                    }
                }

                //// Find wormhole with galaxy name in the wormhole name
                //Entity wormhole = bot.entityList.FindWormhole(targetGalaxy.name);

                //if(wormhole == null) {
                //    LogAction("No wormhole to " + targetGalaxy.name);
                //    return;
                //}

                //// If distance to wormhole is less than 100, jump
                //if(bot.playerEntity.Distance(wormhole) < bot.playerEntity.size) {
                //    bot.Jump();
                //    bot.StopShip();
                //} else {
                //    bot.Autopilot(ref wormhole);
                //}
            }

        }
    }
}
