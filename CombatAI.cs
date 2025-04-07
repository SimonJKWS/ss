namespace ssbot_6_cs {
    internal abstract class CombatAI {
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

        protected void GetPriorityTarget() {
            var targetEntity = bot!.entityList.GetEntityByID(priorityTargetId);
            if(targetEntity != null) target = targetEntity;
        }
        protected virtual void GetTarget(float maxTargetRange) {
            if(targetId != 0) {
                target = bot!.entityList.GetEntityByID(targetId);
                if(target == null) targetId = 0;
                else {
                    if(target.Distance(bot.playerEntity) > maxTargetRange) targetId = 0;
                }
            }
            if(targetId == 0 || target == null) {
                switch(targetMode) {
                    case TargetMode.Weakest:
                        target = bot!.entityList.GetWeakest(bot.entityList.viableAndVisibleTargets, maxTargetRange);
                        if(target == null) target = bot.entityList.GetWeakest(bot.entityList.viableTargets, maxTargetRange);
                        break;
                    case TargetMode.Nearest:
                        target = bot!.entityList.GetNearest(bot.entityList.viableAndVisibleTargets, bot.playerEntity.position, maxTargetRange);
                        if(target == null) target = bot.entityList.GetNearest(bot.entityList.viableTargets, bot.playerEntity.position, maxTargetRange);
                        break;
                    default:
                        break;
                }
                if(target == null) target = bot.entityList.GetNearest(bot.entityList.irradiatedShips, bot.playerEntity.position, maxTargetRange);
                if(target != null) targetId = target.id;
            }
        }

        public void SetPriorityTarget(uint targetId) {
            priorityTargetId = targetId;
        }

        public Weapon GetHighestDpsWeapon() {
            return bot!.weapons!.OrderByDescending(e => e.dps).FirstOrDefault()!;
        }

        public Weapon GetOptimalWeapon(float range) {
            return bot!.weapons!.Where(e => e.range > range && (range < 100 || e.range > 500)).OrderByDescending(e => e.dps).FirstOrDefault()!;
        }

        protected void MarkEnemy() {
            if(lastTargetId != target.id || markEnemyCooldown < Program.time) {
                markEnemyCooldown = Program.time + 5000;
                bot!.MarkAsEnemy();
            }
        }
    }

    internal class CombatAI_Gunner: CombatAI {
        public override string name => "Gunner";

        private long launchMissileCooldown, openAmmoCooldown;

        public override void Start(BotInstance bot) {
            base.Start(bot);
            bot.gameChat.onNewChatMessage += OnNewChatMessage;
        }

        private void OnNewChatMessage(GameChat.ChatMessage message) {
            if(message.message.Contains("Too far from target") || message.message.Contains("at maximum capacity")) {
                launchMissileCooldown = Program.time + 5000;
            }
        }

        public override bool Update(bool allowMovement, bool allowRotation, out bool moved, float maxTargetRange = 2000, Entity? priorityTarget = null)
        {
            moved = false;

            // Step 1: Identify the Engineer bot
            BotInstance? engineerBot = Program.bots.FirstOrDefault(b => b.botSettings.squadRole == AI_Assist.Role.Engi);
            if (engineerBot == null || engineerBot.playerEntity == null)
            {
                bot.LogAction("Engineer bot not found or invalid. Skipping combat.");
                bot.StopShip();
                bot.Shoot(false);
                return false;
            }

            // Step 2: Compute distances
            float engineerDistance = Vector2.Distance(bot.playerEntity.position, engineerBot.playerEntity.position);

            // Step 3: Restrict movement if beyond allowed range
            if (engineerDistance >= 2000f)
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
            float shieldPercentage = target != null ? (float)(target.shield / target.shieldMax * 100) : 0f;
            float energyPercentage = target != null ? (float)(target.energy / target.energyMax * 100) : 0f;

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
            float maxAllowedDistance = 2000f + selectedWeapon.range; // Allowable range to engage target

            // Step 6: Check if the target is too far away
            if (engineerToTargetDist > maxAllowedDistance)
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
                        //if (allowRotation) bot.RotateTowards(ref target);
                    }

                    if (dist < w.range * 1.1f) bot.Shoot(true);
                }
            }
            else if (allowMovement)
            {
                bot.StopShip();
            }

            // Step 8: Missile Logic
            if (Program.time > launchMissileCooldown && target.shield > 100000)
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

            lastTargetId = targetId;
            LogCombatState("Fighting");
            return true;
        }
    }
    internal class CombatAI_FC: CombatAI {
        public override string name => "FC";
        private long fighterCooldown;
        private bool hasFighters;
        private Dictionary<string, int> fighters = new();
        private long checkFightersCooldown;

        public override void Start(BotInstance bot) {
            base.Start(bot);
            bot.gameChat.onNewChatMessage += OnNewChatMessage;
            bot.inventory.Update();
            hasFighters = true;

            foreach(var fighterName in Program.FighterNames) {
                var fighterItem = bot.inventory.GetItem(fighterName);
                if(fighterItem != null) {
                    fighters.Add(fighterName, fighterItem.quantity);
                }
                fighterItem = bot.inventory.GetItem("Destroyed " + fighterName);
                if(fighterItem != null) {
                    if(fighters.ContainsKey(fighterName)) {
                        fighters[fighterName] += fighterItem.quantity;
                    } else {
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

            // Check fighter state (Prevent unnecessary actions)
            if (Program.time > checkFightersCooldown && !bot.needRepair)
            {
                checkFightersCooldown = Program.time + 5000;
                int totalFightersSum = 0;
                int totalFightersCurrent = 0;
                int destroyedFighters = 0;

                foreach (var fighterName in fighters.Keys)
                {
                    var f = bot.inventory.GetItem(fighterName);
                    if (f != null)
                        totalFightersCurrent += f.quantity;

                    var destroyedFighter = bot.inventory.GetDestroyedItem(fighterName);
                    if (destroyedFighter != null)
                        destroyedFighters += destroyedFighter.quantity;
                }

                if (destroyedFighters > 4)
                {
                    bot!.LogSpecial("Going to repair fighters");
                    bot!.needRepair = true;
                }
            }

            // 🔁 From Gunner: Step 1 - Identify Engineer
            BotInstance? engineerBot = Program.bots.FirstOrDefault(b => b.botSettings.squadRole == AI_Assist.Role.Engi);
            if (engineerBot == null || engineerBot.playerEntity == null)
            {
                bot.LogAction("Engineer bot not found or invalid. Skipping combat.");
                bot.StopShip();
                bot.Shoot(false);
                return false;
            }

            // 🔁 Step 2: Compute distance to Engineer
            float engineerDistance = Vector2.Distance(bot.playerEntity.position, engineerBot.playerEntity.position);

            // 🔁 Step 3: Restrict movement if beyond allowed range
            if (engineerDistance >= 2000f)
            {
                bot.LogAction("Too far from Engineer (>2000 units), moving closer.");
                if (allowMovement)
                {
                    bot.Autopilot(engineerBot.playerEntity.position);
                    moved = true;
                }
                bot.Shoot(false);
                return false; // Skip further combat logic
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
            //if(!bot.tractorUsedThisFrame) {
            //    bot.Tractor(target);
            //}

            // 🔁 From Gunner: Step 5 - Check target distance from Engineer
            float fcToTargetDist = Vector2.Distance(bot.playerEntity.position, target.position);
            float engineerToTargetDist = Vector2.Distance(engineerBot.playerEntity.position, target.position);

            float maxAllowedDistance = 2000f;

            if (engineerToTargetDist > maxAllowedDistance)
            {
                bot.LogAction($"Target too far from bot ({fcToTargetDist} units), repositioning.");
                Vector2 directionToTarget = target.position - engineerBot.playerEntity.position;
                if (directionToTarget.x != 0 || directionToTarget.y != 0) directionToTarget.Normalize();

                Vector2 idealPosition = engineerBot.playerEntity.position + directionToTarget * 2000f;

                if (allowMovement)
                {
                    bot.Autopilot(idealPosition);
                    moved = true;
                }
                bot.Shoot(false);
                return false;
            }

            // **🔹 Optimized Fighter Deployment**
            float targetDistance = bot.playerEntity.Distance(target);
            int deployedFighters = bot.GetDeployedFighters();
            int fightersNeeded = Math.Max(0, 4 - deployedFighters); // ✅ Ensure fightersNeeded is never negative
            bool canLaunch = Program.time > fighterCooldown;

            if (fightersNeeded > 0 && canLaunch && targetDistance <= 3000)
            {
                var fighterItem = bot.inventory.GetItem(fighters.Select(e => e.Key).ToArray());

                if (fighterItem != null && fighterItem.quantity >= fightersNeeded) // ✅ Check if enough fighters are available
                {
                    bot.SelectTarget(ref target);

                    for (int i = 0; i < fightersNeeded; i++)
                    {
                        // ✅ Delay to prevent launch issues
                        Task.Delay(200);

                        bot.inventory.UseFighterItem(fighterItem);
                        deployedFighters++;
                        //Program.Log($"[DEBUG] Launched fighter: {fighterItem.name}. Fighters deployed: {deployedFighters}");
                    }

                    // ✅ Set cooldown ONLY if fighters were launched successfully
                    fighterCooldown = Program.time + 3000; // Short 3-second cooldown to prevent spamming
                }
                else
                {
                    //bot.Log($"[ERROR] Not enough fighters available. Needed: {fightersNeeded}, Available: {fighterItem?.quantity ?? 0}");
                }
            }

            var weaponItem = bot.inventory.GetItem(Program.MainWeapons);
            // Firing on irradiated ships
            if (weaponItem != null)
            {
                if (targetIsIrradiated && !bot.weaponUsedThisFrame)
                {
                    if (weaponItem == null)
                    {
                        lastTargetId = targetId;
                        return false;
                    }
                    else
                    {
                        var selectedWeapon = bot.GetSelectedWeaponName(); // Get the currently selected weapon

                        // Only switch weapons if the selected weapon is incorrect
                        if (selectedWeapon != weaponItem.name)
                        {
                            bot.inventory.UseWeapon(weaponItem);
                        }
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
                            if (bot.playerEntity.Distance(target) > 1200)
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
            }
            lastTargetId = targetId;
            return true;
        }
    }

    internal class CombatAI_Sniper: CombatAI {
        public override string name => "Sniper";

        public override bool Update(bool allowMovement, bool allowRotation, out bool moved, float maxTargetRange = 4000, Entity? priorityTarget = null) {           
            moved = false;
            // Step 1: Identify the Engineer bot
            BotInstance? engineerBot = Program.bots.FirstOrDefault(b => b.botSettings.squadRole == AI_Assist.Role.Engi);
            if (engineerBot == null || engineerBot.playerEntity == null)
            {
                bot.LogAction("Engineer bot not found or invalid. Skipping combat.");
                bot.StopShip();
                bot.Shoot(false);
                return false;
            }

            // Step 2: Compute distances
            float engineerDistance = Vector2.Distance(bot.playerEntity.position, engineerBot.playerEntity.position);

            // Step 3: Restrict movement if beyond allowed range
            if (engineerDistance >= 500f)
            {
                bot.LogAction("Too far from Engineer (>500 units), moving closer.");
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
            float shieldPercentage = target != null ? (float)(target.shield / target.shieldMax * 100) : 0f;
            float energyPercentage = target != null ? (float)(target.energy / target.energyMax * 100) : 0f;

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
            float sniperToTargetDist = Vector2.Distance(bot.playerEntity.position, target.position);
            float engineerToTargetDist = Vector2.Distance(engineerBot.playerEntity.position, target.position);

            Weapon selectedWeapon = GetOptimalWeapon(sniperToTargetDist) ?? GetHighestDpsWeapon();
            float maxAllowedDistance = 500f + selectedWeapon.range; // Allowable range to engage target

            // Step 6: Check if the target is too far away
            if (engineerToTargetDist > maxAllowedDistance)
            {
                bot.LogAction($"Target too far from bot ({sniperToTargetDist - selectedWeapon.range} units), repositioning.");

                // Find a midpoint position between Engineer and Target
                Vector2 directionToTarget = target.position - engineerBot.playerEntity.position;
                if (directionToTarget.x != 0 || directionToTarget.y != 0) directionToTarget.Normalize();

                Vector2 idealPosition = engineerBot.playerEntity.position + directionToTarget * 500f;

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
                        if (allowRotation) bot.RotateTowards(ref target);
                    }

                    if (dist < w.range * 1.1f) bot.Shoot(true);
                }
            }
            else if (allowMovement)
            {
                bot.StopShip();
            }

            lastTargetId = target.id;
            LogCombatState("Fighting");
            return true;
        }
    }
}
