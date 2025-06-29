using System;              // for Random
using System.Linq;         // for Max()

namespace ssbot_6_cs
{
    internal abstract class CombatAI
    {
        public abstract string name { get; }
        public BotInstance? bot;
        public uint targetId;
        public uint lastTargetId;

        public uint priorityTargetId { get; private set; }
        protected Entity? target;

        protected void LogCombatState(string state)
        {
            bot?.LogAction($"**{state}**");
        }

        protected long markEnemyCooldown = 0;
        public enum TargetMode { Weakest, Nearest }
        public TargetMode targetMode;

        public float preferredRange = 300;

        public virtual void Start(BotInstance bot) { this.bot = bot; }
        public abstract bool Update(bool allowMovement, bool allowRotation, out bool moved, float maxTargetRange = 2000, Entity? priorityTarget = null);

        protected void GetPriorityTarget()
        {
            var targetEntity = bot!.entityList.GetEntityByID(priorityTargetId);
            if (targetEntity != null) target = targetEntity;
        }
        protected virtual void GetTarget(float maxTargetRange)
        {
            if (targetId != 0)
            {
                target = bot!.entityList.GetEntityByID(targetId);
                if (target == null) targetId = 0;
                else
                {
                    if (target.Distance(bot.playerEntity) > maxTargetRange) targetId = 0;
                }
            }
            if (targetId == 0 || target == null)
            {
                switch (targetMode)
                {
                    case TargetMode.Weakest:
                        target = bot!.entityList.GetWeakest(bot.entityList.viableAndVisibleTargets, maxTargetRange);
                        if (target == null) target = bot.entityList.GetWeakest(bot.entityList.viableTargets, maxTargetRange);
                        break;
                    case TargetMode.Nearest:
                        target = bot!.entityList.GetNearest(bot.entityList.viableAndVisibleTargets, bot.playerEntity.position, maxTargetRange);
                        if (target == null) target = bot.entityList.GetNearest(bot.entityList.viableTargets, bot.playerEntity.position, maxTargetRange);
                        break;
                    default:
                        break;
                }
                if (target == null) target = bot.entityList.GetNearest(bot.entityList.irradiatedShips, bot.playerEntity.position, maxTargetRange);
                if (target != null) targetId = target.id;
            }
        }


        public void SetPriorityTarget(uint targetId)
        {
            priorityTargetId = targetId;
        }

        public Weapon GetHighestDpsWeapon()
        {
            return bot!.weapons!.OrderByDescending(e => e.dps).FirstOrDefault()!;
        }

        public Weapon GetOptimalWeapon(float range)
        {
            return bot!.weapons!.Where(e => e.range > range && (range < 100 || e.range > 500)).OrderByDescending(e => e.dps).FirstOrDefault()!;
        }

        protected void MarkEnemy()
        {
            if (lastTargetId != target.id || markEnemyCooldown < Program.time)
            {
                markEnemyCooldown = Program.time + 5000;
                bot!.MarkAsEnemy();
            }
        }
        private List<Entity> ExcludeHeavyFighters(List<Entity> src)
        {
            var filtered = new List<Entity>();
            foreach (var e in src)
            {
                // note: OrdinalIgnoreCase just in case
                if (!e.shiptype.Equals("Heavy Fighter", StringComparison.OrdinalIgnoreCase))
                    filtered.Add(e);
            }
            return filtered;
        }
        public Entity? GetSpeedDemonTarget(Entity? priorityTarget, float maxRange)
        {
            // 1) if they explicitly set a priorityTarget and it's not a Heavy, use it
            if (priorityTarget != null
             && !priorityTarget.shiptype.Equals("Heavy Fighter", StringComparison.OrdinalIgnoreCase))
            {
                return priorityTarget;
            }

            // 2) Re-use your existing targetId if still valid & not a Heavy
            if (targetId != 0)
            {
                var old = bot!.entityList.GetEntityByID(targetId);
                if (old != null
                 && old.Distance(bot.playerEntity) <= maxRange
                 && !old.shiptype.Equals("Heavy Fighter", StringComparison.OrdinalIgnoreCase))
                {
                    return old;
                }
                targetId = 0;
            }

            // 3) Build filtered pools
            var vis = ExcludeHeavyFighters(bot.entityList.viableAndVisibleTargets);
            var all = ExcludeHeavyFighters(bot.entityList.viableTargets);
            var rad = ExcludeHeavyFighters(bot.entityList.irradiatedShips);

            // 4) Pick new by your mode
            Entity? pick = null;
            switch (targetMode)
            {
                case TargetMode.Weakest:
                    pick = bot.entityList.GetWeakest(vis, maxRange)
                         ?? bot.entityList.GetWeakest(all, maxRange);
                    break;

                case TargetMode.Nearest:
                    pick = bot.entityList.GetNearest(vis, bot.playerEntity.position, maxRange)
                         ?? bot.entityList.GetNearest(all, bot.playerEntity.position, maxRange);
                    break;

                default:
                    break;
            }

            // 5) Fallback on irradiated ships
            if (pick == null)
                pick = bot.entityList.GetNearest(rad, bot.playerEntity.position, maxRange);

            // 6) Remember it
            if (pick != null)
                targetId = pick.id;

            return pick;
        }

    }

    internal class CombatAI_Gunner : CombatAI
    {
        public override string name => "Gunner";

        private long launchMissileCooldown, openAmmoCooldown;
        public static bool TravelAuraEnabled { get; set; } = false;
        public static bool CombatAurasEnabled { get; set; } = false;
        public override void Start(BotInstance bot)
        {
            base.Start(bot);
            bot.gameChat.onNewChatMessage += OnNewChatMessage;
        }

        private void OnNewChatMessage(GameChat.ChatMessage message)
        {
            if (message.message.Contains("Too far from target") || message.message.Contains("at maximum capacity"))
            {
                launchMissileCooldown = Program.time + 5000;
            }
        }

        public override bool Update(bool allowMovement, bool allowRotation, out bool moved, float maxTargetRange = 2000, Entity? priorityTarget = null)
        {
            moved = false;


                // Step 1: Identify the Engineer bot
                BotInstance? engineerBot = Program.bots.FirstOrDefault(b => b.name == "Morphine");

                if (engineerBot == null)
                {
                    engineerBot = Program.bots.FirstOrDefault(b => b.botSettings.squadRole == AI_Assist.Role.FC);
                }
                // Step 2: Compute distances
                float engineerDistance = Vector2.Distance(bot.playerEntity.position, engineerBot.playerEntity.position);

                // Step 3: Restrict movement if beyond allowed range
                if (engineerDistance >= 2000f & bot.ai is AI_Assist)
                {
                    bot.LogAction("Too far from Engineer (>2000 units), moving closer.");
                    if (allowMovement)
                    {
                        bot.Autopilot(engineerBot.playerEntity.position);
                        moved = true;
                    }
                    bot.Shoot(false);
                    return false; // Do not execute normal combat logic if too far
                }


                // Step 4: Target selection logic
                target = priorityTarget;
            if (target == null) GetPriorityTarget();
            if (target == null) GetTarget(maxTargetRange);

            string targetName = target != null ? target.name : "None";
            string shipName = target != null && !string.IsNullOrEmpty(target.shipname) ? target.shipname : "Unknown";

            // 🔹 Fix implicit conversion from double to float
            float shieldPercentage = target != null ? (float)(target.shieldPercent) : 0f;
            float energyPercentage = target != null ? (float)(target.energyPercent) : 0f;

            // 🔹 Rename 'distance' to 'targetDistance' to avoid CS0128 error
            float targetDistance = target != null ? bot.playerEntity.Distance(target) : 0f;

            // 🔹 Corrected label format
            string targetInfo = $"{targetName} ({shipName}) | Shields: {shieldPercentage:F1}% | Energy: {energyPercentage:F1}% | Distance: {targetDistance:F1}m";
            if (BotWindow.instance != null)
            {
                BotWindow.instance?.UpdateBotTarget(bot.playerEntity.name, targetInfo);
            }

            if (target == null)
            {
                bot.Shoot(false);

                lastTargetId = targetId;
                LogCombatState("Idle");
                return false;
            }

            // Step 5: Compute additional distances
            float gunnerToTargetDist = Vector2.Distance(bot.playerEntity.position, target.position);
            float engineerToTargetDist = Vector2.Distance(engineerBot.playerEntity.position, target.position);

            Weapon selectedWeapon = GetOptimalWeapon(gunnerToTargetDist) ?? GetHighestDpsWeapon();
            float maxAllowedDistance = 10000f + selectedWeapon.range; // Allowable range to engage target

            // Step 6: Check if the target is too far away
            if (engineerToTargetDist > maxAllowedDistance && bot.ai is AI_Assist)
            {
                bot.LogAction($"Target too far from bot ({gunnerToTargetDist - selectedWeapon.range} units), repositioning.");

                // Find a midpoint position between Engineer and Target
                Vector2 directionToTarget = target.position - engineerBot.playerEntity.position;
                if (directionToTarget.x != 0 || directionToTarget.y != 0) directionToTarget.Normalize();

                Vector2 idealPosition = engineerBot.playerEntity.position + directionToTarget * 2000f;

                if (allowMovement)
                {
                    bot.Autopilot(idealPosition);
                    moved = true;
                }
                bot.Shoot(false);
                return false; // Do not engage directly yet
            }

            // Step 7: Normal combat logic below this point since we're within safe range of Engineer
            if (!target.isVisible && allowMovement)
            {
                bot.Autopilot(ref target);
                moved = true;
            }

            bool selectedTarget = false;
            if (!bot.weaponUsedThisFrame)
            {
                var dist = bot.playerEntity.Distance(target);
                var w = GetOptimalWeapon(dist) ?? GetHighestDpsWeapon();

                var weaponItem = bot.inventory.GetItem(w.name);
                if (weaponItem == null)
                {
                    lastTargetId = targetId;
                    return false;
                }

                var GunnerWeapon = bot.GetSelectedWeaponName();
                if (GunnerWeapon != weaponItem.name)
                {
                    bot.inventory.UseWeapon(weaponItem);
                }

                var mask = new List<int> { Entity.EntityTypes.star, Entity.EntityTypes.planet, Entity.EntityTypes.wormhole };
                if (allowMovement && bot.Raycast(bot.playerEntity.position, target.position, mask, 0) != null)
                {
                    bot.Autopilot(ref target);
                    bot.Shoot(true);
                    moved = true;
                }
                else
                {
                    bot.SelectTarget(ref target);
                    selectedTarget = true;

                    if (dist > w.range)
                    {
                        if (allowMovement)
                        {
                            bot.Autopilot(ref target);
                            moved = true;
                        }
                        bot.Shoot(false);
                    }
                    else
                    {
                        if (allowMovement) bot.StopShip();
                        if (allowRotation)
                        {
                            // compute to-target direction
                            Vector2 toTarget = target.position - bot.playerEntity.position;
                            toTarget.Normalize();            // instance Normalize() mutates toTarget :contentReference[oaicite:0]{index=0}

                            // your ship’s forward vector
                            Vector2 forward = bot.playerEntity.Forward();

                            // dot < 0 means target is behind you
                            float dot = Vector2.Dot(forward, toTarget);
                            if (dot < 0f)
                            {
                                bot.RotateTowards(ref target);
                                moved = true;
                            }
                        }
                    }

                    if (dist < w.range * 1.1f) bot.Shoot(true);
                    var DB = bot.inventory.GetItem(Program.GunnerDB);
                    var GunnerTweaks = bot.inventory.GetItem(Program.GunnerTweaks);

                    bot.inventory.UseItem(DB);
                    bot.inventory.UseItem(GunnerTweaks);
                }
            }
            else if (allowMovement)
            {
                bot.StopShip();
            }

            // Step 8: Missile Logic
            if (Program.time > launchMissileCooldown && target.shield > 300000)
            {
                launchMissileCooldown = Program.time + 1000;
                if (!selectedTarget)
                {
                    bot.SelectTarget(ref target);
                }
                var missile = bot.inventory.GetItem(Program.MissileNames);
                if (missile == null)
                {
                    var ammoCrate = bot.inventory.GetItem(Program.MissileCrateNames);
                    if (ammoCrate != null)
                    {
                        // Potential place to open ammo crates if desired
                    }
                }
                else
                {
                    bot.inventory.UseItem(missile);
                }
            }

            // Auras
            // — Travel Aura — 
            if (TravelAuraEnabled)
            {
                var aura = bot.inventory.GetItem(Program.TravelAuraNames);
                if (aura != null && !aura.isEquipped)
                    bot.inventory.UseItem(aura);
            }

            // — Combat Auras — 
            if (CombatAurasEnabled)
            {
                // disable travel aura
                var travelAura = bot.inventory.GetItem(Program.TravelAuraNames);
                if (travelAura != null && travelAura.isEquipped)
                    bot.inventory.UseItem(travelAura);
            }

            lastTargetId = targetId;
            LogCombatState("Fighting");
            return true;
        }
    }


    internal class CombatAI_FC : CombatAI
    {
        public override string name => "FC";
        private long fighterCooldown;
        private bool hasFighters;
        private Dictionary<string, int> fighters = new();
        private long checkFightersCooldown;


        public override void Start(BotInstance bot)
        {
            base.Start(bot);
            bot.gameChat.onNewChatMessage += OnNewChatMessage;
            bot.inventory.Update();
            hasFighters = true;

            foreach (var fighterName in Program.FighterNames)
            {
                var fighterItem = bot.inventory.GetItem(fighterName);
                if (fighterItem != null)
                {
                    fighters.Add(fighterName, fighterItem.quantity);
                }
                fighterItem = bot.inventory.GetItem("Destroyed " + fighterName);
                if (fighterItem != null)
                {
                    if (fighters.ContainsKey(fighterName))
                    {
                        fighters[fighterName] += fighterItem.quantity;
                    }
                    else
                    {
                        fighters.Add(fighterName, fighterItem.quantity);
                    }
                }
            }
        }

        private void OnNewChatMessage(GameChat.ChatMessage message)
        {
            if (message.message.Contains("maximum capacity") || message.message.Contains("Not enough energy to charge"))
            {
                fighterCooldown = Program.time + 5 * 1000;
            }
            if (message.message.Contains("cannot launch a destroyed fighter"))
            {
                bot.needRepair = true;
                fighterCooldown = Program.time + 1 * 1000;
            }
        }

        public override bool Update(bool allowMovement, bool allowRotation, out bool moved, float maxTargetRange = 2000, Entity? priorityTarget = null)
        {
            moved = false;
            target = priorityTarget;
            // Check fighter state
            if (Program.time > checkFightersCooldown && !bot.needRepair)
            {
                checkFightersCooldown = Program.time + 5000;
                int totalFightersSum = 0;
                int totalFightersCurrent = 0;
                int destroyedFighters = 0;
                var enumerator = fighters.GetEnumerator();
                while (enumerator.MoveNext())
                {
                    totalFightersSum += enumerator.Current.Value;
                    var f = bot.inventory.GetItem(enumerator.Current.Key);
                    if (f != null)
                    {
                        totalFightersCurrent += f.quantity;
                    }
                    f = bot.inventory.GetDestroyedItem(enumerator.Current.Key);
                    if (f != null)
                    {
                        destroyedFighters += f.quantity;
                    }
                }

                if (destroyedFighters > 4)
                {
                    bot!.LogSpecial("Going to repair fighters");
                    bot!.needRepair = true;
                }
            }

            // Priority target
            if (target == null) GetPriorityTarget();
            // Normal target
            if (target == null) GetTarget(maxTargetRange);

            bool targetIsIrradiated = false;
            if (target != null)
            {
                targetIsIrradiated = bot.entityList.irradiatedShips.Contains(target);
            }
            // Mark as enemy
            if (target != null && !targetIsIrradiated && targetId != lastTargetId)
            {
                bot.SelectTarget(ref target);
                bot.MarkAsEnemy();
            }
            // Unshoot
            if (target == null)
            {
                bot.Shoot(false);
                lastTargetId = targetId;
                return false;
            }
            // Tractor
            /*
            if (!bot.tractorUsedThisFrame)
            {
                bot.Tractor(target);
            }
            */

            // Fighters
            float targetDistance = bot.playerEntity.Distance(target);
            Inventory.Item fighterItem = bot.inventory.GetItem(fighters.Select(e => e.Key).ToArray());
            if (fighterItem != null && !targetIsIrradiated && targetDistance <= 3000 && Program.time > fighterCooldown)
            {
                bot.SelectTarget(ref target);
                bot.inventory.UseItem(fighterItem);
            }
            // If target not visible then move to it
            if (!target.isVisible && allowMovement)
            {
                bot.Autopilot(ref target);
                moved = true;
            }


            if (targetIsIrradiated && !bot.weaponUsedThisFrame)
                {
                 var dist = bot.playerEntity.Distance(target);
                var w = GetOptimalWeapon(dist) ?? GetHighestDpsWeapon();
                var weaponItem = bot.inventory.GetItem(w.name);
                if (weaponItem == null)
                {
                        lastTargetId = targetId;
                        return false;
                }

                    var FCWeapon = bot.GetSelectedWeaponName();
                    if (FCWeapon != weaponItem.name)
                    {
                        bot.inventory.UseWeapon(weaponItem);
                    }
                    var mask = new List<int>() { Entity.EntityTypes.star, Entity.EntityTypes.planet, Entity.EntityTypes.wormhole };
                    if (allowMovement && bot.Raycast(bot.playerEntity.position, target.position, mask, 0) != null)
                    {
                        bot.Autopilot(ref target);
                        bot.Shoot(true);
                        moved = true;
                    }
                    else
                    {
                        bot.SelectTarget(ref target);
                        bot.Shoot(true);
                        if (allowMovement)
                        {
                            if (bot.playerEntity.Distance(target) > 1000)
                            { // Replace with weapon range
                                bot.TryUseSpeedUp(target);
                                bot.Autopilot(ref target);
                                moved = true;
                            }
                            else
                            {
                                bot.StopShip();
                                bot.RotateTowards(ref target);
                                moved = true;
                            }
                        }
                    }
            }
            else if (allowMovement)
            {
                    if (target != null && Vector2.Distance(bot.playerEntity.position, target.position) > 2000)
                    {
                        bot.Autopilot(ref target);
                        moved = true;
                    }
                    else bot.StopShip();
            }
            
            lastTargetId = targetId;
            return true;
        }
    }

    internal class CombatAI_SquadFC : CombatAI
    {
        public override string name => "Squad FC";
        private long fighterCooldown;
        private bool hasFighters;
        private Dictionary<string, int> fighters = new();
        private long checkFightersCooldown;
        public static bool FieldAmplifierEnabled { get; set; } = false;
        public static bool TravelAuraEnabled { get; set; } = false;
        public static bool CombatAurasEnabled { get; set; } = false;

        public override void Start(BotInstance bot)
        {
            base.Start(bot);
            bot.gameChat.onNewChatMessage += OnNewChatMessage;
            bot.inventory.Update();
            hasFighters = true;

            foreach (var fighterName in Program.FighterNames)
            {
                var fighterItem = bot.inventory.GetItem(fighterName);
                if (fighterItem != null)
                {
                    fighters.Add(fighterName, fighterItem.quantity);
                }
                fighterItem = bot.inventory.GetItem("Destroyed " + fighterName);
                if (fighterItem != null)
                {
                    if (fighters.ContainsKey(fighterName))
                    {
                        fighters[fighterName] += fighterItem.quantity;
                    }
                    else
                    {
                        fighters.Add(fighterName, fighterItem.quantity);
                    }
                }
            }
        }

        private void OnNewChatMessage(GameChat.ChatMessage message)
        {
            if (message.message.Contains("maximum capacity"))
            {
                //Program.Log("[DEBUG] Fighter Bay is full. Setting cooldown.");
                fighterCooldown = Program.time + 30000; // 30 seconds cooldown
            }
            else if (message.message.Contains("Not enough energy to charge"))
            {
                //Program.Log("[DEBUG] Not enough energy, delaying fighter launch.");
                fighterCooldown = Program.time + 5000; // Shorter cooldown for energy shortage
            }
            else if (message.message.Contains("cannot launch a destroyed fighter"))
            {
                bot.needRepair = true;
                fighterCooldown = Program.time + 1000;
            }
        }

        public override bool Update(bool allowMovement, bool allowRotation, out bool moved, float maxTargetRange = 2000, Entity? priorityTarget = null)
        {
            moved = false;
            target = priorityTarget;
            // Check fighter state
            if (Program.time > checkFightersCooldown && !bot.needRepair)
            {
                checkFightersCooldown = Program.time + 5000;
                int totalFightersSum = 0;
                int totalFightersCurrent = 0;
                int destroyedFighters = 0;
                var enumerator = fighters.GetEnumerator();
                while (enumerator.MoveNext())
                {
                    totalFightersSum += enumerator.Current.Value;
                    var f = bot.inventory.GetItem(enumerator.Current.Key);
                    if (f != null)
                    {
                        totalFightersCurrent += f.quantity;
                    }
                    f = bot.inventory.GetDestroyedItem(enumerator.Current.Key);
                    if (f != null)
                    {
                        destroyedFighters += f.quantity;
                    }
                }

                if (destroyedFighters > 4)
                {
                    bot!.LogSpecial("Going to repair fighters");
                    bot!.needRepair = true;
                }
            }

            // Priority target
            if (target == null) GetPriorityTarget();
            // Normal target
            if (target == null) GetTarget(maxTargetRange);

            string targetName = target != null ? target.name : "None";
            string shipName = target != null && !string.IsNullOrEmpty(target.shipname) ? target.shipname : "Unknown";

            // 🔹 Fix implicit conversion from double to float
            float shieldPercentage = target != null ? (float)(target.shieldPercent) : 0f;
            float energyPercentage = target != null ? (float)(target.energyPercent) : 0f;

            // 🔹 Rename 'distance' to 'targetDistance' to avoid CS0128 error

            // 🔹 Corrected label format
            string targetInfo = $"{targetName} ({shipName}) | Shields: {shieldPercentage:F1}% | Energy: {energyPercentage:F1}% ";
            if (BotWindow.instance != null)
            {
                BotWindow.instance?.UpdateBotTarget(bot.playerEntity.name, targetInfo);
            }

            bool targetIsIrradiated = false;
            if (target != null)
            {
                targetIsIrradiated = bot.entityList.irradiatedShips.Contains(target);
            }
            // Mark as enemy
            if (target != null && !targetIsIrradiated && targetId != lastTargetId)
            {
                bot.SelectTarget(ref target);
                bot.MarkAsEnemy();
            }
            // Unshoot
            if (target == null)
            {
                bot.Shoot(false);
                lastTargetId = targetId;
                return false;
            }

            // ——— FIELD AMPLIFIER USAGE ———
            if (FieldAmplifierEnabled && target != null && bot.playerEntity.energyPercent > 0.5f)
            {
                var amp = bot.inventory.GetItem(Program.FieldAmplifierNames);
                if (amp != null)
                {
                    amp.Read(amp.address, bot);
                    if (amp.charge >= 1)
                        bot.inventory.UseItem(amp);
                }
            }
            // Tractor

            //if (!bot.tractorUsedThisFrame)
            //{
            //    bot.Tractor(target);
            //}

            // Fighters
            float targetDistance = bot.playerEntity.Distance(target);
            Inventory.Item fighterItem = bot.inventory.GetItem(fighters.Select(e => e.Key).ToArray());
            if (fighterItem != null && targetDistance <= 3000 && Program.time > fighterCooldown)
            {
                bot.SelectTarget(ref target);
                bot.inventory.UseItem(fighterItem);
            }
            // — Travel Aura — 
            if (TravelAuraEnabled)
            {
                var aura = bot.inventory.GetItem(Program.TravelAuraNames);
                if (aura != null && !aura.isEquipped)
                    bot.inventory.UseItem(aura);
            }

            // — Combat Auras — 
            if (CombatAurasEnabled)
            {
                var dpeAura = bot.inventory.GetItem(Program.DPEAuraNames);
                if (dpeAura != null && !dpeAura.isEquipped)
                    bot.inventory.UseItem(dpeAura);
            }
            var weaponItem = bot.inventory.GetItem(Program.MainWeapons);

            lastTargetId = targetId;
            return true;
        }
    }

    internal class CombatAI_Sniper : CombatAI
    {
        public override string name => "Sniper";

        public override bool Update(bool allowMovement, bool allowRotation, out bool moved, float maxTargetRange = 4000, Entity? priorityTarget = null)
        {
            moved = false;
            target = priorityTarget;

            // Acquire target
                if (target == null) GetPriorityTarget();
                if (target == null) GetTarget(maxTargetRange);

            if (target == null)
            {
                bot!.Shoot(false);
                lastTargetId = 0;
                return false;
            }

            // Compute distances and weapon
            float dist = Vector2.Distance(bot.playerEntity.position, target.position);
            var weapon = GetOptimalWeapon(dist) ?? GetHighestDpsWeapon();

            if (weapon == null)
            {
                if (allowMovement)
                    bot.StopShip();
                bot.Shoot(false);
                return false;
            }

            float weaponRange = weapon.range;
            float idealMinRange = weaponRange * 0.8f;
            float idealMaxRange = weaponRange * 0.9f;

            // Reposition to stay in ideal range band
            if (allowMovement)
            {
                if (dist < idealMinRange || dist > idealMaxRange)
                {
                    // Move to a point at ideal range
                    var toTarget = (bot.playerEntity.position - target.position).normalized;
                    var desiredPosition = target.position + toTarget * ((idealMinRange + idealMaxRange) / 2f);
                    bot.Autopilot(desiredPosition);
                    moved = true;
                }
                else
                {
                    bot.StopShip(); // Already in ideal range
                }
            }


            // Weapon selection and use
            var weaponItem = bot.inventory.GetItem(weapon.name);
            bot.inventory.UseItem(weaponItem);

            // Only fire if within ideal range and at low speed
            if (dist >= idealMinRange && dist <= weaponRange && bot.playerEntity.speed < 40)
            {
                var rangerDevice = bot.inventory.GetItem(Program.RangerDevice);
                if (rangerDevice != null && rangerDevice.charge == 1)
                {
                    bot.StopShip();
                    bot.SelectTarget(ref target);
                    bot.Shoot(true);
                }
                else
                {
                    bot.Shoot(true);
                }
            }
            else
            {
                bot.Shoot(false);
            }

            bot.SelectTarget(ref target);
            lastTargetId = target.id;
            LogCombatState("Fighting");
            return true;
        }
    }

    internal class CombatAI_SpeedDemon : CombatAI
    {
        public override string name => "SpeedDemon";

        private bool clockwise = true;
        private long dirFlipTime = 0;
        private long radiusFlipTime = 0;
        private float currentRadius = 0f;
        private long lastAutopilotTime = 0;
        private long lastRotateTime = 0;
        private long rotateInterval = 0;
        private static readonly Random rnd = new Random();

        public override void Start(BotInstance bot)
        {
            base.Start(bot);
            bot.inventory.Update();
            targetMode = TargetMode.Nearest;

            dirFlipTime = Program.time + RandomInterval(3000, 2000);
            radiusFlipTime = Program.time + RandomInterval(1000, 2000);
            lastAutopilotTime = 0;
            lastRotateTime = 0;
        }

        private long RandomInterval(int baseMs, int jitterMs)
            => baseMs + (long)(rnd.NextDouble() * jitterMs);

        private float RandomRadius(float range)
            => range * (0.4f + (float)rnd.NextDouble() * 0.4f);

        public override bool Update(
            bool allowMovement,
            bool allowRotation,
            out bool moved,
            float maxTargetRange = 20000,
            Entity? priorityTarget = null)
        {
            moved = false;

            target = priorityTarget;
            if (bot.ai is not AI_FarmAnatolia)
            {
                if (target == null) GetPriorityTarget();
                if (target == null) GetTarget(maxTargetRange);
            }
            else
            {
                target = GetSpeedDemonTarget(priorityTarget, maxTargetRange);
            }
            if (target == null)
            {
                bot.Shoot(false);
                lastTargetId = 0;
                return false;
            }

            float dist = Vector2.Distance(bot.playerEntity.position, target.position);
            var weapon = GetOptimalWeapon(dist) ?? GetHighestDpsWeapon();
            float wRange = weapon.range;
            float maxW = bot.weapons.Max(w => w.range);

            if (currentRadius <= 0f)
                currentRadius = RandomRadius(maxW);

            if (Program.time > dirFlipTime)
            {
                clockwise = !clockwise;
                dirFlipTime = Program.time + RandomInterval(10000, 5000);
            }

            if (Program.time > radiusFlipTime)
            {
                currentRadius = RandomRadius(maxW);
                radiusFlipTime = Program.time + RandomInterval(2000, 1200);
            }

            var bestPoint = ComputeBestOrbitPoint(target, wRange);

            var obstacle = bot.Raycast(bot.playerEntity.position, target.position,
                                       new List<int> {
                                       Entity.EntityTypes.star,
                                       Entity.EntityTypes.planet,
                                       Entity.EntityTypes.wormhole,
                                       Entity.EntityTypes.moon },
                                       bot.playerEntity.id);

            bool clearLOS = obstacle == null ||
                            Vector2.Distance(target.position, obstacle.position) <
                            Vector2.Distance(bot.playerEntity.position, obstacle.position);

            if (allowMovement && Program.time > lastAutopilotTime + 300)
            {
                bot.Autopilot(bestPoint);
                lastAutopilotTime = Program.time;
                moved = true;
            }

            if (allowRotation && Program.time > lastRotateTime + rotateInterval)
            {
                bot.RotateTowards(ref target);
                lastRotateTime = Program.time;
                rotateInterval = RandomInterval(200, 300);
                moved = true;
            }
            bot.SelectTarget(target.id);
            if (dist <= wRange && clearLOS)
            {
                bot.SelectTarget(target.id);
                UseCombatItems();
                bot.Shoot(true);
            }
            else
            {
                bot.Shoot(false);
            }

            if (targetId != lastTargetId)
                bot.SelectTarget(ref target);
            lastTargetId = targetId;

            return true;

            Vector2 ComputeBestOrbitPoint(Entity target, float range)
            {
                int candidateCount = 12;
                float radius = currentRadius;
                Vector2 bestPoint = target.position;
                float bestScore = float.MinValue;

                var nearbyEnemies = bot.entityList.allShips
                    .Where(e => e.teamname == "Anatolians" && e.id != target.id)
                    .Where(e => Vector2.Distance(e.position, target.position) < 5000f)
                    .ToList();

                for (int i = 0; i < candidateCount; i++)
                {
                    float angle = (MathF.PI * 2 / candidateCount) * i;
                    Vector2 offset = new Vector2(MathF.Cos(angle), MathF.Sin(angle)) * radius;
                    Vector2 point = target.position + offset;

                    float enemyScore = nearbyEnemies.Sum(e => Vector2.Distance(point, e.position));
                    var blocker = bot.Raycast(point, target.position, new List<int> {
                    Entity.EntityTypes.star,
                    Entity.EntityTypes.planet,
                    Entity.EntityTypes.wormhole,
                    Entity.EntityTypes.moon }, bot.playerEntity.id);

                    bool goodLOS = blocker == null || Vector2.Distance(target.position, blocker.position) < Vector2.Distance(point, blocker.position);

                    float score = enemyScore + (goodLOS ? 10000f : -5000f);
                    if (score > bestScore)
                    {
                        bestScore = score;
                        bestPoint = point;
                    }
                }
                return bestPoint;
            }

            void UseCombatItems()
            {
                var sdTrack = bot.inventory.GetItem(Program.SDTracker);
                var sdTweak = bot.inventory.GetItem(Program.SDTweak);
                var sdDevice = bot.inventory.GetItem(Program.SDDevice);

                bot.inventory.UseItem(sdTweak);
                bot.inventory.UseItem(sdTrack);

                if (bot.playerEntity.energyPercent < 0.15f && sdDevice.charge > 0.1f)
                    FireSDDevice();
                else if (bot.playerEntity.energyPercent < 0.5f && sdDevice.charge > 0.3f)
                    FireSDDevice();

                void FireSDDevice()
                {
                    bot.inventory.UseItem(sdDevice);
                    bot.SendKey('6');
                }
            }
        }
    }

    internal class CombatAI_SquadSpeedDemon : CombatAI
    {
        public override string name => "Squad Demon";

        private static readonly Random rnd = new Random();

        public override void Start(BotInstance bot)
        {
            base.Start(bot);
            // …
            // Instead of nextDirFlip = Program.time;
            nextDirFlip = Program.time + RandomInterval(0, 2000);
            lastOrbitTime = Program.time;
        }

        // — Helper fields & methods at class scope — 
        private bool clockwise = true;
        private long nextDirFlip = 0;
        private float orbitRadius = 0f;
        private long lastOrbitTime = 0;
        private float orbitAngle = 0f;
        // Radians per millisecond—we’ll sweep a full circle in ~10 seconds:
        private const float OrbitSpeed = (MathF.PI * 2) / 10000f;

        private long RandomInterval(int baseMs, int jitterMs)
            => baseMs + (long)(rnd.NextDouble() * jitterMs);

        private float RandomRadius(float min, float max)
            => min + (float)rnd.NextDouble() * (max - min);

        public override bool Update(
            bool allowMovement,
            bool allowRotation,
            out bool moved,
            float maxTargetRange = 3000,
            Entity? priorityTarget = null)
        {
            moved = false;

            // —— EXISTING TARGETING LOGIC ——
            target = priorityTarget;
            if (bot.ai is not AI_FarmAnatolia)
            {
                if (target == null) GetPriorityTarget();
                if (target == null) GetTarget(maxTargetRange);
            }
            else
            {
                target = GetSpeedDemonTarget(priorityTarget, maxTargetRange);
            }
            if (target == null)
            {
                bot.Shoot(false);
                lastTargetId = 0;
                BotInstance? engineerBot = Program.bots.FirstOrDefault(b => b.name == "Morphine");

                if (engineerBot == null)
                {
                    engineerBot = Program.bots.FirstOrDefault(b => b.botSettings.squadRole == AI_Assist.Role.FC);
                }
                bot.Autopilot(engineerBot.playerEntity.position);
                return false;
            }
            // ——————————————————————————

            // get distance & weapons
            float dist = Vector2.Distance(bot.playerEntity.position, target.position);
            var weapon = GetOptimalWeapon(dist) ?? GetHighestDpsWeapon();
            float wRange = weapon.range;
            float maxW = bot.weapons.Max(w => w.range);

            // — Orbit parameters — 
            // On first call or when it's time, flip direction & pick new orbit radius
            if (Program.time >= nextDirFlip)
            {
                clockwise = !clockwise;
                orbitRadius = RandomRadius(0.6f * maxW, 1.0f * maxW);
                nextDirFlip = Program.time + RandomInterval(300, 5000);
            }

            // 2) Compute how much time’s passed since last frame
            long now = Program.time;
            float dtMillis = (now - lastOrbitTime);

            // 3) Advance angle by speed × time
            orbitAngle += (clockwise ? 1 : -1) * OrbitSpeed * dtMillis;

            // 4) Wrap angle to [0, 2π) to avoid overflow
            orbitAngle %= (MathF.PI * 2);

            // 5) Remember this timestamp for the next tick
            lastOrbitTime = now;

            // 6) Compute the orbit point
            Vector2 offset = new Vector2(MathF.Cos(orbitAngle), MathF.Sin(orbitAngle)) * orbitRadius;
            Vector2 movePoint = target.position + offset;

            // — Movement & Rotation — 
            if (allowMovement)
            {
                bot.Autopilot(movePoint);
                moved = true;
            }
            if (allowRotation)
            {
                bot.RotateTowards(ref target);
                moved = true;
            }

            // — Target & Shoot — 
            bot.SelectTarget(target.id);
            bool inRange = dist <= wRange;
            var blocker = bot.Raycast(bot.playerEntity.position, target.position,
                                      new List<int> {
                                  Entity.EntityTypes.star,
                                  Entity.EntityTypes.planet,
                                  Entity.EntityTypes.wormhole,
                                  Entity.EntityTypes.moon },
                                      bot.playerEntity.id);
            bool clearLOS = blocker == null ||
                            Vector2.Distance(target.position, blocker.position) <
                            Vector2.Distance(bot.playerEntity.position, blocker.position);

            if (inRange && clearLOS)
            {
                UseCombatItems();
                bot.Shoot(true);
            }
            else
            {
                bot.Shoot(false);
            }

            lastTargetId = target.id;
            return true;

            void UseCombatItems()
            {
                var sdTrack = bot.inventory.GetItem(Program.SDTracker);
                var sdTweak = bot.inventory.GetItem(Program.SDTweak);
                var sdDevice = bot.inventory.GetItem(Program.SDDevice);

                bot.inventory.UseItem(sdTweak);
                bot.inventory.UseItem(sdTrack);

                if (bot.playerEntity.energyPercent < 0.15f && sdDevice.charge > 0.1f)
                    FireSDDevice();
                else if (bot.playerEntity.energyPercent < 0.5f && sdDevice.charge > 0.3f)
                    FireSDDevice();

                void FireSDDevice()
                {
                    bot.inventory.UseItem(sdDevice);
                    bot.SendKey('6');
                }
            }
        }
    }
}
