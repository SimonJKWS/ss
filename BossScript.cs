namespace ssbot_6_cs {
    internal abstract class BossScript {
        public abstract string name { get; }
        protected BotInstance? bot;

        protected List<Inventory.Item>? itemSnapshot;
        private bool isTrackingLoot;

        protected class BossData {
            public bool completed;
            public string bossLockoutName = "";
            public string bossGalaxy = "";
        }

        protected abstract Dictionary<string, BossData> bossDataDictionary { get; }

        private bool waitForLoot;
        private long waitForLootTime;

        public virtual void Start() {
            bot!.onLockoutAdded += HandleLockoutsCallback;
            bot!.onSystemChangedAndLoaded += OnSystemChanged;
            //for (int i = 0; i < bossGals!.Count; i++) {
            //    VerifyLockout(bossGals[i].galaxyName, ref bossGals[i].locked);
            //}
            // Enuerate boss gals
            var enumerator = bossDataDictionary!.GetEnumerator();
            while (enumerator.MoveNext()) {
                bossDataDictionary[enumerator.Current.Key].completed = bot.IsLockedOut(enumerator.Current.Value.bossLockoutName);
            }
        }
        public virtual void End() {
            bot!.onLockoutAdded -= HandleLockoutsCallback;
            bot.onSystemChangedAndLoaded -= OnSystemChanged;
        }

        public abstract bool Update();
        public abstract bool IsAvailable();

        public void SetBot(BotInstance bot) => this.bot = bot;

        public static void FillList(ref List<BossScript> list, BotInstance bot) {
            list.Clear();
            //list.Add(new BossScript_Blanco());
            //list.Last().SetBot(bot);

            //list.Add(new BossScript_InfernalTempest());
            //list.Last().SetBot(bot);

            list.Add(new BossScript_Bonnet());
            list.Last().SetBot(bot);
        }

        protected void StartTrackingLoot() {
            itemSnapshot = bot!.inventory.items.ToList();
            isTrackingLoot = true;
        }

        protected void GenerateLootDump() {
            isTrackingLoot = false;
            if (itemSnapshot == null) {
                throw new Exception("No item snapshot was generated");
            }
            var delta = bot.inventory.GetAddedItems(itemSnapshot);
            if (delta.Count == 0) {
                throw new Exception("Gained no items?");
            }

            if (!Directory.Exists("stats")) {
                Directory.CreateDirectory("stats");
            }

            var str = Utils.GenerateLootDumpString(ref delta, bot);
            File.WriteAllText("stats/boss_loot.txt", str);
        }
        protected bool CheckLockouts(Dictionary<string, BossData> bossData) {
            var enumerator = bossData!.GetEnumerator();
            while (enumerator.MoveNext()) {
                if (!bot!.IsLockedOut(enumerator.Current.Value.bossLockoutName)) return true;
            }
            return false;
        }
        protected void HandleLockoutsCallback(Lockouts.Lockout lockout) {
            if (bossDataDictionary!.ContainsKey(lockout.lockoutGalaxy!)) {
                bossDataDictionary[lockout.lockoutGalaxy!].completed = true;
            }
        }
        protected void OnSystemChanged() {
            waitForLoot = false;
            if (isTrackingLoot) GenerateLootDump();
            if (bossDataDictionary!.ContainsKey(bot!.currentLocation!.name!)) {
                StartTrackingLoot();
            }
        }

    }

    /*internal class BossScript_InfernalTempest: BossScript {
        public override string name => "Infernal Tempest";

        private bool hasReachedInfernalTempest;


        private bool finishing;
        private long finishTime;
        private static Dictionary<string, List<PathData>> paths = new() {
            {
                "Diablo",
                new() {
                    new(){
                        previousGalaxy = "Infernal Tempest", requiredKey = "Neural Keysyncs",
                        gateToThisGalaxy = "Maelstrom"
                    },
                    new() {
                        previousGalaxy = "Maelstrom", killEverything = true,
                        gateToThisGalaxy = "Diablo's Inferno"
                    },
                }
            },
            {
                "Scorch",
                new() {
                    new() {
                        previousGalaxy = "Infernal Tempest", requiredKey = "Neural Keysyncs",
                        gateToThisGalaxy = "Scorch"
                    }
                }
            },
            {
                "Kobaldstein",
                new() {
                    new() {
                        previousGalaxy = "Infernal Tempest", requiredKey = "Neural Keysyncs",
                        gateToThisGalaxy = "Kobaldstein's Lair"
                    }
                }
            }
        };

        public override bool IsAvailable() {
            var gal = UniverseMap.GetGalaxyByName("Infernal Tempest");
            if (gal == null) return false;

            return !bot!.IsLockedOut("Diablo's Inferno") || !bot.IsLockedOut("Scorch") || !bot.IsLockedOut("Kobaldstein");
        }

        public override void Start() {
            bot!.onSystemChangedAndLoaded += Bot_onSystemChanged;
            if (bot!.currentLocation!.name == "Infernal Tempest") {
                hasReachedInfernalTempest = true;
            }

            bossGals = new() {
                {"Diablo's Inferno", false },
                {"Scorch", false },
                {"Kobaldstein's Lair", false }
            };

            base.Start();
        }

        public override void End() {
            base.End();
            bot!.onSystemChangedAndLoaded -= Bot_onSystemChanged;

            bot!.combatai!.targetMode = CombatAI.TargetMode.Weakest;
        }

        private void Bot_onSystemChanged() {
            if (bot!.currentLocation!.name == "Infernal Tempest") {
                hasReachedInfernalTempest = true;
            }
            if (bot.combatai != null) bot.combatai.targetMode = CombatAI.TargetMode.Nearest;
        }

        public override bool Update() {
            if (!hasReachedInfernalTempest) {
                bot!.SetPathTo("Infernal Tempest");
                bot.TraversePath();
                return false;
            }

            bool hasKeys = bot!.inventory.GetItem("Neural Keysyncs") != null;
            bool hasLoot = false;
            bool moved;
            if (!hasKeys && bot.currentLocation!.name == "Infernal Tempest") {
                hasLoot = bot.ScoopLoot(10000, out moved, true, e => {
                    var nearestDrone = bot.entityList.GetNearestEntityByType(Entity.EntityTypes.drone, e.position);
                    if (nearestDrone == null) return true;
                    if (Vector2.Distance(nearestDrone.position, e.position) < 50) return false;
                    return true;
                });
            } else {
                hasLoot = bot.ScoopLoot(1000, out moved, true);
            };
            bot.combatai!.Update(!moved, 10000);
            if (hasLoot) {
                return false;
            }
            if (!bossGals!["Diablo's Inferno"]) {
                GoToKill("Diablo's Inferno", ref bossGals, paths["Diablo"], hasLoot, ref moved);
            } else if (!bossGals["Scorch"]) {
                GoToKill("Scorch", ref bossGals, paths["Scorch"], hasLoot, ref moved);
            } else if (!bossGals["Kobaldstein's Lair"]) {
                GoToKill("Kobaldstein's Lair", ref bossGals, paths["Kobaldstein"], hasLoot, ref moved);
            } else {
                if (!finishing) {
                    finishing = true;
                    finishTime = Program.time + 10 * 1000;
                }

                if (Program.time > finishTime) {
                    return true;
                }
            }

            return false;
        }
    }
    */
    internal class BossScript_Bonnet: BossScript {
        public override string name => "Bonnet";

        private Dictionary<string, BossData> _bossData = new() {
            {"McCoy", new(){
                bossGalaxy = "McCoy",
                bossLockoutName = "McCoy"
            } },
            {"Bonnet", new() {
                bossGalaxy = "Bonnet Hideout",
                bossLockoutName = "Bonnet Hideout"
            } },
        };
        protected override Dictionary<string, BossData> bossDataDictionary => _bossData;

        private bool exiting;

        public override void Start() {
            exiting = false;
            base.Start();
        }

        public override bool IsAvailable() {
            return CheckLockouts(bossDataDictionary);
        }
        public override bool Update() {
            bool hasLoot = bot!.ScoopLoot(1000, out var moved, true);
            bot.combatai!.Update(!moved, !moved, out moved, 10000);

            if (bot!.currentLocation!.name == "Bonnet" && bot.inventory.GetItem("Basil Bouquet") == null) {
                return false;
            }

            if (!_bossData["McCoy"].completed) {
                if (bot.currentLocation != "McCoy") {
                    bot.SetPathTo("McCoy");
                    bot.TraversePath();
                    return false;
                } else {
                    if(bot.entityList.viableTargets.Count == 0 && !hasLoot) {
                        _bossData["McCoy"].completed = true;
                    }
                }
            }else if (!_bossData["Bonnet"].completed) {
                if (bot.currentLocation != "Bonnet Hideout") {
                    bot.SetPathTo("Bonnet Hideout");
                    bot.TraversePath();
                    return false;
                } else {
                    if (bot.entityList.viableTargets.Count == 0 && !hasLoot) {
                        _bossData["Bonnet"].completed = true;
                    }
                }
            }else if (!_bossData["Rackham"].completed) {
                if (bot.currentLocation != "Rackham") {
                    bot.SetPathTo("Rackham");
                    bot.TraversePath();
                    return false;
                } else {
                    if (bot.entityList.viableTargets.Count == 0 && !hasLoot) {
                        _bossData["Rackham"].completed = true;
                    }
                }
            }else if (!_bossData["Levasseur"].completed) {
                if (bot.currentLocation != "Levasseur") {
                    bot.SetPathTo("Levasseur");
                    bot.TraversePath();
                    return false;
                } else {
                    if (bot.entityList.viableTargets.Count == 0 && !hasLoot) {
                        _bossData["Levasseur"].completed = true;
                    }
                }
            }else if (!_bossData["Morgan"].completed) {
                if (bot.currentLocation != "Morgan") {
                    bot.SetPathTo("Morgan");
                    bot.TraversePath();
                    return false;
                } else {
                    if (bot.entityList.viableTargets.Count == 0 && !hasLoot) {
                        _bossData["Morgan"].completed = true;
                    }
                }
            } else {
                if(!exiting && bot.currentLocation != "Bonnet") {
                    bot.SetPathTo("Bonnet");
                    bot.TraversePath();
                    return false;
                }else if(bot.currentLocation == "Bonnet") {
                    exiting = true;
                    // Find wormhole which doesn't lead to Coronet
                    var wormhole = bot.entityList.wormholes!.FirstOrDefault(w => !w.name.Contains("Coronet"));
                    if(wormhole != null) {
                        bot.WarpThrough(wormhole);
                    }
                } else if(exiting) {
                    return true;
                }
            }
            return false;
        }

    }
}
