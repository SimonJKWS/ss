using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static ssbot_6_cs.AI_Assist;
using static ssbot_6_cs.BotInstance;

namespace ssbot_6_cs
{
    // Helper class for UI display.
    public class CommandEntry
    {
        public Keys Key { get; set; }
        public string Description { get; set; }
        public override string ToString() => $"{Key} - {Description}";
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
            //{ Keys.F7, CommandUnsetForcedGalaxy },
            { Keys.F8, CommandRoleBasedFormation },
            { Keys.F13, CommandF9 },
            { Keys.F10, CommandStopShipsInSameGalAsLeader },
            { Keys.F11, CommandGetToLeadersGal },
            { Keys.F12, CommandSetLeader },
            // Toggle Fire‐At‐Will on 'B'
            { Keys.CapsLock, () => {
                // 1) flip the flag…
                AI_Assist.fireAtWill = !AI_Assist.fireAtWill;
                // 2) update the button color on your BotWindow form:
                BotWindow.instance?.Invoke(new Action(() =>
                BotWindow.instance.FireAtWillButton.BackColor
                  = AI_Assist.fireAtWill
                    ? Color.DarkGreen
                    : Color.FromArgb(80,80,80)
                ));
            } },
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
            new CommandEntry { Key = Keys.Z, Description = "TP" },
            new CommandEntry { Key = Keys.F10, Description = "Stop Ships in Leader's Galaxy" },
            new CommandEntry { Key = Keys.F11, Description = "Move to Leader's Galaxy" },
            new CommandEntry { Key = Keys.F12, Description = "Set Leader" }

        };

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
                    if (!(bot.ai is AI_Assist assistAI)) continue;
                    if (bot == leader || bot.IsDead) continue;
                    if (bot.currentLocation != leader.currentLocation) continue;
                    if (bot.paused) continue;
                    if (bot.ai is AI_Assist)
                    {
                        
                        bot.Unstop();
                        bot.Autopilot(leader.playerEntity.position);
                        if (bot.playerEntity.speed == 0) bot.Autopilot(leader.playerEntity.position);
                    }
                    
                }

            }
            //Program.LogSpecial("F1: Autopilot to leader executed.");
        }

        private static void CommandAPToLeaderTarget()
        {
            var leader = AI_Assist.GetLeaderBot();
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
            lock (Program.bots)
            {
                foreach (var bot in Program.bots)
                {
                    if (!(bot.ai is AI_Assist assistAI)) continue;
                    if (bot == leader || bot.IsDead) continue;
                    if (bot.currentLocation != leader.currentLocation) continue;
                    if (bot.paused) continue;
                    if (bot.ai is AI_Assist)
                    {

                        bot.Unstop();
                        bot.Autopilot(leadersTarget.position);
                        if (bot.playerEntity.speed < 1) { 
                            bot.Unstop();
                            bot.Autopilot(leadersTarget.position);
                        }



                    }

                }
            }
            //Program.LogSpecial("F2: Autopilot to leader's target executed.");
        }

        /*
         if (bot.playerEntity.name == "Curse")
                        {
                            var SpeedBoost = bot.inventory.GetItem(Program.ShellSpeedBoost);
                            if (SpeedBoost != null && SpeedBoost.isEquipped)
                                bot.inventory.UseItem(SpeedBoost);
                        }
        */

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

            // Get the selected entity and validate
            var targetEntity = leader.entityList.GetEntityByID(targetId);
            if (targetEntity == null
                || targetEntity.type != Entity.EntityTypes.ship
                || Program.DoNotAttackPlayerTeams.Contains(targetEntity.teamname))
            {
                Program.LogSpecial(
                    $"F3: Cannot priority-target “{targetEntity?.name ?? "Unknown"}” " +
                    $"(ID {targetId})—not a ship or on your blacklist."
                );
                return;
            }

            lock (Program.bots)
            {
                foreach (var bot in Program.bots)
                {
                    if (bot.ai is AI_Assist assistAI)
                        assistAI.priorityTargetId = targetId;
                }
            }

            // Get the entity's name

            string targetName = targetEntity != null ? targetEntity.name : "Unknown";
            // Update the UI
            BotWindow.instance?.UpdatePriorityTarget(targetName);

            Program.LogSpecial($"F3: Priority target set to {targetName} ({targetId})");
        }

        private static async Task TrySpeedUpUntilMaxOrDestination(BotInstance bot, Vector2 targetPos)
        {
            while (bot.IsAutopilotOn() && (bot.playerEntity.Distance(targetPos) > 50 &&
                   bot.playerEntity.speed < bot.playerEntity.speedMax))
            {
                bot.TryUseSpeedUp(targetPos);
                await Task.Delay(100);
            }
        }

        private static async Task CheckBotMovement(BotInstance bot, Vector2 targetPos, float initialDistance)
        {
            await Task.Delay(400);
            float newDistance = bot.playerEntity.Distance(targetPos);
            if (newDistance >= initialDistance)
            {
                bot.Log("Bot " + bot.playerEntity.name + " is not moving toward the target; reissuing autopilot.");
                bot.Autopilot(targetPos);
            }
            if (!bot.IsAutopilotOn()) bot.Autopilot(targetPos);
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
                    if (!(bot.ai is AI_Assist assistAI)) continue;
                    if (bot == leader || bot.IsDead) continue;
                    if (bot.currentLocation != leader.currentLocation) continue;
                    if (bot.ai is AI_Assist)
                    {
                        float initialDistance = bot.playerEntity.Distance(leadersTarget.position);
                        bot.Autopilot(leadersTarget.position);
                        _ = TrySpeedUpUntilMaxOrDestination(bot, leadersTarget.position);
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

        private static void CommandWarpAllExceptLeader()
        {
            var leaderBot = AI_Assist.GetLeaderBot();
            lock (Program.bots)
            {
                foreach (var bot in Program.bots)
                {
                    if (!(bot.ai is AI_Assist assistAI)) continue;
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
                    bot.Shoot(false);
                }
            }

            // Ensure UI reflects the unset target
            BotWindow.instance?.UpdatePriorityTarget("None");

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
            Vector2 leaderPos = leader.playerEntity.position;
            float leaderRotation = (float)leader.playerEntity.rotation;
            List<BotInstance> gunnerBots = new List<BotInstance>();
            List<BotInstance> fcBots = new List<BotInstance>();
            List<BotInstance> healerBots = new List<BotInstance>();
            List<BotInstance> dpsBots = new List<BotInstance>();
            List<BotInstance> engineerBots = new List<BotInstance>();
            List<BotInstance> others = new List<BotInstance>();
            lock (Program.bots)
            {
                foreach (var bot in Program.bots)
                {
                    if (bot == leader || bot.IsDead || bot.currentLocation != leader.currentLocation || !(bot.ai is AI_Assist))
                        continue;
                    bot.Unstop();
                    switch (bot.botSettings.squadRole)
                    {
                        case Role.Gunner: gunnerBots.Add(bot); break;
                        case Role.FC: fcBots.Add(bot); break;
                        case Role.Healer: healerBots.Add(bot); break;
                        case Role.DPS: dpsBots.Add(bot); break;
                        case Role.Engi: engineerBots.Add(bot); break;
                        default: others.Add(bot); break;
                    }
                }
            }
            float rowGunner = 350f, rowFC = 900f, rowDPS = 1000f, rowEngineer = 1800f, rowOthers = 2000f, rowHealer = 1300f;
            Vector2 baseGunner = GetFormationBase(leaderPos, rowGunner, leaderRotation);
            Vector2 baseFC = GetFormationBase(leaderPos, rowFC, leaderRotation);
            Vector2 baseDPS = GetFormationBase(leaderPos, rowDPS, leaderRotation);
            Vector2 baseEngineer = GetFormationBase(leaderPos, rowEngineer, leaderRotation);
            Vector2 baseHealer = GetFormationBase(leaderPos, rowHealer, leaderRotation);
            Vector2 baseOthers = GetFormationBase(leaderPos, rowOthers, leaderRotation);
            Vector2 lateral = GetLateralDirection(leaderRotation);
            ArrangeBotsHorizontallyDirection(gunnerBots, baseGunner, lateral, 800f);
            ArrangeBotsHorizontallyDirection(fcBots, baseFC, lateral, 850f);
            ArrangeBotsHorizontallyDirection(healerBots, baseHealer, lateral, 800f);
            ArrangeBotsHorizontallyDirection(dpsBots, baseDPS, lateral, 700f);
            ArrangeBotsHorizontallyDirection(others, baseOthers, lateral, 800f);
            ArrangeBotsHorizontallyDirection(engineerBots, baseEngineer, lateral, 400f);
            //Program.LogSpecial("F8: Role-based formation executed");
        }

        private static Vector2 GetFormationBase(Vector2 leaderPos, float rowDistance, float leaderRotation)
        {
            float rDeg = leaderRotation * 180f / (float)Math.PI;
            rDeg %= 360f;
            if (rDeg < 0)
                rDeg += 360f;
            if (rDeg < 45f || rDeg >= 315f)
                return leaderPos + new Vector2(-rowDistance, 0);
            else if (rDeg >= 45f && rDeg < 135f)
                return leaderPos + new Vector2(0, rowDistance);
            else if (rDeg >= 135f && rDeg < 225f)
                return leaderPos + new Vector2(rowDistance, 0);
            else
                return leaderPos + new Vector2(0, -rowDistance);
        }

        private static Vector2 GetLateralDirection(float leaderRotation)
        {
            float rDeg = leaderRotation * 180f / (float)Math.PI;
            rDeg %= 360f;
            if (rDeg < 0)
                rDeg += 360f;
            if ((rDeg < 45f || rDeg >= 315f) || (rDeg >= 135f && rDeg < 225f))
                return new Vector2(0, 1);
            else
                return new Vector2(1, 0);
        }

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
        public static async void CommandF9(){
            var bot = Program.GetForegroundWindowBot();
            if (bot == null) return;

            var Target = bot.entityList.GetEntityByID(bot.GetSelectedTargetID());
            if (Target == null)
            {
                Program.LogSpecial("No Target");
                return;
            }
            var dest = Target.position;

            var add1 = bot.playerEntity.baseAddress;

            var MaxSpeed = bot.playerEntity.speedMax;

            bot.memory.Write<double>(1000, add1 + Memory.Offsets.entity_speedMax);
            bot.memory.Write<double>(dest.x, add1 + Memory.Offsets.entity_posx);
            bot.memory.Write<double>(dest.y, add1 + Memory.Offsets.entity_posy);

            Task.Delay(200);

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
                    if (!(bot.ai is AI_Assist assistAI)) continue;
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
                    if (!(bot.ai is AI_Assist assistAI)) continue;
                    bot.forceMoveToGalaxy = leaderGalaxy;
                   
                }
            }
            //Program.LogSpecial("F11: Command to move to leader's galaxy executed.");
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

        public static void ExecuteCommand(Keys key)
        {
            if (HotkeyCommands.ContainsKey(key))
                HotkeyCommands[key].Invoke();
        }

        public static void CommandEnableTravelAuraForGunnersAndFCs()
        {
            lock (Program.bots)
            {
                foreach (var bot in Program.bots)
                {
                    if (bot.IsDead) continue;
                    if (!(bot.ai is AI_Assist)) continue;
                    if (bot.botSettings.squadRole != Role.Gunner && bot.botSettings.squadRole != Role.FC)
                        continue;
                    var auraItem = bot.inventory.GetItem(Program.TravelAuraNames);
                    if (auraItem != null)
                    {
                        if (!auraItem.isEquipped)
                            bot.inventory.UseItem(auraItem);
                    }
                }
            }
            //Program.LogSpecial("Travel aura command executed for all Gunners and FCs.");
        }

        public static void CommandCombatAuras()
        {
            lock (Program.bots)
            {
                foreach (var bot in Program.bots)
                {
                    if (bot.IsDead) continue;
                    if (!(bot.ai is AI_Assist)) continue;
                    if (bot.botSettings.squadRole == Role.Gunner)
                    {
                        var travelAura = bot.inventory.GetItem(Program.TravelAuraNames);
                        if (travelAura != null && travelAura.isEquipped)
                            bot.inventory.UseItem(travelAura);
                    }
                    else if (bot.botSettings.squadRole == Role.FC)
                    {
                        var dpeAura = bot.inventory.GetItem(Program.DPEAuraNames);
                        if (dpeAura != null && !dpeAura.isEquipped)
                            bot.inventory.UseItem(dpeAura);
                    }
                }
            }
            //Program.LogSpecial("Combat Auras command executed: Gunner travel auras disabled; FC DPE auras enabled.");
        }
    }
}
