using System.Diagnostics;
using System.Linq;
namespace ssbot_6_cs {
    internal class AI_DG: AI {
        public override string? name => "DG";
        public enum DgClearMode { Fast, Full, Random }
        public DgClearMode dgClearMode;

        public string targetDG = "";
        private long dgScanCooldown;
        private bool hasReachedNextGate;
        private List<string> queuedSplits = new();
        private List<string> completedSplits = new();
        private string targetSplit = "";
        private bool traverseToNextSplit;
        private bool isInTargetSplit;
        private bool levelCleared;
        private bool hasEnteredDungeon;
        private Entity targetWormhole;
        private bool hasBoss;

        private bool fullClearMode;
        private bool dgStarted;
        private long dgStartTime;
        private long creditsOnStart;
        private int bossesKilled;
        private bool doRepair;
        private bool waitingForRegen;
        private string lastGalaxyVisited = "";
        private DateTime galaxyEnterTime = DateTime.MinValue;
        private readonly TimeSpan idleThreshold = TimeSpan.FromMinutes(1); // 3-minute threshold

        private static object mtxDgStart = new();

        public override void Start(BotInstance bot) {
            base.Start(bot);
            bot.onSystemChanged += Bot_onSystemChanged;
            bot.onSystemChangedAndLoaded += Bot_onSystemChangedAndLoaded;
            bot.onLockoutAdded += Bot_onLockoutAdded;
            bot.onCannotJump += Bot_onCannotJump;
            bot.onRepaired += Bot_onRepaired;
            bot.onWormholeLinkFixed += Bot_onWormholeLinkFixed;
            Bot_onSystemChangedAndLoaded();
            try {
                // If inside a dungeon then find which split we're in and which dungeon it is
                if(bot.isInDungeon) {
                    lock(mtxDgStart) {
                        var targetDungeon = UniverseMap.ResolveCurrentDungeon(currentLocation);
                        if(targetDungeon == null) {
                            LogError("DG start: failed to resolve current dungeon");
                            return;
                        }
                        var targetDungeonGalaxy = UniverseMap.GetGalaxyByName(targetDungeon.name);
                        if(targetDungeonGalaxy != null) {
                            if(GalaxyClaim.IsClaimed(targetDungeonGalaxy, ref GalaxyClaim.dungeons)) {
                                return;
                            }
                        }
                        Log("Resolved current dungeon to: " + targetDungeon.name);
                        bot.insideDungeon = targetDungeon.name;
                        targetDG = bot.insideDungeon;
                        hasEnteredDungeon = true;

                        var currentGalaxy = UniverseMap.GetGalaxyByName(currentLocation.name);
                            while(currentGalaxy != null) {
                            // Count wormholes in this galaxy
                            var wormholes = currentGalaxy.wormholeNames;
                            if(wormholes.Count > 2) {
                                TryQueueSplits(wormholes, currentGalaxy);
                            }
                            currentGalaxy = UniverseMap.GoUpInDungeon(currentGalaxy);
                        }
                        // Get bosses of this dungeon
                        var allSplits = UniverseMap.ResolveDungeonSplits(targetDungeon, out var bosses);
                        // Iterate over bosses to remove locked out bosses
                        List<string> lockedBosses = new();
                        var enumerator = bosses.GetEnumerator();
                        while(enumerator.MoveNext()) {
                            var boss = enumerator.Current;
                            if(bot.IsLockedOut(boss.Key) || bot.IsLockedOut(boss.Value)) {
                                Log("Locked out of boss " + boss);
                                queuedSplits.Remove(boss.Key);
                                completedSplits.Add(boss.Key);
                                lockedBosses.Add(boss.Value);
                            }
                        }
                        if(bosses.Count != 0 && lockedBosses.Count == bosses.Count) {
                            Log("Locked out of all bosses, leaving this DG");
                            targetDG = "";
                            targetSplit = "";
                            queuedSplits.Clear();
                            completedSplits.Clear();
                            hasEnteredDungeon = false;
                            return;
                        }

                        Log("Resolved split queue to: " + string.Join(", ", queuedSplits));
                        if(targetDG == "" && targetSplit == "") {
                            targetDG = "";
                            targetSplit = "";
                            queuedSplits.Clear();
                            completedSplits.Clear();
                            hasEnteredDungeon = false;
                            return;
                        }
                        if(targetDG == "") {
                            //Log("Failed to resolve current dungeon");
                        } else if(bot.entityList.viableTargets.Count == 0) {
                            var currentLevel = UniverseMap.GetDungeonDepthLevel(currentLocation.name);
                            if(currentLevel == 0) CheckSplitCompletion();
                        }
                        if(targetSplit != "") {
                            Log("Target split set to " + targetSplit);
                        }
                        if(targetDG != "") {
                            var dgGal = UniverseMap.GetGalaxyByName(targetDG);
                            claim = GalaxyClaim.Claim(dgGal, bot, ref GalaxyClaim.dungeons);
                        }
                    }
                }
            }catch(Exception e) {
                Program.LogException(e);
            }
        }

        public override bool End() {
            bot.onSystemChanged -= Bot_onSystemChanged;
            bot.onSystemChangedAndLoaded -= Bot_onSystemChangedAndLoaded;
            bot.onLockoutAdded -= Bot_onLockoutAdded;
            bot.onCannotJump -= Bot_onCannotJump;
            bot.onRepaired -= Bot_onRepaired;
            bot.onWormholeLinkFixed -= Bot_onWormholeLinkFixed;
            return base.End();
        }

        public override void CancelCurrentTarget() {
            bot.SetLockout(targetDG, 60 * 60 * 1000);
            targetDG = "";
            targetSplit = "";
            queuedSplits.Clear();
            completedSplits.Clear();
            hasEnteredDungeon = false;
        }

        private void Bot_onWormholeLinkFixed(string obj) {
            if(obj.Contains(targetDG)) {
                var dungeon = UniverseMap.GetDungeonByName(targetDG);
                var rootGalaxy = UniverseMap.GetGalaxyByName(dungeon.rootGalaxy);
                var dungeonGalaxy = UniverseMap.GetGalaxyByName(dungeon.name);
                UniverseMap.RemoveGalaxy(dungeonGalaxy);
                dungeonGalaxy.name = currentLocation.name;
                targetDG = "";
                UniverseMap.Save();
            }
        }
        private void Bot_onRepaired() {
            doRepair = false;
        }
        private void Bot_onCannotJump(string arg1, string arg2) {
            if(arg2.Contains("until nearby enemies are defeated")){
                var gal = UniverseMap.GetGalaxyNameFromWormhole(arg1);
                bot.inaccessibleGalaxies.Remove(gal);
            }
        }

        private void Bot_onSystemChanged() {
            hasReachedNextGate = false;
            levelCleared = false;
        }

        private void Bot_onSystemChangedAndLoaded() {
            if (currentLocation.name != lastGalaxyVisited && !bot.dumpLoots)
            {
                lastGalaxyVisited = currentLocation.name;
                galaxyEnterTime = DateTime.UtcNow;
            }
                if (currentLocation.name == targetSplit) {
                traverseToNextSplit = false;
                isInTargetSplit = true;
            }
            if(currentLocation.name == targetDG) {
                hasEnteredDungeon = true;
                if(!dgStarted) {
                    dgStarted = true;
                    dgStartTime = Program.time;
                    creditsOnStart = bot.GetCredits();
                }
            }
            if(!bot.isInDungeon || bot.insideDungeon != targetDG) return;
            // If more than two wormholes then it's a split
            var wormholeCount = bot.entityList.wormholes.Count;
            var currentDGLevel = UniverseMap.GetDungeonDepthLevel(currentLocation.name);
            if(wormholeCount > 2) {
                var wormholes = bot.entityList.wormholes.Select(x => x.name).ToList();
                TryQueueSplits(wormholes, currentLocation);
            }
        }
        private void Bot_onLockoutAdded(Lockouts.Lockout obj) {
            if(targetWormhole != null && obj.lockoutGalaxy == UniverseMap.GetGalaxyNameFromWormhole(targetWormhole.name)) {
                var currentSplit = UniverseMap.ResolveCurrentDungeonSplit(currentLocation);
                if(targetSplit != "" && currentSplit == targetSplit) {
                    queuedSplits.Remove(targetSplit);
                    bot.SetLockout(targetSplit, obj.lockoutTime);
                    targetSplit = "";
                    Log("??? Target split is locked out");
                    if(queuedSplits.Count > 0) {
                        targetSplit = queuedSplits.Last();
                        Log("Target split changed to " + targetSplit);
                    }
                } else if(targetSplit == "" && targetDG != "") {
                    DGFinished();
                    return;
                } else if(currentSplit != "") {
                    bot.SetLockout(currentSplit, obj.lockoutTime);
                    queuedSplits.Remove(currentSplit);
                    isInTargetSplit = false;
                    Log("??? Somehow ended up in wrong split");
                } else {
                    LogError("Unhandled error at line 76 in AI_DG");
                    LogError("Target split: " + targetSplit + ", current split: " + UniverseMap.ResolveCurrentDungeonSplit(currentLocation) + ", target DG: " + targetDG);
                }
            }
        }

        private bool IsBotIdle()
        {
            if (currentLocation.name == lastGalaxyVisited && DateTime.UtcNow - galaxyEnterTime > idleThreshold)
            {
                return true;
            }
            return false;
        }

        private void TryQueueSplits(List<string> wormholes, Galaxy fromGalaxy) {
            var currentDGLevel = UniverseMap.GetDungeonDepthLevel(fromGalaxy.name);
            var inDungeon = UniverseMap.GetDungeonByName(bot.insideDungeon);
            if(inDungeon == null) {
                LogError("Failed to resolve current dungeon");
                return;
            }
            var uniqueBossSplits = UniverseMap.ResolveDungeonSplits(inDungeon, out var _);
            foreach(var item in wormholes) {
                var thisGateLevel = UniverseMap.GetDungeonDepthLevel(item);
                var galName = UniverseMap.GetGalaxyNameFromWormhole(item);
                if(!uniqueBossSplits.Contains(galName)) continue;
                if(completedSplits.Contains(galName) || queuedSplits.Contains(galName)) continue;
                if(thisGateLevel > currentDGLevel || thisGateLevel == -1) continue;
                if(bot.IsLockedOut(galName)) continue;
                queuedSplits.Add(UniverseMap.GetGalaxyNameFromWormhole(item));
            }
            if(targetSplit == "") {
                targetSplit = queuedSplits[Random.Shared.Next(0, queuedSplits.Count)];
            }
        }

        public override void Update() {
            if(bot.combatai == null) {
                return;
            }
            base.Update();
            // Check shieldpercent, if low then wait and regen
            if(!bot.isCurrentSystemLoaded) return;
            claim?.RefreshClaim();
            if(bot.IsDead) {
                LogAction("Dead");
                bot.StopShip();
                return;
            }
            
            if(bot.isInDungeon && bot.shieldPercent < 0.3f && 
                (bot.previousLocation == null ||
                UniverseMap.GetDungeonDepthLevel(currentLocation?.name!) < UniverseMap.GetDungeonDepthLevel(bot.previousLocation?.name!))) {
                bool scoopedLoot = bot.ScoopLoot(2000, out var _, true); // Die for loot
                if(scoopedLoot) return;
                // Retreat
                waitingForRegen = true;
                if(bot.needRepair) doRepair = true;

                LogAction("Retreating");
                // Find previous level
                string highestName = "";
                int highestLevel = 0;
                foreach(var item in bot.entityList.wormholes) {
                    var thisLevel = UniverseMap.GetDungeonDepthLevel(item.name);
                    if(thisLevel != -1) {
                        highestName = item.name;
                        break;
                    }
                    if(thisLevel > highestLevel) {
                        highestLevel = thisLevel;
                        highestName = item.name;
                    }
                }
                if(highestName == "") {
                    LogAction("Unable to find previous wormhole");
                } else {
                    Entity wormhole = bot.entityList.FindWormhole(highestName);
                    if(wormhole == null) wormhole = bot.entityList.FindWormhole(UniverseMap.GetGalaxyNameFromWormhole(highestName));
                    if(wormhole == null) {
                        LogAction("Unable to find previous wormhole");
                    } else {
                        bot.Unstop();
                        bot.WarpThrough(wormhole);
                        return;
                    }
                }
            }else if(bot.isInDungeon && bot.shieldPercent < 0.7f) {
                waitingForRegen = true;
            }
            if (waitingForRegen)
            {
                LogAction("Waiting for shield regen");
                if (bot.shieldPercent > 0.9f) waitingForRegen = false;
                ScoopLoot(5000, out var moved, true);
                var a = bot.combatai.Update(!moved, !moved, out moved);
                if (!moved) bot.StopShip();
                var regenTweak = bot.inventory.GetItem(Program.ShieldRegenTweakGenNames);

                if (regenTweak != null && !bot.inventory.IsItemOnCooldown(regenTweak.name))
                {
                    bot.inventory.UseItem(regenTweak);
                }
                return;
            }
           
            if (bot.isInDungeon) //Equip Combat Aura if In DG
            {
                var combatAura = bot.inventory.GetItem(Program.DPEAuraNames);
                if (combatAura == null)
                {
                    return;
                }
                if (!combatAura.isEquipped)
                {
                    bot!.inventory.UseItem(combatAura);
                    Thread.Sleep(1000);
                    // If the aura is still not equipped, then UseItem() is toggling it
                    if (!combatAura.isEquipped)
                    {
                        return; // Prevent looping
                    }
                }
            }

            if (!bot.isInDungeon) // Equip Travel Aura if not in DG
            {
                var TravelAura = bot.inventory.GetItem(Program.TravelAuraNames);
                if (TravelAura == null)
                {
                    return;
                }
                if (!TravelAura.isEquipped)
                {
                    bot!.SendKey('7');
                    Thread.Sleep(1000);// Allow status update
                    // If the aura is still not equipped, then UseItem() is toggling it
                    if (!TravelAura.isEquipped)
                    {
                        return; // Prevent looping
                    }
                }
            }

            if (bot.shieldPercent < 0.9f)
            {
                var regenTweak = bot.inventory.GetItem(Program.ShieldRegenTweakGenNames);

                if (regenTweak != null && !bot.inventory.IsItemOnCooldown(regenTweak.name))
                {
                    bot.inventory.UseItem(regenTweak);
                }
            }


            if (IsBotIdle())
            {
                LogAction("**BOT IDLE**");
                if (bot.playerEntity.speed < 2)
                {
                    bot.Unstop();
                }
                
            }

            if (bot.dumpLoots) {
                LogAction("Asked to dump loots");
                bot.BringLootsHome();
                return;
            }

            if (player.hullUsed > player.hullMax - 50) {
                bot.BringLootsHome();
                return;
            }
            if(doRepair) {
                if(bot.Repair()) {
                    doRepair = false;
                    bot.needRepair = false;
                }
                return;
            }

            if(currentLocation.name == targetSplit) {
                traverseToNextSplit = false;
                isInTargetSplit = true;
            }
            if(currentLocation.name == targetDG) {
                hasEnteredDungeon = true;
                if(!dgStarted) {
                    dgStarted = true;
                    dgStartTime = Program.time;
                    creditsOnStart = bot.GetCredits();
                }
            }

            if(bot.IsDocked()) {
                bot.Undock();
                return;
            }

            if(targetDG == "" && Program.time > dgScanCooldown) {
                LogAction("Searching for DG");
                dgScanCooldown = Program.time + 60000;
                targetDG = UniverseMap.GetNearestDungeon(currentLocation, bot.botSettings.dgDfRange, bot, out bot.galaxyClaim);
                if(targetDG != "") Log("Target DG set to " + targetDG);
            }
            if(targetDG == "") {
                LogAction("No available dungeons");
                ScoopLoot(2000, out var _, true);
                bot.StopShip();
                return;
            }
            // If not in the correct dungeon then go there
            if(bot.insideDungeon == "" || bot.insideDungeon != targetDG || !hasEnteredDungeon) {
                LogAction("Moving to " + targetDG);
                if(!bot.isInDungeon) {
                    if(!SetPathTo(targetDG)) {
                        bot.inaccessibleGalaxies.Add(targetDG);
                        targetDG = "";
                        dgScanCooldown = 0;
                        return;
                    }
                    TraversePath();
                    //ScoopLoot(1000, out var _, false);
                } else {
                    if(fullClearMode) {
                        if(!ScoopLoot(2000, out var _, true)) if(!bot.combatai.Update(true, true, out var _)) {
                                SetPathTo(targetDG);
                                TraversePath();
                            }
                    } else {
                        var a = ScoopLoot(2000, out var _, true);
                        bot.combatai.Update(false, false, out var _);
                        if(!a) {
                            SetPathTo(targetDG);
                            TraversePath();
                        }
                    }
                }
                return;
            }
            targetWormhole = null;
            // Check if target split is not null, if not then this gate will be priority
            if(targetSplit != "" && !isInTargetSplit) {
                bot.Unstop();
                if(!bot.isInDungeon) {
                    SetPathTo(targetSplit);
                    TraversePath();
                    ScoopLoot(1000, out var _, false);
                } else {
                    // Reach next wormhole
                    var target = bot.entityList.FindWormhole(targetSplit);
                    if(!hasReachedNextGate && target != null) {
                        LogAction("Reaching next gate");
                        var a = ScoopLoot(1500, out var _, true);
                        bot.combatai.Update(false, false, out var _);
                        //bot.TryUseSpeedUp(target);
                        if(!a) bot.Autopilot(ref target);
                        if(Vector2.Distance(player.position, target.position) < 200) hasReachedNextGate = true;
                    } else {
                        if(fullClearMode) {
                            if(!ScoopLoot(2000, out var _, true)) if(!bot.combatai.Update(true, true, out var _)) {
                                    SetPathTo(targetSplit);
                                    TraversePath();
                                }
                        } else {
                            var a = ScoopLoot(2000, out var _, true);
                            bot.combatai.Update(target?.IsGateLocked ?? false, target?.IsGateLocked ?? false, out var _);
                            if(!a && (!target?.IsGateLocked ?? true)) {
                                SetPathTo(targetSplit);
                                TraversePath();
                            }
                        }
                    }
                }
                LogAction("Moving to target split: " + targetSplit);
                return;
            }
            if(targetWormhole == null) {
                var thisLevel = UniverseMap.GetDungeonDepthLevel(currentLocation.name);
                if(thisLevel != 0) {
                    foreach(var item in bot.entityList.wormholes) {
                        var thisGateLevel = UniverseMap.GetDungeonDepthLevel(item.name);
                        if(thisGateLevel > thisLevel || thisGateLevel == -1) continue;
                        targetWormhole = item;
                        break;
                    }
                } else {
                    traverseToNextSplit = true;
                    hasReachedNextGate = true; // If boss level then don't travel to next gate
                    foreach(var item in bot.entityList.wormholes) {
                        var thisGateLevel = UniverseMap.GetDungeonDepthLevel(item.name);
                        if(thisGateLevel < thisLevel) continue;
                        targetWormhole = item;
                        break;
                    }

                    if(bot.insideDungeon == targetDG) {
                        var dungeon = UniverseMap.GetDungeonByName(targetDG);
                        targetWormhole = bot.entityList.FindWormhole(dungeon!.rootGalaxy);
                    }
                }
            }
            if(targetWormhole == null) {
                LogAction("Failed to find next wormhole");
                if(!ScoopLoot(5000, out var _, true)) bot.combatai.Update(false, false, out var _);
                if(targetSplit != "") {
                    SetPathTo(targetSplit);
                    if(TraversePath()) bot.StopShip();
                } else {
                    bot.StopShip();
                }
                return;
            }
            // If gate not reached yet then move to it
            if(!hasReachedNextGate)
            {
                LogAction("Reaching next gate");
                bot.Unstop();
                var a = ScoopLoot(1500, out var moved, true);
                bot.combatai.Update(false, false, out var _);
                //bot.TryUseSpeedUp(targetWormhole);
                if(!moved) bot.Autopilot(ref targetWormhole);
                if(Vector2.Distance(player.position, targetWormhole.position) < MathF.Max(200, player.size / 2 )) hasReachedNextGate = true;
                return;
            } else {
                var shipRange = UniverseMap.GetDungeonDepthLevel(currentLocation.name) == 0 ? 10000 : 2000;
                // Count dg mobs, if zero and no loot then can move to next level
                List<Entity> viableTargets = bot.entityList.viableTargets;
                List<Entity> irradiatedShips = bot.entityList.irradiatedShips;
                bot.entityList.FilterByRange(ref viableTargets, player.position, shipRange);
                bot.entityList.FilterByRange(ref irradiatedShips, player.position, shipRange);

                var weaponItem = bot.inventory.GetItem(Program.MainWeapons);
                if(weaponItem == null) {
                    foreach(var item in irradiatedShips) {
                        viableTargets.Remove(item);
                    }
                    irradiatedShips.Clear();
                }

                bool noMobs = viableTargets.Count == 0 && irradiatedShips.Count == 0;
                float maxRange = UniverseMap.GetDungeonDepthLevel(currentLocation.name) == 0 ? 5000 : 2000;
                bool noLoot = bot.entityList.CountDebrisInRange(maxRange) == 0;


                var totalMobs = viableTargets.Count + irradiatedShips.Count;
                bool canProgress = true;
                if(fullClearMode) {
                    if(!noMobs || !noLoot) canProgress = false;
                } else {
                    if(!noLoot || viableTargets.Count > 1 || (UniverseMap.GetDungeonDepthLevel(currentLocation.name) == 0 && !noMobs)) canProgress = false;
                }
                if(canProgress) {
                    if(!levelCleared) {
                        // If last level and no splits left then dg finished
                        var currentLevel = UniverseMap.GetDungeonDepthLevel(currentLocation.name);
                        if(currentLevel == 0 && queuedSplits.Count == 0) {
                            DGFinished();
                            return;
                        }
                        // Set lockout for split or entire dungeon if there are no splits
                        if(currentLevel == 0) {
                            CheckSplitCompletion();
                        }
                        levelCleared = true;
                    }
                    bot.combatai.Update(false, false, out var _, 2000);
                    if(traverseToNextSplit) {
                        if(targetSplit == "") {
                            if(queuedSplits.Count > 0) {
                                targetSplit = queuedSplits.Last();
                            } else {
                                DGFinished();
                            }
                        }
                        if(targetSplit != "") {
                            LogAction("Moving to next split: " + targetSplit);
                            SetPathTo(targetSplit);
                            TraversePath();
                        }
                        return;
                    } else {
                        LogAction("Moving to next level");
                        //bot.TryUseSpeedUp(targetWormhole); // watch this shit (issue1)

                        bot.WarpThrough(targetWormhole);
                        //if(Vector2.Distance(player.position, targetWormhole.position) < 100) bot.StopShip();
                    }
                } else {
                    LogAction("Killing and pillaging");
                    var a = ScoopLoot(maxRange, out var moved, true);
                    var b = false;
                    var currentDgLevel = UniverseMap.GetDungeonDepthLevel(currentLocation);
                    if(moved) b = bot.combatai.Update(false, false, out moved, maxRange);
                    else {
                        if(currentDgLevel == 0 && viableTargets.Count != 0 && viableTargets.Count <= 2 && Vector2.Distance(player.position, targetWormhole.position) > 200) {
                            b = true;
                            bot.combatai.Update(true, true, out moved);
                            //bot.Autopilot(ref targetWormhole);
                            //bot.TryUseSpeedUp(targetWormhole);
                        } else {
                            b = bot.combatai.Update(true, true, out moved, maxRange);

                            if(bot.combatai is CombatAI_FC) {
                                var nearestTarget = bot.entityList.GetNearest(viableTargets, player.position, 3000);
                                if(currentDgLevel == 0 && nearestTarget != null) {
                                    bot.Autopilot(ref nearestTarget);
                                    bot.TryUseSpeedUp(nearestTarget);
                                }
                            }
                        }
                    }
                }
            }
            //ScoopLoot(1500, out var _, true);
        }

        private void CheckSplitCompletion() {
            if(targetSplit != "") {
                completedSplits.Add(targetSplit);
                bot.SetLockout(targetSplit, 60 * 60);
                Program.globalLockouts.SetLockout(targetSplit, 30 * 60);
                bot.SaveData(player.name);
                Program.SaveData();

                Log("Finished split " + targetSplit);
                queuedSplits.Remove(targetSplit);
                if(queuedSplits.Count > 0) {
                    targetSplit = queuedSplits[^1];
                    isInTargetSplit = false;
                    traverseToNextSplit = true;
                    queuedSplits.RemoveAt(queuedSplits.Count - 1);
                } else {
                    targetSplit = "";
                }
            } else {
                bot.SetLockout(targetDG, 60 * 60);
                Program.globalLockouts.SetLockout(targetDG, 30 * 60);
                bot.SaveData(player.name);
                Program.SaveData();
                DGFinished();
            }
        }

        private void DGFinished() {
            Log("Finished dungeon " + targetDG);
            var dungeon = UniverseMap.GetDungeonByName(targetDG);
            if(!dungeon.isFullyExplored) {
                lock(UniverseMap.mtx) {
                    if(dungeon != null) {
                        dungeon.isFullyExplored = true;
                    }
                }
                UniverseMap.Save();
            }
            Program.globalLockouts.SetLockout(targetDG, 30 * 60);
            bot.lockouts.SetLockout(targetDG, 60 * 60);
            queuedSplits.Clear();
            completedSplits.Clear();
            targetDG = "";
            hasEnteredDungeon = false;
            traverseToNextSplit = false;
            isInTargetSplit = false;
            if(bot.needRepair) doRepair = true;
            if(claim != null) GalaxyClaim.Unclaim(claim.galaxy, ref GalaxyClaim.dungeons);
        }
    }
}
