using System;
using System.Collections.Generic;
using System.Linq;
using ssbot_6_cs;

internal class AI_FarmAnatolia : AI
{
    public override string? name => "Anatolia Farm";
    private readonly HashSet<uint> ignoredDebris = new();
    // thresholds
    private bool isShieldFlee = false;
    private const float ShieldFleeLow = 0.3f;   // retreat threshold (25%)
    private const float ShieldFleeHigh = 0.9f;  // resume threshold (65%)
    private const float EnergyFleeLow = 0.05f;
    private const float EnergyFleeHigh = 0.97f; // Set to 0.9f
    private const float HullFleeMargin = 1f;
    private const float CombatRange = 30_000f;

    private BotInstance BotInstance;
    private Task? crestTransferTask = null;

    private static readonly HashSet<uint> ClaimedDebris = new();

    private enum FleeReason { None, Shield, Energy }
    private FleeReason currentFlee = FleeReason.None;
    private Vector2? fleePoint = null;

    private readonly List<string> galaxies;
    private int currentIndex;
    private uint lastTargetId;


    // Add these fields to your AI class:
    private uint lastTriedDebrisId = 0;
    private long debrisAttemptStartTime = 0;


    // state
    private bool isMovingToStart = false;
    private bool isEnergyFlee = false;
    private string? targetNextGalaxy = null;
    private readonly HashSet<string> cleared = new();

    public AI_FarmAnatolia()
    {
        galaxies = Program.AnatolianGalaxies.ToList();
        currentIndex = 0;
    }

    public override void Start(BotInstance bot)
    {
        base.Start(bot);
        bot.inventory.Update();
        bot.gameChat.onNewChatMessage += OnNewChatMessage;

        // Determine traversal direction based on bot name
        if (bot.playerEntity?.name != "Ion Cannon")
        {
            galaxies.Reverse();
            LogAction("Bot is not Ion Cannon — reversing galaxy order.");
        }
        else
        {
            LogAction("Bot is Ion Cannon — proceeding in normal galaxy order.");
        }

        // sync starting index
        var idx = galaxies.IndexOf(bot.currentLocation?.name ?? "");
        if (idx >= 0) currentIndex = idx;
    }

    private void OnNewChatMessage(GameChat.ChatMessage msg)
    {
        if (msg.message.Contains("Not enough space"))
        {
            if (lastTriedDebrisId != 0)
            {
                ignoredDebris.Add(lastTriedDebrisId);
                LogAction($"Debris {lastTriedDebrisId} failed due to full cargo — added to ignore list");
                lastTriedDebrisId = 0;
            }
        }
    }


    private bool IsAtSafePoint()
    {
        var p = bot.playerEntity.position;
        return SafePoints.Any(safe =>
            Math.Abs(p.x - safe.x) <= 500f &&
            Math.Abs(p.y - safe.y) <= 500f);
    }
    private async Task CrestTransfer()
    {
        // 1. Ensure inventory is open
        if (!bot.memory.Read<bool>(bot.memory.inventoryToggle))
        {
            bot.memory.Write(true, bot.memory.inventoryToggle);
            await Task.Delay(500);
        }

        await Task.Delay(1000); // Allow GUI to fully populate

        // 2. Focus inventory list
        Vector2 listBase = bot.memory.ReadVector2Int(bot.memory.inventoryItemListPosition);
        Vector2 focusPos = (listBase + new Vector2(100, 110)) * Program.GetDPIScaling();
        bot.MouseMove(focusPos);
        await Task.Delay(200);
        bot.LeftClick(focusPos);
        await Task.Delay(500); // ⬅ Wait before keypress

        // 4. Right-click to bring up context menu
        bot.MouseMove(focusPos);
        await Task.Delay(200);
        bot.RightClick(focusPos);
        await Task.Delay(600);

        // 5. Wait for context menu to become available
        long waitUntil = Program.time + 2000;
        bool v = bot.memory.Read<bool>(bot.memory.itemOptionsToggle);
        while (!bot.memory.Read<bool>(bot.memory.itemOptionsToggle) && Program.time < waitUntil)
            await Task.Delay(500);

        if (!bot.memory.Read<bool>(bot.memory.itemOptionsToggle))
        {
            Program.Log("[CrestTransfer] Failed to open item context menu.");
            return;
        }

        // 6. Locate and click "Toss Overboard"
        var options = bot.memory.ReadWString(bot.memory.itemOptionsList).Split('|');
        int index = Array.FindIndex(options, opt => opt.Contains("Toss Overboard", StringComparison.OrdinalIgnoreCase));
        if (index == -1)
        {
            Program.Log("[CrestTransfer] 'Toss Overboard' option not found.");
            return;
        }

        int barHeight = 13;
        Vector2 menuBase = bot.memory.ReadVector2Int(bot.memory.itemOptionsPosition);
        Vector2 tossPos = (menuBase + new Vector2(10, index * barHeight + barHeight / 2)) * Program.GetDPIScaling();

        bot.MouseMove(tossPos);
        await Task.Delay(200);
        bot.LeftClick(tossPos);

        Program.Log("[CrestTransfer] Successfully tossed items overboard.");
    }

    public override void Update()
    {
        base.Update();
        bot.statusLabel.ForeColor = Color.LightGreen;
        if (bot!.combatai == null) return;
        if (bot.IsDead)
        {
            bot.statusLabel.ForeColor = Color.Red;
            Program.Log("DEAD");
            Program.Log("DEAD");
            Program.Log("DEAD");
            Program.Log("DEAD");
            Program.Log("DEAD");
            Program.Log("DEAD");
            Program.Log("DEAD");
            Program.Log("DEAD");
            Program.Log("DEAD");
            Program.Log("DEAD");
            Program.Log("DEAD");
            Program.Log("DEAD");
            bot.Pause();
        }
        var here = bot.currentLocation?.name ?? "";
        var Warper = bot.inventory.GetItem(Program.WarperDevices);

        // 0️⃣ Entry: ensure in layer
        if (!galaxies.Contains(here))
        {
            isMovingToStart = false;
            if (!isMovingToStart)
            {

                LogAction($"Warping to entry galaxy: {galaxies[0]}");
                bot.SetPathTo(galaxies[0]);
                bot.TraversePath();
                isMovingToStart = true;
            }
            return;
        }
        else if (isMovingToStart)
        {
            LogAction("Arrived in Anatolian Expanse—starting loop");
            isMovingToStart = false;
        }

        // 1️⃣ ARRIVAL RESET: clear skip target if we've just warped in
        if (targetNextGalaxy != null && here == targetNextGalaxy)
        {
            LogAction($"Arrived at {here}, resuming normal run.");
            targetNextGalaxy = null;
            // no return here—you want to keep going
        }

        // 2️⃣b  Faction‐avoid: if any outsider shows up, flee to (–15000, 0)
        if (bot.entityList.allShips.Any(e =>
                e.teamname != "Anatolians"
             && e.teamname != "Eminence Front"))
        {
            bot.Shoot(false);
            LogAction("Hostile Player In Gal");
            bot.statusLabel.ForeColor = Color.Purple;
            if (!IsAtSafePoint())
                FlyOut(GetNearestSafePoint());
            if (!IsAtSafePoint() && bot.playerEntity.energyPercent > 0.1f)
            {
                bot.inventory.UseItem(Warper);
            }
            return;
        }

        // 2️⃣ BOSS-SKIP: Strategos spotted?
        if (bot.entityList.allShips.Any(e => e.shipname == "Strategos"))
        {
            bot.Shoot(false);
            LogAction("Boss ‘Strategos’ spotted—skipping system");

            // pick the next one only once
            if (targetNextGalaxy == null)
            {
                currentIndex = (currentIndex + 1) % galaxies.Count;
                targetNextGalaxy = galaxies[currentIndex];
                LogAction($"  → Jumping {here} → {targetNextGalaxy}");
            }

            bot.SetPathTo(targetNextGalaxy);
            bot.TraversePath();
            return;  // bail out this tick so no other logic runs
        }

        /* OLD STRAT CODE
        // 2️⃣  Boss‐skip: if “Strategos” is here, mark cleared & warp away
        if (bot.entityList.allShips.Any(e => e.shipname == "Strategos"))
        {
            LogAction("Boss ‘Strategos’ spotted—skipping system");
            if (!IsAtSafePoint())
                FlyOut(GetNearestSafePoint());
            return;
        }
        */
        //=============================================
        float sp = bot.playerEntity.shieldPercent;
        float ep = bot.playerEntity.energyPercent;
        // Start flee if needed
        if (currentFlee == FleeReason.None)
        {
            if (sp < ShieldFleeLow)
            {
                bot.Shoot(false);
                LogAction("Shield low—retreating to safe coordinates");
                currentFlee = FleeReason.Shield;
                fleePoint = GetSafeRetreatPoint();
            }
            else if (ep < EnergyFleeLow)
            {
                bot.Shoot(false);
                LogAction("Energy low—retreating to safe sun");
                currentFlee = FleeReason.Energy;
                fleePoint = GetSafeRetreatPoint();
            }
        }
        // Handle active flee
        if (currentFlee != FleeReason.None)
        {
            bot.Shoot(false);
            bool done = false;

            if (currentFlee == FleeReason.Shield && sp >= ShieldFleeHigh)
            {
                done = true;
            }
            else if (currentFlee == FleeReason.Energy && ep >= EnergyFleeHigh)
            {
                done = true;
            }

            if (done)
            {
                currentFlee = FleeReason.None;
                fleePoint = null;
            }
            else
            {
                if (fleePoint.HasValue &&
                    Vector2.Distance(bot.playerEntity.position, fleePoint.Value) > 100f)
                {
                    bot.Shoot(false);
                    FlyOut(fleePoint.Value);
                }
                bot.Shoot(false);
                return; // stay in flee mode
            }
        }
        //=============================
        // Weapon Check
        var wep = bot.inventory.GetItem(Program.SDWeapon);
        if (wep != null && wep.currentDurability < 3500)
        {
            LogAction("WEPDUR");
            if (!IsAtSafePoint())
                FlyOut(GetNearestSafePoint());
            if (!IsAtSafePoint() && bot.playerEntity.energyPercent > 0.1f)
            {
                bot.inventory.UseItem(Warper);
            }
            return;
        }

        // 4️⃣  Resource gathering: Safe loot scoop if no enemies within 2500 of the debris
        var debrisList = bot.entityList.debris
            .Where(d => d.isValid && !ignoredDebris.Contains(d.id))
            .Where(d =>
            {
                // filter to just cubes & in-bounds
                if (d.debrisType != Entity.DebrisTypes.cubeDebris) { ignoredDebris.Add(d.id); return false; }
                const float minX = -10000f, maxX = 10000f, minY = -10000f, maxY = 10000f;
                if (d.position.x < minX || d.position.x > maxX || d.position.y < minY || d.position.y > maxY)
                {
                    ignoredDebris.Add(d.id);
                    return false;
                }
                return true;
            })
            .OrderBy(d => Vector2.Distance(bot.playerEntity.position, d.position))
            .ToList();

        foreach (var debris in debrisList)
        {
            // skip if any enemy is within 2500 units of this debris
            bool enemyNearby = bot.entityList.allShips
                .Any(e => e.teamname == "Anatolians"
                       && !string.Equals(e.shiptype, "Heavy Fighter", StringComparison.OrdinalIgnoreCase)
                       && Vector2.Distance(e.position, debris.position) <= 2500f);
            if (enemyNearby)
                continue;

            // safe to scoop this debris
            float dist = Vector2.Distance(bot.playerEntity.position, debris.position);

            if (dist > 40f)
            {
                // fly towards debris
                bot.Shoot(false);
                bot.Autopilot(debris.position);
                if (bot.playerEntity.energyPercent > 0.6f)
                    bot.TryUseSpeedUp(debris.position);
                return;
            }

            // scoop
            lastTriedDebrisId = debris.id;
            bot.SelectTarget(debris.id, ignoreCooldown: true);
            bot.ScoopHold();
            Thread.Sleep(100);
            bot.ScoopUnhold();
            Thread.Sleep(20);

            // if still there and close, mark to ignore
            var stillThere = bot.entityList.GetEntityByID(debris.id);
            if (stillThere != null && Vector2.Distance(bot.playerEntity.position, stillThere.position) <= 50f)
                ignoredDebris.Add(stillThere.id);

            return;
        }

        //=============================
        // 5️⃣  Combat
        var foes = bot.entityList.allShips
             .Where(e => e.teamname == "Anatolians"
                      && !string.Equals(e.shiptype, "Heavy Fighter", StringComparison.OrdinalIgnoreCase))
             .ToList();
        if (foes.Any())
        {
            targetNextGalaxy = null;
            bool moved = false;
            bot.combatai.Update(true, true, out moved, CombatRange, null);
            LogAction("Farming");
            bot.statusLabel.ForeColor = Color.LightGreen;
            return;
        }
      
        //=============================
        // Trove Check
        // If crest transfer task is in progress, wait for it to finish
        if (crestTransferTask != null && !crestTransferTask.IsCompleted)
            return;

        string Crests = "Cache of Anatolian Crests";
        var CurCrests = bot.inventory.GetItem(Crests);

        if (CurCrests != null && CurCrests.quantity > 1000)
        {
            var p = bot.currentLocation;
            string AIBaseGal = "Pisidia";

            if (p != AIBaseGal)
            {
                bot.SetPathTo(AIBaseGal);
                bot.TraversePath();
                LogAction("Moving to Dump");
                return;
            }

            var aibase = bot!.entityList.FindByName("Paracetamol", ref bot.entityList.allShips);
            if (aibase == null)
            {
                LogAction("Alt not found.");
                return;
            }

            float dist = Vector2.Distance(bot.playerEntity.position, aibase.position);
            if (dist > 50f)
            {
                bot.Autopilot(aibase.position);
                LogAction("[CrestTransfer] Approaching AI base...");
                return;
            }

            if (dist < 30f)
                bot.Unstop();

            var scooper = bot!.entityList.FindByName("Paracetamol", ref bot.entityList.allShips);
            if (scooper == null || Vector2.Distance(bot.playerEntity.position, scooper.position) > 50f)
            {
                LogAction("[CrestTransfer] Scooper not nearby. Holding...");
                return;
            }

            // ✅ Start the async task properly
            crestTransferTask = CrestTransfer();
            return;
        }

        // 7️⃣  Mark cleared & pick next
        cleared.Add(here);
        if (cleared.Count >= galaxies.Count)
        {
            cleared.Clear();
        }
        if (targetNextGalaxy == null)
        {
            currentIndex = (currentIndex + 1) % galaxies.Count;
            targetNextGalaxy = galaxies[currentIndex];
            LogAction($"Cleared {here} → next {targetNextGalaxy}");
        }

        // 8️⃣  Warp to next until arrival
        if (here != targetNextGalaxy)
        {
            bot.SetPathTo(targetNextGalaxy);
            bot.TraversePath();
            if (bot.playerEntity.energyPercent > 0.7f)
            {
                bot.inventory.UseItem(Warper);
            }
            return;
        }

        // 9️⃣ Arrived
        targetNextGalaxy = null;
    }

    private Vector2 FleeDirection()
    {
        var foes = bot.entityList.allShips
            .Where(e => e.teamname == "Anatolians")
            .ToList();
        if (foes.Any())
        {
            var near = bot.entityList.GetNearest(
                foes, bot.playerEntity.position, float.MaxValue)!;
            return (bot.playerEntity.position - near.position).normalized;
        }
        var rnd = new Random();
        return new Vector2(
            (float)(rnd.NextDouble() * 2 - 1),
            (float)(rnd.NextDouble() * 2 - 1)
        ).normalized;
    }

    private static readonly Vector2[] SafePoints = new[]
    {
        new Vector2(-14500f, 0f),  // Left
        new Vector2(0f, -14500f),  // Down
        new Vector2(14500f, 0f),   // Right
        new Vector2(0f, 14500f)    // Up
    };
    private Vector2 GetNearestSafePoint()
    {
        var pos = bot.playerEntity.position;
        return SafePoints
            .OrderBy(p => Vector2.Distance(pos, p))
            .First();
    }


    private Vector2 GetSafeRetreatPoint()
    {
        const float combatRadius = 10_000f;
        const float minX = -10000f, maxX = 10000f;
        const float minY = -10000f, maxY = 10000f;

        var anatolians = bot.entityList.allShips
            .Where(e => e.teamname == "Anatolians")
            .ToList();

        // Only include stars within bounds and safe from Anatolians
        var safeSuns = bot.entityList.stars
            .Where(sun =>
                sun.position.x >= minX && sun.position.x <= maxX &&
                sun.position.y >= minY && sun.position.y <= maxY &&
                anatolians.All(e => Vector2.Distance(e.position, sun.position) > combatRadius))
            .ToList();

        var candidates = safeSuns.Any()
            ? safeSuns
            : bot.entityList.stars
                .Where(sun =>
                    sun.position.x >= minX && sun.position.x <= maxX &&
                    sun.position.y >= minY && sun.position.y <= maxY)
                .ToList();

        var targetStar = candidates
            .OrderBy(s => Vector2.Distance(bot.playerEntity.position, s.position))
            .FirstOrDefault();

        if (targetStar != null)
        {
            var dir = (bot.playerEntity.position - targetStar.position).normalized;
            return targetStar.position + dir * 700f;
        }

        return new Vector2(-14500f, 0f); // fallback point outside normal bounds
    }

    private void FlyOut(Vector2 destination)
    {
        bot.Autopilot(destination);
    }
}
