using System.Threading.Tasks;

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
        public static bool useWarpers = false;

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
        public override async void Update()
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

            if (bot.shieldPercent < 0.9f)
            {
                var regenTweak = bot.inventory.GetItem(Program.ShieldRegenTweakGenNames);

                if (regenTweak != null && !bot.inventory.IsItemOnCooldown(regenTweak.name))
                {
                    bot.inventory.UseItem(regenTweak);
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
                    {
                        // Healer Setup
                        var primaryTarget = bot.entityList.FindByNameHealer(bot.botSettings.focusHeal, ref bot.entityList.allShips);

                        float primaryDistance = float.MaxValue;
                        if (primaryTarget != null)
                        {
                            primaryDistance = Vector2.Distance(bot.playerEntity.position, primaryTarget.position);
                        }

                        var highestRangeWeapon = GetHealingWeaponWithHighestRange();
                        if (highestRangeWeapon == null)
                        {
                            LogAction("No healing weapons");
                            break;
                        }

                        void Heal(Entity entity)
                        {
                            var distance = Vector2.Distance(bot.playerEntity.position, entity.position);
                            var bestWeapon = GetBestHealingWeapon()!;
                            var bestWeaponInRange = GetBestHealingWeaponWithinRange(distance)!;
                            if (bestWeaponInRange == null)
                                bestWeaponInRange = highestRangeWeapon;

                            bot.SelectTarget(ref entity);
                            bot.UpdateAutopilot();

                            if (bot.isUsingSpeedUp)
                            {
                                return;
                            }



                            if (!bot.IsAutopilotOn())
                            {
                                if (distance > bestWeapon.range * 9999999f)
                                {
                                    bot.Autopilot(ref entity);
                                    moved = true;
                                }
                                if (bot.playerEntity.speed > 0)
                                {
                                    bot.StopShip();
                                }
                                //bot.StopShip();
                                bot.RotateTowards(ref entity);
                                moved = true;
                            }


                            var weaponItem = bot.inventory.GetItem(bestWeaponInRange.name);
                            var SelectedWep = bot.GetSelectedWeaponName();

                            if (weaponItem != null && SelectedWep != bestWeaponInRange.name)
                            {
                                bot.inventory.UseWeapon(weaponItem);
                                bot.Shoot(true);
                            }
                            else if (weaponItem != null && SelectedWep == bestWeaponInRange.name)
                            {
                                bot.Shoot(true);

                            }
                        }

                        // Steal‐shield branch
                        if (bot.shieldPercent < 0.60f)
                        {
                            // pick the nearest hostile in range
                            var stealTarget = bot.entityList.GetNearest(
                                bot.entityList.viableTargets,
                                bot.playerEntity.position,
                                highestRangeWeapon.range
                            );
                            if (stealTarget != null)
                            {
                                Heal(stealTarget);
                                LogAction("**Stealing Shields**");
                                break;
                            }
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
                                    if (entity.shieldMax > 0 && entity.shieldPercent < lowestShieldPercent && Vector2.Distance(bot.playerEntity.position, entity.position) < highestRangeWeapon.range)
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
                                    if (entity.shieldMax > 0 && entity.shieldPercent < lowestShieldPercent && Vector2.Distance(bot.playerEntity.position, entity.position) < highestRangeWeapon.range)
                                    {
                                        lowestShieldPercent = entity.shieldPercent;
                                        lowestShield = entity;
                                    }
                                    return true;
                                }, bot.entityList.friendly);
                            }
                            secondaryTarget = lowestShield;
                        }

                        if (primaryTarget != null
                            && primaryTarget.shieldPercent <= 0.7f
                            && primaryDistance < highestRangeWeapon.range)
                        {
                            Heal(primaryTarget);
                            var MatriachHPS = bot.inventory.GetItem(Program.MatriachHPS);
                            if (MatriachHPS != null && MatriachHPS.isEquipped)
                                bot.inventory.UseItem(MatriachHPS);
                            LogAction("**Healing**");
                        }
                        else if (primaryTarget != null
                                 && primaryTarget.shieldPercent <= 0.9f
                                 && primaryDistance < highestRangeWeapon.range)
                        {
                            Heal(primaryTarget);
                            LogAction("**Healing**");
                        }
                        else if (secondaryTarget != null
                                 && secondaryTarget.shieldPercent <= 0.7f)
                        {
                            Heal(secondaryTarget);
                            var MatriachHPS = bot.inventory.GetItem(Program.MatriachHPS);
                            if (MatriachHPS != null && MatriachHPS.isEquipped)
                                bot.inventory.UseItem(MatriachHPS);
                            LogAction("**Healing**");
                        }
                        else if (secondaryTarget != null
                                 && secondaryTarget.shieldPercent <= 0.9f)
                        {
                            Heal(secondaryTarget);
                            LogAction("**Healing**");
                        }
                        else if (primaryTarget != null
                                 && primaryTarget.shieldPercent > 0.97f)
                        {
                            bot.Shoot(false);
                        }
                        else if (primaryTarget != null
                                 && player.energyPercent > 0.1f)
                        {
                            Heal(primaryTarget);
                            LogAction("**Healing**");
                        }
                        else if (primaryTarget != null
                                 && player.shieldPercent < 0.2f)
                        {
                            bot.Shoot(false);
                        }
                        else
                        {
                            bot.Shoot(false);
                        }

                        break;
                    }
                case Role.Engi:
                    bool shouldElec = true;
                    bool hasLoot = bot.entityList.loot.Count > 0;
                    var elecTractor = bot.inventory.GetItem(Program.ElecTractors);
                    if (bot.playerEntity.isTractored) LogAction("**ElecBeamOn**");
                    if (elecTractor != null && bot.botSettings.focusElec != "" && (!elecTractor.isEquipped || !bot.playerEntity.isTractored))

                    {
                        var target = bot.entityList.FindByName(bot.botSettings.focusElec, ref bot.entityList.allShips);
                        // Equip elec tractor
                        if (target == null) break;


                        //if (target.energy / target.energyMax > 0.9f) shouldElec = false;
                        if (shouldElec) bot.Tractor(target);
                        if (target.relation != 2 && target.relation != 3)
                        {
                            shouldElec = false;
                            LogAction("Skipping target: Not in squad (relation != 2)");
                        }
                        if (!shouldElec & bot.playerEntity.isTractored) bot.SendKey((char)Keys.G);
                        if (!elecTractor.isEquipped)
                        {
                            Task.Delay(1000);
                            bot.inventory.UseItem(elecTractor);

                            break;
                        }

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

            if (!bot.lockToPositionToggle && !moved && autoBrake && !bot.IsAutopilotOn() && player.speed > 0.09)
            {
                bot.StopShip();
            }
            bot.UpdateAutopilot();
        }

        public Weapon? GetBestHealingWeapon()
        {
            Weapon? ret = null;
            double lowestDps = 0;
            foreach (var weapon in bot!.weapons)
            {
                if (weapon.dps < lowestDps)
                {
                    lowestDps = weapon.dps;
                    ret = weapon;
                }
            }
            return ret;
        }
        public Weapon? GetBestHealingWeaponWithinRange(double range)
        {
            Weapon? ret = null;
            double highestRange = 0;
            double highestDPS = 0;
            foreach (var weapon in bot!.weapons)
            {
                if (weapon.dps < 0 && weapon.range > range)
                {
                    highestDPS = weapon.dps;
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
