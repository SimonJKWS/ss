using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using ssbot_6_cs;

internal class AI_ScoopLoot : AI
{
    public override string? name => "Scoop Loot";
    private readonly HashSet<uint> ignoredDebris = new();
    private static readonly string StationGalaxy = "Pisidia";
    private static readonly string StationName = "Byzantion";
    private const float ScoopRange = 100f;
    private readonly Vector2 ScooperAnchorPosition = new Vector2(0, -14500);
    private const float ScooperHoldRange = 500f;

    private BotInstance bot;
    private Entity? station;

    private static readonly string[] CrestItems = new[]
    {
        "Chest of Anatolian Crests",
        "Cache of Anatolian Crests",
        "Anatolian Crest"
    };

    public override void Start(BotInstance bot)
    {
        base.Start(bot);
        this.bot = bot;
        bot.inventory.Update();
    }

    public override void Update()
    {
        base.Update();
        bot.statusLabel.ForeColor = Color.LightBlue;

        // Step 1: Maintain Position Near Anchor
        float distanceToAnchor = Vector2.Distance(bot.playerEntity.position, ScooperAnchorPosition);
        if (distanceToAnchor > ScooperHoldRange)
        {
            LogAction($"Moving to scooper anchor (distance {distanceToAnchor:F0})");
            bot.Autopilot(ScooperAnchorPosition);
            return;
        }

        // Step 2: Stop if within range and moving
        if (bot.playerEntity.speed > 1f)
        {
            LogAction("In position — stopping.");
            bot.Unstop();
            return;
        }

        // Step 3: Check for debris to scoop
        var debris = bot.entityList.debris
            .Where(d => d.isValid && !ignoredDebris.Contains(d.id))
            .Where(d => d.debrisType == Entity.DebrisTypes.cubeDebris)
            .Where(d => Vector2.Distance(d.position, bot.playerEntity.position) <= ScoopRange)
            .OrderBy(d => Vector2.Distance(d.position, bot.playerEntity.position))
            .FirstOrDefault();

        if (debris == null)
        {
            LogAction("Waiting for loot...");
            return;
        }

        if (Vector2.Distance(bot.playerEntity.position, debris.position) > 80f)
        {
            LogAction("Loot is too far.");
            return;
        }

        bot.SelectTarget(debris.id, ignoreCooldown: true);
        bot.ScoopHold();
        Thread.Sleep(100);
        bot.ScoopUnhold();
        Thread.Sleep(20);

        var stillThere = bot.entityList.GetEntityByID(debris.id);
        if (stillThere != null)
            ignoredDebris.Add(debris.id);

        LogAction($"Scooped: {debris.name} at {debris.position}");
    }
}
