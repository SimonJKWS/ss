namespace ssbot_6_cs
{
    internal class AI_Assist : AI
    {
        public override string? name => "Assist";

        // ===== Settings

        public static bool autoBrake;
        public static bool allowCombatMovement = false;
        public static bool fireAtWill;
        public static bool allowLootScooping = false;
        public static bool useSuperitems = false;

        private const float idleDistance = 99999999f;
        private const float combatDistance = 99999999f;
        public bool scoopLoots;

        public enum Role { None, Tank, DPS, Healer, Engi, FC, Gunner }
        //public Role role;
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
        public override void Start(BotInstance bot)
        {
            base.Start(bot);
            bot.onSystemChangedAndLoaded += Bot_onSystemChangedAndLoaded;
            //role = Role.DPS;
            if (leaderName == "")
            {
                Program.Log("Warning: AI assist has no leader set");
            }
        }
        public override bool End()
        {
            bot!.onSystemChangedAndLoaded -= Bot_onSystemChangedAndLoaded;
            return base.End();
        }

        // ===== Callbacks
        private void Bot_onSystemChangedAndLoaded()
        {
            if (checkingGalForLeader)
            {
                leaderEntity = bot!.entityList.FindByName(leaderName, ref bot.entityList.allShips);
                if (leaderEntity == null) lookForLeaderState = LookForLeaderState.ProbablyDocked;
                checkingGalForLeader = false;
            }
        }

        #region ===== Utils
        public static BotInstance? GetLeaderBot()
        {
            if (leaderName == "")
            {
                return null;
            }
            lock (Program.bots)
            {
                foreach (var bot in Program.bots)
                {
                    if (bot.playerEntity != null && bot.playerEntity.name == leaderName) return bot;
                }
            }
            return null;
        }
        #endregion

        private void Attack(ref bool moved)
        {
            if (bot.combatai == null) return;
            Entity? priorityTarget = null;
            if (priorityTargetId != 0)
            {
                bot!.combatai!.SetPriorityTarget(priorityTargetId);
                priorityTarget = bot.entityList.GetEntityByID(priorityTargetId);
                if (priorityTarget != null && bot.combatai.Update(!moved && allowCombatMovement, true, out moved, combatDistance)) state = State.Combat;
            }
            if (fireAtWill && priorityTarget == null)
            {
                bot!.combatai!.Update(!moved && allowCombatMovement, true, out moved, combatDistance);
            }
        }
        // ===== Update
        public override void Update()
        {
            base.Update();

            if (bot!.IsDead)
            {
                LogAction("Dead");
                bot.StopShip();
                return;
            }
            state = State.Idle;

            if (GetLeaderBot() == bot) return;

            leaderEntity = bot!.entityList.FindByName(leaderName, ref bot.entityList.allShips);
            if (leaderEntity != null)
            {
                leaderLastPosition = leaderEntity.position;
            }

            bool hasLootTarget = false;
            bool moved = false;
            if (scoopLoots)
            {
                var pos = leaderEntity == null ? bot.playerEntity.position : leaderEntity.position;
                hasLootTarget = bot.ScoopLoot(combatDistance, out moved, true, null, pos);
                if (hasLootTarget) state = State.Combat;
            }

            if (useSuperitems)
            {
                var superitemnames = Program.superItems.Where(item => item.useConditions?.Invoke(bot) ?? true).Select(item => item.itemName).ToArray();
                var availableSuperitem = bot.inventory.GetItemNoCooldown(superitemnames);
                if (availableSuperitem != null)
                {
                    bot.inventory.UseItem(availableSuperitem);
                }
            }

            if (bot.combatai != null) bot.combatai.targetMode = CombatAI.TargetMode.Nearest;
            switch (bot.botSettings.squadRole)
            {
                case Role.None:
                    // Just do nothing
                    break;
                case Role.Tank:
                    break;
                case Role.DPS:
                    Attack(ref moved);
                    break;
                case Role.Healer:
                    var primaryTarget = bot.entityList.FindByName(bot.botSettings.focusHeal, ref bot.entityList.allShips);
                    var highestRangeWeapon = GetHealingWeaponWithHighestRange();
                    if (highestRangeWeapon == null)
                    {
                        LogAction("No healing weapons");
                        break;
                    }
                    Entity? secondaryTarget = null;
                    if (primaryTarget == null || primaryTarget.shieldPercent > 0.9f)
                    {
                        Entity? lowestShield = null;
                        double lowestShieldPercent = 0.5f;

                        // Get secondary target with < 35% shield
                        if (lowestShield == null)
                        {
                            lowestShieldPercent = 0.35f;
                            bot.entityList.Enumerate(entity =>
                            {
                                if (entity.shieldMax > 0 && entity.shieldPercent < lowestShieldPercent && Vector2.Distance(player.position, entity.position) < highestRangeWeapon.range)
                                {
                                    lowestShieldPercent = entity.shieldPercent;
                                    lowestShield = entity;
                                }
                                return true;
                            }, bot.entityList.friendly);
                        }
                        // Get secondary target within healing range and <95% shield
                        if (lowestShield == null)
                        {
                            lowestShieldPercent = 0.75f;
                            bot.entityList.Enumerate(entity =>
                            {
                                if (entity.shieldMax > 0 && entity.shieldPercent < lowestShieldPercent && Vector2.Distance(player.position, entity.position) < highestRangeWeapon.range)
                                {
                                    lowestShieldPercent = entity.shieldPercent;
                                    lowestShield = entity;
                                }
                                return true;
                            }, bot.entityList.friendly);
                        }
                        //// Get secondary target with < 70% shield
                        //if(lowestShield == null) {
                        //    lowestShieldPercent = 0.7f;
                        //    bot.entityList.Enumerate(entity => {
                        //        if(entity.shieldPercent < lowestShieldPercent && Vector2.Distance(player.position, entity.position) < highestRangeWeapon.range) {
                        //            lowestShieldPercent = entity.shieldPercent;
                        //            lowestShield = entity;
                        //        }
                        //        return true;
                        //    }, bot.entityList.friendly);
                        //}

                        secondaryTarget = lowestShield;
                    }

                    void Heal(Entity entity)
                    {
                        var distance = Vector2.Distance(bot.playerEntity.position, entity.position);
                        var bestWeapon = GetHealingWeaponWithHighestRange()!;
                        var bestWeaponInRange = GetBestHealingWeaponWithRange(distance)!;
                        if (bestWeaponInRange == null)
                            bestWeaponInRange = highestRangeWeapon;

                        bot.SelectTarget(ref entity);
                        bot.UpdateAutopilot();

                        // If the bot is currently using torches for speed-up, skip healing actions.
                        if (bot.isUsingSpeedUp)
                        {
                            //bot.Log("Healing skipped: speed-up in progress.");
                            return;
                        }

                        // Proceed with healing if autopilot is off.
                        if (!bot.IsAutopilotOn())
                        {
                            if (distance > bestWeapon.range * 9999999f)
                            {
                                bot.Autopilot(ref entity);
                            }
                            if (bot.playerEntity.speed > 0)
                            {
                                bot.StopShip();
                            }
                            bot.RotateTowards(ref entity);
                        }

                        var weaponItem = bot.inventory.GetItem(bestWeaponInRange.name);
                        if (weaponItem != null)
                        {
                            bot.inventory.UseItem(weaponItem);
                            bot.Shoot(true);
                        }
                    }

                    if (primaryTarget != null && primaryTarget.shieldPercent <= 0.9f)
                    {
                        Heal(primaryTarget);
                    }
                    else if (secondaryTarget != null)
                    {
                        Heal(secondaryTarget);
                    }
                    else if (primaryTarget != null && player.energyPercent > 0.5f)
                    {
                        Heal(primaryTarget);
                    }
                    else
                    {
                        bot.Shoot(false);
                    }

                    break;
                case Role.Engi:
                    bool shouldElec = true;
                    bool hasLoot = bot.entityList.loot.Count > 0;
                    var elecTractor = bot.inventory.GetItem(Program.ElecTractors);
                    if (elecTractor != null && bot.botSettings.focusElec != "" && (!elecTractor.isEquipped || !bot.playerEntity.isTractored))
                    {
                        // Equip elec tractor
                        if (elecTractor == null) break;
                        if (!elecTractor.isEquipped)
                        {
                            bot.inventory.UseItem(elecTractor);
                            break;
                        }

                        var target = bot.entityList.FindByName(bot.botSettings.focusElec, ref bot.entityList.allShips);
                        if (target == null) break;
                        if (target.energy / target.energyMax > 0.9f && hasLoot) shouldElec = false;
                        if (shouldElec) bot.Tractor(target);
                    }
                    if (allowLootScooping)
                    {
                        if (!bot.tractorUsedThisFrame && hasLoot)
                        {
                            var pullTractor = bot.inventory.GetItem(Program.PullTractors);
                            if (pullTractor != null && !pullTractor.isEquipped) bot.inventory.UseItem(pullTractor);
                        }
                        bot.ScoopLoot(idleDistance, out moved, allowCombatMovement);
                    }
                    break;
                case Role.FC:
                    Attack(ref moved);
                    break;
                case Role.Gunner:
                    Attack(ref moved);
                    break;
                default:
                    break;
            }

            if (leaderEntity != null)
            {
                if (state == State.Idle && Vector2.Distance(bot.playerEntity.position, leaderEntity.position) > idleDistance)
                {
                    bot.Autopilot(ref leaderEntity);
                    moved = true;
                }
                else if (state == State.Combat && Vector2.Distance(bot.playerEntity.position, leaderEntity.position) > combatDistance)
                {
                    bot.Autopilot(ref leaderEntity);
                    moved = true;
                }
            }

            if (!bot.lockToPositionToggle && !moved && autoBrake && !bot.IsAutopilotOn() && player.speed > 0)
            {
                bot.StopShip();
            }
        }

        public Weapon? GetBestHealingWeapon()
        {
            Weapon? ret = null;
            double lowestDps = 0;
            foreach (var weapon in bot!.weapons)
            {
                if (weapon.dps > lowestDps)
                {
                    lowestDps = weapon.dps;
                    ret = weapon;
                }
            }
            return ret;
        }
        public Weapon? GetBestHealingWeaponWithRange(double range)
        {
            Weapon? ret = null;
            double highestRange = 0;
            foreach (var weapon in bot!.weapons)
            {
                if (weapon.dps < 0 && weapon.range > highestRange)
                {
                    highestRange = weapon.range;
                    ret = weapon;
                }
            }
            return ret;
        }
        public Weapon? GetHealingWeaponWithHighestRange()
        {
            Weapon? ret = null;
            double highestRange = 0;
            foreach (var weapon in bot!.weapons)
            {
                if (weapon.dps < 0 && weapon.range > highestRange)
                {
                    highestRange = weapon.range;
                    ret = weapon;
                }
            }
            return ret;
        }
    }
}
