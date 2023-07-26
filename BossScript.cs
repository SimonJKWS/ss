namespace ssbot_6_cs {
    internal abstract class BossScript {
        public abstract string name { get; }
        protected BotInstance bot;

        protected List<Inventory.Item>? itemSnapshot;

        public virtual void Start() {
        }
        public virtual void End() { }

        public abstract bool Update();
        public abstract bool IsAvailable();

        public void SetBot(BotInstance bot) => this.bot = bot;

        public static void FillList(ref List<BossScript> list, BotInstance bot) {
            list.Clear();
            //list.Add(new BossScript_Blanco());
            //list.Last().SetBot(bot);

            //list.Add(new BossScript_InfernalTempest());
            //list.Last().SetBot(bot);
        }

        protected void StartTrackingLoot() {
            itemSnapshot = bot.inventory.items.ToList();
        }

        protected void GenerateLootDump() {
            if(itemSnapshot == null) {
                throw new Exception("No item snapshot was generated");
            }
            var delta = bot.inventory.GetAddedItems(itemSnapshot);
            if(delta.Count == 0) {
                throw new Exception("Gained no items?");
            }

            var str = Utils.GenerateLootDumpString(ref delta, bot);
            File.WriteAllText("stats/boss_loot.txt", str);
        }
    }

    internal class BossScript_Blanco: BossScript {
        public override string name => "Blanco";
        private bool reachedBlanco;


        private const string slumberChamberName = "Monochrome Slumber Chamber";
        private const string tintChamberName = "Monochrome Tint Blanc Chamber";
        private const string stationChamberName = "Monochrome Station Chamber";

        private bool slumberChamber;
        private bool tintChamber;
        private bool stationChamber;

        private bool waitForLockout;
        private long waitForLockoutTime;
        private long waitForLootTime;

        public override void Start() {
            bot.onSystemChanged += Bot_onSystemChanged;
            bot.onLockoutAdded += Bot_onLockoutAdded;
            if(bot.currentLocation.name == "Blanco") reachedBlanco = true;
        }

        public override void End() {
            base.End();
            bot.onSystemChanged -= Bot_onSystemChanged;
            bot.onLockoutAdded -= Bot_onLockoutAdded;
        }

        private void Bot_onLockoutAdded(Lockouts.Lockout lockout) {
            waitForLootTime = Program.time + 10 * 1000;
            waitForLockoutTime = 0;
            if(lockout.lockoutGalaxy == slumberChamberName) slumberChamber = true;
            if(lockout.lockoutGalaxy == tintChamberName) tintChamber = true;
            if(lockout.lockoutGalaxy == stationChamberName) stationChamber = true;
        }
        private void Bot_onSystemChanged() {
            if(bot.currentLocation.name == "Blanco") reachedBlanco = true;
            if(bot.currentLocation.name == slumberChamberName || bot.currentLocation.name == tintChamberName || bot.currentLocation.name == stationChamberName) {
                StartTrackingLoot();
            }
            waitForLockout = false;
        }

        public override bool IsAvailable() {
            var blanco = UniverseMap.GetGalaxyByName("Blanco");
            if(blanco == null) return false;
            return !bot.IsLockedOut(slumberChamberName) || !bot.IsLockedOut(tintChamberName) || !bot.IsLockedOut(stationChamberName);
        }

        public override bool Update() {
            if(!reachedBlanco && bot.currentLocation.name != "Blanco") {
                bot.LogAction("Going to blanco");
                bot.SetPathTo("Blanco");
                bot.TraversePath();
                return false;
            }

            void DoStuff(ref bool _bool, string chamberName) {
                if(bot.currentLocation.name != chamberName) {
                    bot.ScoopLoot(3000, out var moved, true);
                    if(!moved) {
                        bot.SetPathTo(chamberName);
                        bot.TraversePath();
                    }
                } else {
                    bot.ScoopLoot(3000, out var moved, true);
                    bot.combatai.Update(!moved, 999999);

                    if(Program.time < waitForLootTime) {
                        bot.LogAction("Making sure all loot is sucked");
                        return;
                    }
                    if(!waitForLockout && bot.entityList.viableTargets.Count == 0) {
                        waitForLockoutTime = Program.time + 10 * 1000;
                    }
                    if(Program.time < waitForLockoutTime) {
                        bot.LogAction("Waiting for lockout message");
                        return;
                    }

                    if(bot.entityList.viableTargets.Count == 0 && bot.entityList.loot.Count == 0 && Program.time > waitForLootTime) {
                        _bool = true;
                        GenerateLootDump();
                    }
                }
            }

            if(!slumberChamber) {
                bot.LogAction("Killing slumber chamber");
                DoStuff(ref slumberChamber, slumberChamberName);
                if(slumberChamber) bot.Log("Murdered slumber chamber");
                return false;
            } else if(!tintChamber) {
                bot.LogAction("Killing tint chamber");
                DoStuff(ref tintChamber, tintChamberName);
                if(tintChamber) bot.Log("Murdered tint chamber");
                return false;
            } else if(!stationChamber) {
                bot.LogAction("Killing station chamber");
                DoStuff(ref stationChamber, stationChamberName);
                if(stationChamber) bot.Log("Murdered station chamber");
                return false;
            } else {
                var r = bot.ScoopLoot(3000, out var moved, true);
                return r;
            }
        }
    }

    internal class BossScript_InfernalTempest: BossScript {
        public override string name => "Infernal Tempest";

        private bool hasReachedInfernalTempest;
        private bool maelstorm;
        private bool scorch;
        private bool infernalConfinement;
        private bool kobaldstein;

        private bool waitForLoot;
        private long waitForLootTime;

        private bool finishing;
        private long finishTime;

        public override bool IsAvailable() {
            var gal = UniverseMap.GetGalaxyByName("Infernal Tempest");
            if(gal == null) return false;

            return !bot.IsLockedOut("Diablo's Inferno") || !bot.IsLockedOut("Scorch") || !bot.IsLockedOut("Infernal Confinement") || !bot.IsLockedOut("Kobaldstein");
        }

        public override void Start() {
            base.Start();
            bot.onSystemChanged += Bot_onSystemChanged;
            bot.onLockoutAdded += Bot_onLockoutAdded; 
            if(bot.currentLocation.name == "Infernal Tempest") {
                hasReachedInfernalTempest = true;
            }
        }

        public override void End() {
            base.End();
            bot.onSystemChanged -= Bot_onSystemChanged;
            bot.onLockoutAdded -= Bot_onLockoutAdded;
        }

        private void Bot_onSystemChanged() {
            waitForLoot = false;
            if(bot.currentLocation.name == "Infernal Tempest") {
                hasReachedInfernalTempest = true;
            }else if(bot.currentLocation.name == "Diablo's Inferno") {
                StartTrackingLoot();
            }else if(bot.currentLocation.name == "Scorch") {
                StartTrackingLoot();
            }else if (bot.currentLocation.name == "Infernal Confinement") {
                StartTrackingLoot();
            }else if(bot.currentLocation.name == "Kobaldstein's Lair") {
                StartTrackingLoot();
            }
        }

        private void Bot_onLockoutAdded(Lockouts.Lockout lockout) {
            if(lockout.lockoutGalaxy == "Maelstorm") maelstorm = true;
            if(lockout.lockoutGalaxy == "Scorch") scorch = true;
            if(lockout.lockoutGalaxy == "Infernal Confinement") infernalConfinement = true;
            if(lockout.lockoutGalaxy == "Kobaldstein's Lair") kobaldstein = true;
        }

        public override bool Update() {
            if(!hasReachedInfernalTempest) {
                bot.SetPathTo("Infernal Tempest");
                bot.TraversePath();
                return false;
            }

            bool hasKeys = bot.inventory.GetItem("Neural Keysyncs") != null;
            bool hasLoot = false;
            bool moved;
            if(!hasKeys && bot.currentLocation.name == "Infernal Tempest") {
                hasLoot = bot.ScoopLoot(10000, out moved, true, e => {
                    var nearestDrone = bot.entityList.GetNearestEntityByType(Entity.EntityTypes.drone, e.position);
                    if(nearestDrone == null) return true;
                    if(Vector2.Distance(nearestDrone.position, e.position) < 50) return false;
                    return true;
                });
            } else {
                hasLoot = bot.ScoopLoot(1000, out moved, true);
            };
            if(hasLoot) {
                bot.combatai.Update(!moved, 10000);
                return false;
            }
            if(!maelstorm) {
                if(bot.currentLocation.name == "Infernal Tempest" && bot.inventory.GetItem("Neural Keysyncs") == null) {
                    bot.combatai.Update(!moved, 10000);
                } else if(bot.currentLocation.name == "Diablo's Inferno") {
                    if(!waitForLoot && bot.entityList.viableTargets.Count == 0) {
                        waitForLootTime = Program.time + 10 * 1000;
                    }

                    if(!hasLoot && bot.entityList.viableTargets.Count == 0 && Program.time > waitForLootTime) {
                        maelstorm = true;
                        GenerateLootDump();
                    }
                } else if(bot.currentLocation.name == "Maelstrom") {
                    if(bot.entityList.viableTargets.Count == 0) {
                        var gate = bot.entityList.FindWormhole("Diablo's Inferno");
                        bot.TryUseSpeedUp(gate);
                        bot.WarpThrough(gate);
                    } else {
                        bot.combatai.Update(!moved);
                    }
                } else if(bot.currentLocation.name != "Infernal Tempest") {
                    bot.SetPathTo("Infernal Tempest");
                    bot.TraversePath();
                } else {
                    var gate = bot.entityList.FindWormhole("Maelstrom");
                    bot.TryUseSpeedUp(gate);
                    bot.WarpThrough(gate);
                }
            }else if(!scorch) {
                if(bot.currentLocation.name == "Infernal Tempest" && bot.inventory.GetItem("Neural Keysyncs") == null) {
                    bot.combatai.Update(!moved, 10000);
                } else if(bot.currentLocation.name == "Scorch") {
                    if(!waitForLoot && bot.entityList.viableTargets.Count == 0) {
                        waitForLootTime = Program.time + 10 * 1000;
                    }

                    if(!hasLoot && bot.entityList.viableTargets.Count == 0 && Program.time > waitForLootTime) {
                        scorch = true;
                        GenerateLootDump();
                    }
                } else if(bot.currentLocation.name != "Infernal Tempest") {
                    bot.SetPathTo("Infernal Tempest");
                    bot.TraversePath();
                } else {
                    var gate = bot.entityList.FindWormhole("Scorch");
                    bot.TryUseSpeedUp(gate);
                    bot.WarpThrough(gate);
                }
            }else if(!infernalConfinement) {
                if(bot.currentLocation.name == "Infernal Tempest" && bot.inventory.GetItem("Neural Keysyncs") == null) {
                    bot.combatai.Update(!moved, 10000);
                } else if(bot.currentLocation.name == "Infernal Confinement") {
                    if(!waitForLoot && bot.entityList.viableTargets.Count == 0) {
                        waitForLootTime = Program.time + 10 * 1000;
                    }

                    if(!hasLoot && bot.entityList.viableTargets.Count == 0 && Program.time > waitForLootTime) {
                        infernalConfinement = true;
                        GenerateLootDump();
                    }
                } else if(bot.currentLocation.name != "Infernal Tempest") {
                    bot.SetPathTo("Infernal Tempest");
                    bot.TraversePath();
                } else {
                    var gate = bot.entityList.FindWormhole("Infernal Confinement");
                    bot.TryUseSpeedUp(gate);
                    bot.WarpThrough(gate);
                }
            }else if(!kobaldstein) {
                if(bot.currentLocation.name == "Infernal Tempest" && bot.inventory.GetItem("Neural Keysyncs") == null) {
                    bot.combatai.Update(!moved, 10000);
                } else if(bot.currentLocation.name == "Kobaldstein's Lair") {
                    if(!waitForLoot && bot.entityList.viableTargets.Count == 0) {
                        waitForLootTime = Program.time + 10 * 1000;
                    }

                    if(!hasLoot && bot.entityList.viableTargets.Count == 0 && Program.time > waitForLootTime) {
                        kobaldstein = true;
                        GenerateLootDump();
                    }
                } else if(bot.currentLocation.name != "Infernal Tempest") {
                    bot.SetPathTo("Infernal Tempest");
                    bot.TraversePath();
                } else {
                    var gate = bot.entityList.FindWormhole("Kobaldstein's Lair");
                    bot.TryUseSpeedUp(gate);
                    bot.WarpThrough(gate);
                }
            } else {
                if(!finishing) {
                    finishing = true;
                    finishTime = Program.time + 10 * 1000;
                }

                if(Program.time > finishTime) {
                    return true;
                }
            }

            return false;
        }
    }
}
