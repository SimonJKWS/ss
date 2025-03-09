using System;
using System.Collections.Generic;
using System.Windows.Forms;
using static ssbot_6_cs.AI_Assist;

namespace ssbot_6_cs
{
    // Helper class for UI display.
    public class CommandEntry
    {
        public Keys Key { get; set; }
        public string Description { get; set; }
        public override string ToString()
        {
            return $"{Key} - {Description}";
        }
    }

    public static class CommandRegistry
    {
        // Dictionary mapping keys F1 through F12 to command actions.
        public static Dictionary<Keys, Action> HotkeyCommands = new Dictionary<Keys, Action>
        {
            { Keys.F1, CommandAPToLeader },
            { Keys.F2, CommandAPToLeaderTarget },
            { Keys.F3, CommandSetPriorityTarget },
            { Keys.F4, CommandAPToLeaderTargetSpeedUp },
            { Keys.F5, CommandWarpAllExceptLeader },
            { Keys.F6, CommandUnsetPriorityTarget },
            { Keys.F7, CommandUnsetForcedGalaxy },
            { Keys.F8, CommandRoleBasedFormation }, // New: Role-based formation
            { Keys.F9, CommandF9 },
            { Keys.F10, CommandStopShipsInSameGalAsLeader },
            { Keys.F11, CommandGetToLeadersGal },
            { Keys.F12, CommandSetLeader }
        };

        // List of command entries for UI display.
        public static List<CommandEntry> CommandEntries = new List<CommandEntry>
        {
            new CommandEntry { Key = Keys.F1, Description = "Autopilot to Leader" },
            new CommandEntry { Key = Keys.F2, Description = "Autopilot to Leader's Target" },
            new CommandEntry { Key = Keys.F3, Description = "Set Priority Target" },
            new CommandEntry { Key = Keys.F4, Description = "AP to Leader's Target + Speed Up" },
            new CommandEntry { Key = Keys.F5, Description = "Warp All Except Leader" },
            new CommandEntry { Key = Keys.F6, Description = "Unset Priority Target" },
            new CommandEntry { Key = Keys.F7, Description = "Unset Forced Galaxy on Selected Bot" },
            new CommandEntry { Key = Keys.F8, Description = "Role-based Formation" },
            new CommandEntry { Key = Keys.F9, Description = "F9 Command (stub)" },
            new CommandEntry { Key = Keys.F10, Description = "Stop Ships in Leader's Galaxy" },
            new CommandEntry { Key = Keys.F11, Description = "Move to Leader's Galaxy" },
            new CommandEntry { Key = Keys.F12, Description = "Set Leader" }
        };

        // --- Existing commands (F1, F2, etc.) ---

        private static void CommandAPToLeader()
        {
            var leader = AI_Assist.GetLeaderBot();
            if (leader == null)
            {
                Program.LogSpecial("F1: Leader not found");
                return;
            }
            lock (Program.bots)
            {
                foreach (var bot in Program.bots)
                {                   
                    if (bot == leader || bot.IsDead) continue;
                    if (bot.currentLocation != leader.currentLocation) continue;
                    if (bot.ai is AI_Assist)
                    {
                        bot.Autopilot(leader.playerEntity.position);
                    }
                }
            }
            Program.LogSpecial("F1: Autopilot to leader executed.");
        }

        private static void CommandAPToLeaderTarget()
        {
            var leader = AI_Assist.GetLeaderBot();
            lock (Program.bots)
            {
                if (leader == null)
                {
                    Program.LogSpecial("F2: Leader not found");
                    return;
                }
                var leadersTarget = leader.entityList.GetEntityByID(leader.GetSelectedTargetID());
                if (leadersTarget == null)
                {
                    Program.LogSpecial("F2: Leader's target not found");
                    return;
                }
                foreach (var bot in Program.bots)
                {                       
                    if (bot == leader || bot.IsDead) continue;
                    if (bot.currentLocation != leader.currentLocation) continue;
                    if (bot.ai is AI_Assist)
                    {
                        bot.Autopilot(leadersTarget.position);
                        return;
                    }
                }
            }
            Program.LogSpecial("F2: Autopilot to leader's target executed.");
        }

        private static void CommandSetPriorityTarget()
        {
            var leader = AI_Assist.GetLeaderBot();
            if (leader == null)
            {
                Program.LogSpecial("F3: Leader not found");
                return;
            }
            var targetId = leader.GetSelectedTargetID();
            if (targetId == 0)
            {
                Program.LogSpecial("F3: Leader's target not found");
                return;
            }
            lock (Program.bots)
            {
                foreach (var bot in Program.bots)
                {
                    if (!(bot.ai is AI_Assist assistAI)) continue;
                    assistAI.priorityTargetId = targetId;
                }
            }
            Program.LogSpecial("F3: Priority target set to " + targetId);
        }

        private static async Task TrySpeedUpUntilMaxOrDestination(BotInstance bot, Vector2 targetPos)
        {
            // Continue calling TryUseSpeedUp until the bot is within 50 units of target or its speed reaches 2x max.
            while (bot.IsAutopilotOn() && (bot.playerEntity.Distance(targetPos) > 50 &&
                   bot.playerEntity.speed < bot.playerEntity.speedMax * 2))
            {
                bot.TryUseSpeedUp(targetPos);
                await Task.Delay(100);
            }

            //bot.Log("Speed-up sequence complete for this bot.");
        }

        private static async void CommandAPToLeaderTargetSpeedUp()
        {
            var leader = AI_Assist.GetLeaderBot();
            if (leader == null)
            {
                Program.LogSpecial("F4: Leader not found");
                return;
            }

            var leadersTarget = leader.entityList.GetEntityByID(leader.GetSelectedTargetID());
            if (leadersTarget == null)
            {
                Program.LogSpecial("F4: Leader's target not found");
                return;
            }

            lock (Program.bots)
            {
                foreach (var bot in Program.bots)
                {
                    if (bot == leader || bot.IsDead) continue;
                    if (bot.currentLocation != leader.currentLocation) continue;
                    if (bot.ai is AI_Assist)
                    {
                        // Record the initial distance to target.
                        float initialDistance = bot.playerEntity.Distance(leadersTarget.position);
                        // Command the bot to move toward the leader's target.
                        bot.Autopilot(leadersTarget.position);
                        // Start the asynchronous speed-up loop.
                        _ = TrySpeedUpUntilMaxOrDestination(bot, leadersTarget.position);
                        // Start a check to see if the bot is actually moving.
                        _ = CheckBotMovement(bot, leadersTarget.position, initialDistance);
                    }
                }
            }

            
            lock (Program.bots)
            {
                foreach (var bot in Program.bots)
                {
                    if (bot == leader || bot.IsDead) continue;
                    if (bot.currentLocation != leader.currentLocation) continue;
                    if (bot.ai is AI_Assist)
                    {
                        if (!bot.IsAutopilotOn())
                        {
                            //bot.Log("Autopilot is off; reissuing command and tasks.");
                            float initialDistance = bot.playerEntity.Distance(leadersTarget.position);
                            bot.Autopilot(leadersTarget.position);
                            _ = TrySpeedUpUntilMaxOrDestination(bot, leadersTarget.position);
                            _ = CheckBotMovement(bot, leadersTarget.position, initialDistance);
                        }
                    }
                }
            }

            Program.LogSpecial("F4: Autopilot with speed-up initiated.");
        }

        private static async Task CheckBotMovement(BotInstance bot, Vector2 targetPos, float initialDistance)
        {
            // Wait a short period to allow movement to begin.
            await Task.Delay(200);
            float newDistance = bot.playerEntity.Distance(targetPos);
            // If the new distance is not less than the initial distance, reissue the autopilot command.
            if (newDistance >= initialDistance)
            {
                bot.Log("Bot " + bot.playerEntity.name + " is not moving toward the target; reissuing autopilot.");
                bot.Autopilot(targetPos);
            }
        }

        private static void CommandWarpAllExceptLeader()
        {
            var leaderBot = AI_Assist.GetLeaderBot();
            lock (Program.bots)
            {
                foreach (var bot in Program.bots)
                {
                    if (bot == leaderBot || bot.IsDead) continue;
                    bot.SendKey((char)Keys.F);
                }
            }
            Program.LogSpecial("F5: Warp command executed for all bots except leader.");
        }

        private static void CommandUnsetPriorityTarget()
        {
            lock (Program.bots)
            {
                foreach (var bot in Program.bots)
                {
                    if (!(bot.ai is AI_Assist assistAI)) continue;
                    assistAI.priorityTargetId = 0;
                }
            }
            Program.LogSpecial("F6: Priority target unset.");
        }

        private static void CommandUnsetForcedGalaxy()
        {
            var selectedBot = Program.GetForegroundWindowBot();
            if (selectedBot == null)
                return;
            selectedBot.forceMoveToGalaxy = "";
            Program.LogSpecial("F7: Forced galaxy unset on selected bot.");
        }

        // F8: Role-based formation command.
        private static void CommandRoleBasedFormation()
        {
            var leader = AI_Assist.GetLeaderBot();
            if (leader == null)
            {
                Program.LogSpecial("F8: Leader not found");
                return;
            }
            if (leader.IsDead)
            {
                Program.LogSpecial("F8: Leader is dead; formation aborted");
                return;
            }

            // Use the leader's current position.
            Vector2 leaderPos = leader.playerEntity.position;
            float leaderRotation = (float)leader.playerEntity.rotation; // in radians

            // Group bots by role (only those with AI_Assist, same location, and alive).
            List<BotInstance> gunnerBots = new List<BotInstance>();
            List<BotInstance> fcBots = new List<BotInstance>();
            List<BotInstance> healerBots = new List<BotInstance>();
            List<BotInstance> dpsBots = new List<BotInstance>();  // DPS as snipers.
            List<BotInstance> engineerBots = new List<BotInstance>();
            List<BotInstance> others = new List<BotInstance>();

            lock (Program.bots)
            {
                foreach (var bot in Program.bots)
                {
                    if (bot == leader || bot.IsDead || bot.currentLocation != leader.currentLocation || !(bot.ai is AI_Assist))
                        continue;
                    switch (bot.botSettings.squadRole)
                    {
                        case Role.Gunner:
                            gunnerBots.Add(bot);
                            break;
                        case Role.FC:
                            fcBots.Add(bot);
                            break;
                        case Role.Healer:
                            healerBots.Add(bot);
                            break;
                        case Role.DPS:
                            dpsBots.Add(bot);
                            break;
                        case Role.Engi:
                            engineerBots.Add(bot);
                            break;
                        default:
                            others.Add(bot);
                            break;
                    }
                }
            }

            // Define desired row distances.
            float rowGunner = 200f;
            float rowFC = 400f;
            float rowDPS = 400f;
            float rowEngineer = 750f;
            float rowOthers = 400f;

            // Compute formation base positions.
            Vector2 baseGunner = GetFormationBase(leaderPos, rowGunner, leaderRotation);
            Vector2 baseFC = GetFormationBase(leaderPos, rowFC, leaderRotation);
            Vector2 baseDPS = GetFormationBase(leaderPos, rowDPS, leaderRotation);
            Vector2 baseEngineer = GetFormationBase(leaderPos, rowEngineer, leaderRotation);
            Vector2 baseOthers = GetFormationBase(leaderPos, rowOthers, leaderRotation);

            // Determine lateral direction.
            Vector2 lateral = GetLateralDirection(leaderRotation);

            // Arrange groups.
            ArrangeBotsHorizontallyDirection(gunnerBots, baseGunner, lateral, 600f);
            ArrangeBotsHorizontallyDirection(fcBots, baseFC, lateral, 300f);
            // Now arrange healers the same as FC.
            ArrangeBotsHorizontallyDirection(healerBots, baseFC, lateral, 300f);
            ArrangeBotsHorizontallyDirection(dpsBots, baseDPS, lateral, 200f);
            ArrangeBotsHorizontallyDirection(others, baseOthers, lateral, 100f);
            ArrangeBotsHorizontallyDirection(engineerBots, baseEngineer, lateral, 200f);

            Program.LogSpecial("F8: Role-based formation executed");
        }

        /// <summary>
        /// Returns the formation base position given leaderPos, desired row distance, and leaderRotation (in radians).
        /// Mapping:
        /// - If leaderRotation (degrees) is between 315° and 45°: base = leaderPos + (-rowDistance, 0) [to left]
        /// - If between 45° and 135°: base = leaderPos + (0, rowDistance) [below]
        /// - If between 135° and 225°: base = leaderPos + (rowDistance, 0) [to right]
        /// - If between 225° and 315°: base = leaderPos + (0, -rowDistance) [above]
        /// </summary>
        private static Vector2 GetFormationBase(Vector2 leaderPos, float rowDistance, float leaderRotation)
        {
            float rDeg = leaderRotation * 180f / (float)Math.PI;
            rDeg %= 360f;
            if (rDeg < 0)
                rDeg += 360f;
            if (rDeg < 45f || rDeg >= 315f)
                return leaderPos + new Vector2(-rowDistance, 0); // Formation to left.
            else if (rDeg >= 45f && rDeg < 135f)
                return leaderPos + new Vector2(0, rowDistance);    // Formation below.
            else if (rDeg >= 135f && rDeg < 225f)
                return leaderPos + new Vector2(rowDistance, 0);      // Formation to right.
            else // 225° to 315°
                return leaderPos + new Vector2(0, -rowDistance);     // Formation above.
        }

        /// <summary>
        /// Returns the lateral direction vector for spacing bots based on leaderRotation.
        /// If formation base is computed with a horizontal offset (i.e. left/right), lateral is vertical (0,1).
        /// If computed with a vertical offset (above/below), lateral is horizontal (1,0).
        /// </summary>
        private static Vector2 GetLateralDirection(float leaderRotation)
        {
            float rDeg = leaderRotation * 180f / (float)Math.PI;
            rDeg %= 360f;
            if (rDeg < 0)
                rDeg += 360f;
            // For our mapping:
            // If formation base is computed with a horizontal offset (when rDeg is <45 or >=315, or between 135 and 225),
            // use vertical lateral spacing.
            if ((rDeg < 45f || rDeg >= 315f) || (rDeg >= 135f && rDeg < 225f))
                return new Vector2(0, 1);
            else // Otherwise (formation base computed with a vertical offset), use horizontal spacing.
                return new Vector2(1, 0);
        }

        /// <summary>
        /// Arranges a list of bots horizontally in a row along the given lateral direction.
        /// </summary>
        /// <param name="bots">List of bots to arrange.</param>
        /// <param name="basePos">Formation base position in world coordinates.</param>
        /// <param name="lateral">Lateral direction vector for spacing.</param>
        /// <param name="spacing">Spacing between bots along the lateral direction.</param>
        private static void ArrangeBotsHorizontallyDirection(List<BotInstance> bots, Vector2 basePos, Vector2 lateral, float spacing)
        {
            int count = bots.Count;
            if (count == 0) return;
            for (int i = 0; i < count; i++)
            {
                float offset = (i - (count - 1) / 2.0f) * spacing;
                Vector2 targetPos = basePos + lateral * offset;
                bots[i].Autopilot(targetPos);
            }
        }

        /// <summary>
        /// Rotates a local formation offset vector by the formation angle.
        /// </summary>
        private static Vector2 RotateFormationOffset(Vector2 localOffset, float formationAngle)
        {
            float cos = (float)Math.Cos(formationAngle);
            float sin = (float)Math.Sin(formationAngle);
            return new Vector2(localOffset.x * cos - localOffset.y * sin, localOffset.x * sin + localOffset.y * cos);
        }

        /// <summary>
        /// Arranges a list of bots horizontally in a row at the specified Y coordinate, centered on the given X value.
        /// </summary>
        private static void ArrangeBotsHorizontally(List<BotInstance> bots, float centerX, float targetY, float spacing)
        {
            int count = bots.Count;
            if (count == 0) return;
            for (int i = 0; i < count; i++)
            {
                // Compute offset so that the row is centered on centerX.
                float offsetX = (i - (count - 1) / 2.0f) * spacing;
                Vector2 targetPos = new Vector2(centerX + offsetX, targetY);
                bots[i].Autopilot(targetPos);
            }
        }

        /// <summary>
        /// Arranges a list of bots vertically in a column with a fixed horizontal offset relative to the leader's position.
        /// </summary>
        private static void ArrangeBotsVertically(List<BotInstance> bots, Vector2 leaderPos, float horizontalOffset, float verticalSpacing)
        {
            int count = bots.Count;
            if (count == 0) return;
            for (int i = 0; i < count; i++)
            {
                float offsetY = (i - (count - 1) / 2.0f) * verticalSpacing;
                Vector2 targetPos = new Vector2(leaderPos.x + horizontalOffset, leaderPos.y + offsetY);
                bots[i].Autopilot(targetPos);
            }
        }

        /// <summary>
        /// Arranges healer bots in two groups (left and right) at the specified Y coordinate.
        /// </summary>
        private static void ArrangeHealerBots(List<BotInstance> bots, float centerX, float targetY, float horizontalOffset)
        {
            int count = bots.Count;
            if (count == 0) return;
            int half = count / 2;
            // Left group: position them to the left.
            for (int i = 0; i < half; i++)
            {
                float offsetY = (i - (half - 1) / 2.0f) * 50; // Adjust vertical spacing as needed.
                Vector2 targetPos = new Vector2(centerX - horizontalOffset, targetY + offsetY);
                bots[i].Autopilot(targetPos);
            }
            // Right group: position the remaining healers to the right.
            for (int i = half; i < count; i++)
            {
                float offsetY = ((i - half) - ((count - half) - 1) / 2.0f) * 50;
                Vector2 targetPos = new Vector2(centerX + horizontalOffset, targetY + offsetY);
                bots[i].Autopilot(targetPos);
            }
        }

        // F9: Stub.
        private static void CommandF9()
        {
            Program.LogSpecial("F9: Command executed (stub).");
        }

        private static void CommandStopShipsInSameGalAsLeader()
        {
            var leader = AI_Assist.GetLeaderBot();
            if (leader == null)
            {
                Program.LogSpecial("F10: Leader not found");
                return;
            }
            lock (Program.bots)
            {
                foreach (var bot in Program.bots)
                {
                    if (bot == leader) continue;
                    if (bot.currentLocation != leader.currentLocation) continue;
                    bot.StopShip();
                    bot.forceMoveToGalaxy = "";
                }
            }
            Program.LogSpecial("F10: Stop ships command executed.");
        }

        private static void CommandGetToLeadersGal()
        {
            var leader = AI_Assist.GetLeaderBot();
            if (leader == null)
            {
                Program.LogSpecial("F11: Leader not found");
                return;
            }
            var leaderGalaxy = leader.currentLocation;
            if (leaderGalaxy == null)
            {
                Program.LogSpecial("F11: Leader's galaxy not found");
                return;
            }
            lock (Program.bots)
            {
                foreach (var bot in Program.bots)
                {
                    if (bot == leader) continue;
                    bot.forceMoveToGalaxy = leaderGalaxy;
                }
            }
            Program.LogSpecial("F11: Command to move to leader's galaxy executed.");
        }

        private static void CommandSetLeader()
        {
            BotInstance tormentBot = null;
            lock (Program.bots)
            {
                tormentBot = Program.bots.FirstOrDefault(b =>
                    !b.IsDead &&
                    b.playerEntity != null &&
                    string.Equals(b.playerEntity.name, "Torment", StringComparison.OrdinalIgnoreCase));
            }
            if (tormentBot == null)
            {
                Program.LogSpecial("F12: No bot with name 'Torment' found.");
                return;
            }
            AI_Assist.leaderName = tormentBot.playerEntity.name;
            Program.LogSpecial($"F12: Leader set to {tormentBot.playerEntity.name}");
        }

        // UI helper: Execute a command by key.
        public static void ExecuteCommand(Keys key)
        {
            if (HotkeyCommands.ContainsKey(key))
            {
                HotkeyCommands[key].Invoke();
            }
        }
        public static async void CommandLayHealerDrones()
        {
            // Get the list of engineer bots (bots with Role.Engi).
            List<BotInstance> engineerBots = new List<BotInstance>();
            lock (Program.bots)
            {
                foreach (var bot in Program.bots)
                {
                    if (bot.botSettings.squadRole == Role.Engi && !bot.IsDead)
                    {
                        engineerBots.Add(bot);
                    }
                }
            }
            if (engineerBots.Count == 0)
            {
                Program.LogSpecial("No engineer bots available for drone deployment.");
                return;
            }

            // For each engineer, perform the drone check and deployment.
            foreach (var bot in engineerBots)
            {
                // Check inventory for healer drones.
                // Program.HPSDrones is an ordered list from best to worst.
                int totalCount = 0;
                // Use a dictionary to hold available counts for each drone type.
                Dictionary<string, int> available = new Dictionary<string, int>();
                foreach (var droneName in Program.HPSDrones)
                {
                    // Count items whose name matches droneName exactly (case-insensitive).
                    int count = bot.inventory.items
                        .Where(i => string.Equals(i.name, droneName, StringComparison.OrdinalIgnoreCase))
                        .Sum(i => i.quantity);
                    available[droneName] = count;
                    totalCount += count;
                }

                if (totalCount < 7)
                {
                    bot.Log("Not enough healer drones available. Required: 7, Available: " + totalCount);
                    continue;
                }

                // Select 7 drones using the ordered list.
                List<string> chosenDrones = new List<string>();
                foreach (var droneName in Program.HPSDrones)
                {
                    while (available[droneName] > 0 && chosenDrones.Count < 7)
                    {
                        chosenDrones.Add(droneName);
                        available[droneName]--;
                    }
                    if (chosenDrones.Count >= 7)
                        break;
                }
                // Save the engineer's current position.
                Vector2 basePos = bot.playerEntity.position;

                // Deploy the first drone at basePos.
                await DeployDroneForBot(bot, chosenDrones[0], basePos);

                // Now deploy the remaining 6 drones in a circle around basePos.
                int dronesToDeploy = 6;
                // Updated radius from 100f to 200f.
                float radius = 200f;
                for (int i = 0; i < dronesToDeploy; i++)
                {
                    float angle = (float)(2 * Math.PI * i / dronesToDeploy);
                    Vector2 dropPos = basePos + new Vector2((float)Math.Cos(angle), (float)Math.Sin(angle)) * radius;
                    await DeployDroneForBot(bot, chosenDrones[i + 1], dropPos);
                }

                // After laying drones, return the engineer to basePos.
                bot.Autopilot(basePos);
                bot.Log("Drone deployment complete; returning to base position.");
            }
            Program.LogSpecial("CommandLayHealerDrones executed.");
        }

        /// <summary>
        /// Deploys a drone for the specified bot at the target position.
        /// Assumes that moving to the target and using the item will deploy the drone.
        /// </summary>
        /// <param name="bot">The engineer bot.</param>
        /// <param name="droneName">The name of the drone item to deploy.</param>
        /// <param name="targetPos">The target world coordinates where to deploy the drone.</param>
        /// <returns></returns>
        private static async Task DeployDroneForBot(BotInstance bot, string droneName, Vector2 targetPos)
        {
            // Command the bot to move to the target position.
            bot.Autopilot(targetPos);
            // Wait until the bot is near the target position.
            while (bot.playerEntity.Distance(targetPos) > 50)
            {
                await Task.Delay(100);
            }
            // Once in position, deploy the drone.
            var droneItem = bot.inventory.GetItem(droneName);
            if (droneItem != null && droneItem.charge > 0)
            {
                bot.inventory.UseItem(droneItem);
                //bot.Log("Deployed drone: " + droneName);
            }
            else
            {
                bot.Log("Failed to deploy drone: " + droneName);
            }
            // Wait briefly for deployment.
            await Task.Delay(500);
        }

        public static async void CommandScoopOwnedDrones()
        {
            // Get all engineer bots.
            List<BotInstance> engineerBots = new List<BotInstance>();
            lock (Program.bots)
            {
                foreach (var bot in Program.bots)
                {
                    if (bot.botSettings.squadRole == Role.Engi && !bot.IsDead)
                        engineerBots.Add(bot);
                }
            }
            if (engineerBots.Count == 0)
            {
                Program.LogSpecial("No engineer bots available for scooping owned drones.");
                return;
            }

            foreach (var bot in engineerBots)
            {
                // Get the engineer's name.
                string engineerName = bot.playerEntity.name;
                // Look in the bot's entity list for drones whose name starts with "TD" and contains "(" + engineerName + ")"
                var ownedDrones = bot.entityList.allEntities
                    .Where(e => !string.IsNullOrEmpty(e.name) &&
                                e.name.StartsWith("TD") &&
                                e.name.IndexOf("(" + engineerName + ")", StringComparison.OrdinalIgnoreCase) >= 0)
                    .ToList();

                if (ownedDrones.Count == 0)
                {
                    bot.Log("No owned drones found to scoop.");
                    continue;
                }

                bot.Log("Found " + ownedDrones.Count + " owned drones. Initiating scoop sequence.");

                foreach (var drone in ownedDrones)
                {
                    // Move to the drone's position.
                    bot.Autopilot(drone.position);
                    // Wait until the bot is within a threshold distance from the drone.
                    while (bot.playerEntity.Distance(drone.position) > 50)
                    {
                        await Task.Delay(100);
                    }
                    // Copy the drone to a local variable so we can pass it by ref.
                    var targetDrone = drone;
                    // Ensure the drone is targeted.
                    bot.SelectTarget(ref targetDrone);
                    // Send key "C" to scoop the drone.
                    bot.SendKey((char)Keys.C);
                    //bot.Log("Scoop command sent for drone: " + drone.name);
                    await Task.Delay(500); // Give time for the scoop to complete.
                }
            }
            Program.LogSpecial("CommandScoopOwnedDrones executed.");
        }

        public static void CommandEnableTravelAuraForGunnersAndFCs()
        {
            lock (Program.bots)
            {
                foreach (var bot in Program.bots)
                {
                    if (bot.IsDead) continue;
                    // Only consider bots running AI_Assist.
                    if (!(bot.ai is AI_Assist)) continue;
                    // Only for roles Gunner or FC.
                    if (bot.botSettings.squadRole != Role.Gunner && bot.botSettings.squadRole != Role.FC)
                        continue;

                    // Get the travel aura item from inventory.
                    var auraItem = bot.inventory.GetItem(Program.TravelAuraNames);
                    if (auraItem != null)
                    {
                        // Only use it if it's not already active/equipped.
                        if (!auraItem.isEquipped)
                        {
                            bot.inventory.UseItem(auraItem);
                            //bot.Log("Travel aura enabled.");
                        }
                        else
                        {
                            //bot.Log("Travel aura already active.");
                        }
                    }
                    else
                    {
                        //bot.Log("No travel aura item found.");
                    }
                }
            }
            Program.LogSpecial("Travel aura command executed for all Gunners and FCs.");
        }
        public static void CommandCombatAuras()
        {
            lock (Program.bots)
            {
                foreach (var bot in Program.bots)
                {
                    if (bot.IsDead) continue;
                    // Only consider bots using AI_Assist.
                    if (!(bot.ai is AI_Assist)) continue;

                    // For Gunner bots: disable travel aura.
                    if (bot.botSettings.squadRole == Role.Gunner)
                    {
                        var travelAura = bot.inventory.GetItem(Program.TravelAuraNames);
                        if (travelAura != null && travelAura.isEquipped)
                        {
                            // Call UseItem to toggle it off.
                            bot.inventory.UseItem(travelAura);
                            //bot.Log("Travel aura disabled (unequipped) for Gunner.");
                        }
                    }
                    // For FC bots: enable a DPE aura.
                    else if (bot.botSettings.squadRole == Role.FC)
                    {
                        var dpeAura = bot.inventory.GetItem(Program.DPEAuraNames);
                        if (dpeAura != null)
                        {
                            if (!dpeAura.isEquipped)
                            {
                                bot.inventory.UseItem(dpeAura);
                                //bot.Log("DPE aura enabled for FC.");
                            }
                            else
                            {
                                //bot.Log("DPE aura already active for FC.");
                            }
                        }
                        else
                        {
                            //bot.Log("No DPE aura found in inventory for FC.");
                        }
                    }
                }
            }
            Program.LogSpecial("Combat Auras command executed: Gunner travel auras disabled; FC DPE auras enabled.");
        }

        public static bool FCAmplifierLoopEnabled = false;
        private static CancellationTokenSource? fcAmplifierCTS = null;

        public static async Task RunFCAmplifierLoop(CancellationToken ct)
        {
            while (!ct.IsCancellationRequested)
            {
                lock (Program.bots)
                {
                    foreach (var bot in Program.bots)
                    {
                        if (bot.IsDead) continue;
                        if (!(bot.ai is AI_Assist)) continue;
                        if (bot.botSettings.squadRole != Role.FC) continue;
                        if (bot.IsDocked()) continue;

                        var amplifier = bot.inventory.GetItem(Program.FieldAmplifierNames);
                        if (amplifier != null)
                        {
                            amplifier.Read(amplifier.address, bot);
                            if (amplifier.charge >= 1)
                            {
                                // Use the item (which sends it to hotkey 0 and presses 0).
                                bot.inventory.UseItem(amplifier);
                                //bot.Log("Field amplifier used.");
                            }
                        }
                    }
                }
                await Task.Delay(1000, ct);
            }
        }

        public static void ToggleFCFieldAmplifierLoop()
        {
            if (!FCAmplifierLoopEnabled)
            {
                FCAmplifierLoopEnabled = true;
                fcAmplifierCTS = new CancellationTokenSource();
                _ = RunFCAmplifierLoop(fcAmplifierCTS.Token);
                Program.LogSpecial("FC Field Amplifier loop ENABLED.");
            }
            else
            {
                FCAmplifierLoopEnabled = false;
                fcAmplifierCTS?.Cancel();
                Program.LogSpecial("FC Field Amplifier loop DISABLED.");
            }
        }


    }
}
