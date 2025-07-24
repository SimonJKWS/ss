using System.Numerics;
using System.Threading.Tasks;

namespace ssbot_6_cs
{
    internal class AI_Assist : AI
    {
        public override string? name => "Assist";

        // ===== Settings

        public static bool autoBrake;
        public static bool disableTractor;
        public static bool allowCombatMovement = false;
        public static bool allowSDCombatMovement = false;
        public static bool fireAtWill;
        public static bool allowLootScooping = false;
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

        // ==== Engineer Fields ====
        public bool deployModeEnabled = false;
        public bool retrieveModeEnabled = false;

        // How many to drop, how far apart, and how close to consider “in place”
        public int deployCount = 7;
        public float deploySpacing = 250f;
        public float deployThreshold = 195f;


        // Dynamic “home” & axis, captured on first deploy
        private Vector2 deployStartPos;
        private Vector2 deployDirection;
        private Vector2 retrieveStartPos;

        // ============= Add your new healer‑state fields here =============
        private readonly Random _rng = new Random();
        private Vector2? _standOffPos;
        private uint? _currentHealTargetId;

        // How many times we've actually ordered a drone
        private int deployedCount = 0;
        private bool awaitingSpawn = false;
        private int lastLiveCount = 0;

        // Called from your Deploy button
        public void StartDeploying()
        {
            deployModeEnabled = true;
            retrieveModeEnabled = false;
            retrieveStartPos = bot!.playerEntity.position;
            deployedCount = 0;
            bot.Log($"[Deploy] Armed for {deployCount} drones");
        }

        // Called from your Retrieve button
        public void StartRetrieving()
        {
            retrieveModeEnabled = true;
            deployModeEnabled = false;
            bot.Log("[Retrieve] Scooping mode enabled");
        }


        // ==== Deploy Logic (no LINQ) ====
        private void HandleDeploying()
        {
            var me = bot!.playerEntity;
            var ents = bot.entityList.drones;

            // 1) Low-energy guard
            if (me.energyPercent < 0.15f)
            {
                //awbot.Log("Low energy—returning home");
                var home = deployStartPos == default ? me.position : deployStartPos;
                bot.Autopilot(home);
                return;
            }

            // 2) Scoop any destroyed wreck first
            Entity nearestWreck = null;
            float bestWreckDist = float.MaxValue;
            foreach (var e in ents)
            {
                if (e.owner == me.name && e.name.Contains("Destroyed"))
                {
                    float d = e.Distance(me);
                    if (d < bestWreckDist)
                    {
                        bestWreckDist = d;
                        nearestWreck = e;
                    }
                }
            }
            if (nearestWreck != null)
            {
                if (bestWreckDist > deployThreshold)
                    bot.Autopilot(nearestWreck.position);
                else
                {
                    bot.SelectTarget(nearestWreck.id);
                    bot.Scoop();
                }
                return;
            }

            // 3) Count live drones
            int liveCount = 0;
            foreach (var e in ents)
                if (e.owner == me.name && !e.name.Contains("Destroyed"))
                    liveCount++;

            // 4) Stall while waiting for the last ordered drone to appear
            if (awaitingSpawn)
            {
                if (liveCount > lastLiveCount)
                {
                    awaitingSpawn = false;     // spawn confirmed
                }
            }
            lastLiveCount = liveCount;

            // 5) If we need more (<7 live), find the first empty slot
            if (liveCount < deployCount)
            {
                // 5a) On very first deploy, record home & axis
                if (liveCount == 0)
                {
                    deployStartPos = me.position;

                    BotInstance other = null;
                    foreach (var b in Program.bots)
                    {
                        if (b == bot) continue;
                        if (b.botSettings.squadRole != Role.Engi) continue;
                        if (b.IsDead) continue;
                        other = b;
                        break;
                    }

                    if (other != null)
                    {
                        var dir = me.position - other.playerEntity.position;
                        float sq = dir.x * dir.x + dir.y * dir.y;
                        deployDirection = (sq < 1e-6f)
                            ? new Vector2(1f, 0f)
                            : dir.normalized;
                    }
                    else deployDirection = new Vector2(1f, 0f);
                }

                // 5b) Find the first slot index i that has no live drone
                int missingIndex = -1;
                Vector2 slotPos = default;
                for (int i = 0; i < deployCount; i++)
                {
                    var pos = deployStartPos
                            + deployDirection * (deploySpacing * i);

                    bool occupied = false;
                    foreach (var e in ents)
                    {
                        if (e.owner == me.name
                         && !e.name.Contains("Destroyed")
                         && e.Distance(pos) <= deployThreshold)
                        {
                            occupied = true;
                            break;
                        }
                    }

                    if (!occupied)
                    {
                        missingIndex = i;
                        slotPos = pos;
                        break;
                    }
                }

                // If somehow all slots are occupied, skip to hold
                if (missingIndex < 0)
                    goto HOLD;

                // 5c) Move into that slot if needed
                if (me.Distance(slotPos) > deployThreshold)
                {
                    bot.Autopilot(slotPos);
                    return;
                }

                // 5d) Drop the drone (with proper per‐stack charge check)
                if (me.speed < 5f)
                {
                    // pick the first HPS drone in inventory
                    ssbot_6_cs.Inventory.Item chosen = null!;
                    foreach (var it in bot.inventory.items)
                    {
                        if (it.quantity <= 0) continue;
                        foreach (var h in Program.HPSDrones)
                        {
                            if (it.name.StartsWith(h, StringComparison.OrdinalIgnoreCase))
                            {
                                chosen = it;
                                break;
                            }
                        }
                        if (chosen != null) break;
                    }

                    if (chosen != null)
                    {
                        // 1) Refresh its state:
                        chosen.Read(chosen.address, bot);

                        // 2) If there's none left, bail:
                        if (chosen.quantity <= 0)
                            return;

                        // 3) Only drop when you have at least one full‐drone’s worth of charge:
                        float threshold = 1f / chosen.quantity;
                        if (chosen.charge < threshold)
                        {
                            //bot.Log($"[Deploy] {chosen.name} recharging… ({chosen.charge:P0})");
                            return;
                        }

                        // 4) Fire it off and wait for the spawn:
                        bot.inventory.UseDrone(chosen);
                        awaitingSpawn = true;
                        //bot.Log($"[Deploy] ordered drone #{missingIndex + 1} at {slotPos}");
                    }
                    else
                    {
                        bot.Log("[Deploy] out of drones—stopping");
                        deployModeEnabled = false;
                    }
                }
                return;
            }

        HOLD:
            // 6) All 7 live — hold at staging point (half-spacing off home)
            var perp = new Vector2(-deployDirection.y, deployDirection.x);
            var hold = deployStartPos + perp * (deploySpacing * 0.5f);
            if (me.Distance(hold) > deployThreshold)
                bot.Autopilot(hold);
        }


        // ==== Retrieve Logic (no LINQ) ====
        private void HandleRetrieving()
        {
            var me = bot!.playerEntity;
            var ents = bot.entityList.allEntities;

            // 1) Find nearest owned drone (live or destroyed)
            Entity nearest = null;
            float bestDist = float.MaxValue;
            foreach (var e in ents)
            {
                if (e.owner != me.name) continue;
                float d = e.Distance(me);
                if (d < bestDist)
                {
                    bestDist = d;
                    nearest = e;
                }
            }

            // 2) If none remain, return to start spot and stop retrieve mode
            if (nearest == null)
            {
                bot.Log("[Retrieve] all drones retrieved—returning to start");
                retrieveModeEnabled = false;
                var Sedative = bot.entityList.FindByName("Sedative");
                var Curse = bot.entityList.FindByName("Curse");
                if (Sedative != null)
                {
                    bot.Autopilot(Sedative);
                }
                else bot.Autopilot(Curse);
                    BotWindow.instance?.RefreshDroneButtons(this);
                return;
            }

            // 3) Otherwise, move to it and scoop
            if (bestDist > deployThreshold)
            {
                bot.SelectTarget(nearest.id);
                bot.Autopilot(nearest.position);
            }
            else
            {
                bot.SelectTarget(nearest.id);
                bot.Scoop();
            }
        }
        // ================= END OF ENGINEER LOGIC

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

            // choose which movement‐flag to use
            bool movementAllowed = bot.combatai is CombatAI_SquadSpeedDemon
                              ? allowSDCombatMovement
                              : allowCombatMovement;    // your existing flag
            Entity? priorityTarget = null;
            if (priorityTargetId != 0)
            {
                bot.combatai.SetPriorityTarget(priorityTargetId);
                priorityTarget = bot.entityList.GetEntityByID(priorityTargetId);
                if (priorityTarget != null
                    && bot.combatai.Update(!moved && movementAllowed, true, out moved, combatDistance))
                    state = State.Combat;
            }
            if (fireAtWill && priorityTarget == null)
            {
                bot.combatai.Update(!moved && movementAllowed, true, out moved, combatDistance);
            }
            if (!fireAtWill && priorityTarget == null && !bot.IsAutopilotOn() && bot.ai is AI_Assist && bot.combatai is CombatAI_SquadSpeedDemon)
            {

                bot.Shoot(false);
                BotInstance? engineerBot = Program.bots.FirstOrDefault(b => b.botSettings.squadRole == AI_Assist.Role.Engi);
                if (engineerBot == null)
                {
                    engineerBot = Program.bots.FirstOrDefault(b => b.botSettings.squadRole == AI_Assist.Role.FC);
                }
                if (engineerBot == null)
                {
                    engineerBot = Program.bots.FirstOrDefault(b => b.botSettings.squadRole == AI_Assist.Role.FC);
                }
                if (engineerBot != null && bot.currentLocation == engineerBot.currentLocation)
                {
                    var me = bot.playerEntity;
                    var engpos = engineerBot.playerEntity.position;
                    float dist = Vector2.Distance(me.position, engpos);
                    if (dist > 50f)
                    {
                        bot.Autopilot(engineerBot.playerEntity.position);


                    }
                }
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
                        // --- Setup ---
                        var me = bot.playerEntity;
                        var primary = bot.entityList.FindByNameHealer(bot.botSettings.focusHeal, ref bot.entityList.allShips);
                        var maxRngWep = GetHealingWeaponWithHighestRange();
                        if (maxRngWep == null)
                        {
                            LogAction("No healing weapons");
                            break;
                        }

                        // --- Local helper to heal or steal‑shield one target ---
                        void CastHeal(Entity target)
                        {
                            float dist = Vector2.Distance(me.position, target.position);
                            var w = GetBestHealingWeaponWithinRange(dist) ?? maxRngWep;

                            // ── NEW: skip targets that will flee out of range within 1s ──
                            {
                                Vector2 toTarget = target.position - me.position;
                                toTarget.Normalize();
                                Vector2 relVel = target.velocity - me.velocity;
                                float radialVel = Vector2.Dot(relVel, toTarget);
                                if (radialVel > 0f && dist + radialVel * 1f > w.range)
                                {
                                    LogAction($"Skipping {target.name}—fleeing target");
                                    return;
                                }
                            }

                            // 1) APPROACH: if we're outside 75% of our range, move in to that stand‑off point
                            if (!bot.IsAutopilotOn() && dist > w.range * 1f)
                            {
                                Vector2 dir = target.position - me.position;
                                dir.Normalize();
                                Vector2 standOffPos = target.position - dir * (w.range * 0.75f);
                                bot.Unstop();
                                bot.Autopilot(standOffPos);
                                return;
                            }

                            // 2) EXIT AUTOPILOT: once we're inside 70% of range, stop moving
                            if (bot.IsAutopilotOn() && dist < w.range * 0.70f)
                            {
                                bot.StopShip();
                            }

                            // 3) TARGET & ALIGN
                            bot.SelectTarget(ref target);
                            Vector2 toTarget2 = target.position - me.position;
                            toTarget2.Normalize();
                            if (Vector2.Dot(me.Forward(), toTarget2) < 0f)
                            {
                                bot.RotateTowards(ref target);
                                return;
                            }

                            // 4) FIRE HEAL
                            var item = bot.inventory.GetItem(w.name);
                            if (item != null && bot.GetSelectedWeaponName() != w.name)
                                bot.inventory.UseWeapon(item);
                            bot.SelectTarget(ref target);
                            bot.Shoot(true);
                            LogAction($"Healing {target.name} @ {target.shieldPercent:P0}");
                        }

                        // --- Thresholds ---
                        const float stealEntry = 0.50f;
                        const float primaryThreshold = 0.7f;
                        const float secondaryThreshold = 0.9f;

                        // --- 1) Shield‑bank / steal‑shield mode ---
                        if (me.shieldPercent < stealEntry)
                        {
                            var thief = bot.entityList.GetNearest(
                                bot.entityList.viableAndVisibleTargets,
                                me.position,
                                maxRngWep.range
                            );
                            if (thief != null)
                            {
                                CastHeal(thief);
                                LogAction("**Stealing Shields**");
                                break;
                            }
                            // otherwise fall through to healing
                        }

                        // --- 2) Safety cutoff: don’t heal if our own shield <20% ---
                        if (bot.playerEntity.shieldPercent < 0.20f)
                        {
                            LogAction("Low Health — Holding Fire");
                            bot.Shoot(false);
                            break;
                        }

                        // --- 3) Primary healing if below 70% shield ---
                        if (primary != null && primary.shieldPercent < primaryThreshold)
                        {
                            CastHeal(primary);
                            break;
                        }

                        // --- 4) Secondary healing without LINQ ---
                        Entity sec = null;
                        float lowestShield = secondaryThreshold;  // e.g. 0.70f

                        foreach (var e in bot.entityList.friendly)
                        {
                            // 1) Exclude WB/CB/TB prefixes
                            if (e.name != null &&
                                (e.name.StartsWith("WB") ||
                                 e.name.StartsWith("CB") ||
                                 e.name.StartsWith("TB")))
                                continue;

                            // 2) Must be below threshold
                            if (e.shieldPercent >= secondaryThreshold)
                                continue;

                            // 3) Must be in range of your max‑range heal
                            float d = Vector2.Distance(me.position, e.position);
                            if (d > maxRngWep.range)
                                continue;

                            // 4) Pick the lowest‑shield candidate
                            if (e.shieldPercent < lowestShield)
                            {
                                lowestShield = e.shieldPercent;
                                sec = e;
                            }
                        }

                        if (sec != null)
                        {
                            CastHeal(sec);
                            break;
                        }

                        // --- 5) Nothing to do: stop healing/shooting ---
                        bot.Shoot(false);
                        break;
                    }
                case Role.Engi:

                    moved = false;
                    
                    // 2) Electric-tractor logic
                    bool shouldElec = true;
                    bool hasLoot = bot.entityList.loot.Count > 0;
                    var elecTractor = bot.inventory.GetItem(Program.ElecTractors);

                    if (bot.playerEntity.isTractored)
                        LogAction("**ElecBeamOn**");

                    if (elecTractor != null && !disableTractor
                        && !string.IsNullOrEmpty(bot.botSettings.focusElec)
                        && (!elecTractor.isEquipped || !bot.playerEntity.isTractored))
                    {
                        var target = bot.entityList.FindByName(
                                         bot.botSettings.focusElec,
                                         ref bot.entityList.allShips
                                     );
                        if (target == null)
                            break; // nothing to beam right now

                        // (A) Equip the beam if needed, then wait next tick
                        if (!elecTractor.isEquipped)
                        {
                            Task.Delay(1000);           // give it a moment
                            bot.inventory.UseItem(elecTractor);
                            break;
                        }

                        // (B) Only beam squadmates
                        if (target.relation != 2 && target.relation != 3)
                        {
                            shouldElec = false;
                            LogAction("Skipping target: Not in squad (relation != 2)");
                        }

                        if (shouldElec)
                            bot.Tractor(target);
                        else if (bot.playerEntity.isTractored)
                            bot.SendKey((char)Keys.G);  // cancel beam
                    }

                    if (disableTractor && bot.playerEntity.isTractored)
                    {
                        bot.SendKey((char)Keys.G);  // cancel beam
                        LogAction("**ElecBeamOff**");
                    }

                    if (retrieveModeEnabled)
                    {
                        HandleRetrieving();
                        bot.LogAction("Scooping Drones");
                        return;
                    }
                    if (deployModeEnabled)
                    {
                        HandleDeploying();
                        bot.LogAction("Deploy Mode");
                        return;
                    }

                    // 3) Loot-scooping (if not “Morphine”)
                    if (allowLootScooping && bot.playerEntity.name != "Morphine")
                    {
                        if (!bot.tractorUsedThisFrame && hasLoot)
                        {
                            var pullTractor = bot.inventory.GetItem(Program.PullTractors);
                            if (pullTractor != null && !pullTractor.isEquipped)
                                bot.inventory.UseItem(pullTractor);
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
            bot.UpdateAutopilot();
            if (!bot.lockToPositionToggle && !moved && autoBrake && !bot.IsAutopilotOn() && player.speed > 2)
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
