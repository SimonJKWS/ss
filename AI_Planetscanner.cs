using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Numerics;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace ssbot_6_cs
{
    internal class AI_Planetscanner : AI
    {
        public override string? name => "Scanning planets";
        public bool hasScanner;

        private Galaxy? currentTargetGalaxy;
        private Entity? currentTargetSolarbody;
        private List<uint> unscannedSolarbodies = new();
        private List<uint> scannedSolarbodies = new();
        private List<string> ignoredSystems = new();

        private GalaxyScanData currentScanData = new();

        public override void CancelCurrentTarget()
        {
            if (currentTargetGalaxy == null) return;
            ignoredSystems.Add(currentTargetGalaxy.name);
            currentTargetGalaxy = null;
        }

        public class SolarbodyScanData
        {
            public enum Type { Moon, Planet }
            public Type type;
            public string typeName = string.Empty;
            public string name = string.Empty;
            public string scanString = string.Empty;
            public int BaseSlots { get; set; } = 1;
            public List<ResourceData> contains = new();
        }

        public class ResourceData
        {
            public string Name { get; set; } = string.Empty;
            public int PerSlot { get; set; }
            public int TotalAmount { get; set; }
        }

        public class GalaxyScanData
        {
            public string galaxy = string.Empty;
            public List<SolarbodyScanData> planetScans = new();
            public float score;
            public float neighbourScore;
            public float totalScore;

            public Dictionary<string, int> TotalsByResource()
            {
                return planetScans
                    .SelectMany(ps => ps.contains)
                    .GroupBy(r => r.Name)
                    .ToDictionary(g => g.Key, g => g.Sum(r => r.TotalAmount));
            }
        }

        public override void Start(BotInstance bot)
        {
            base.Start(bot);
            hasScanner = bot.inventory.GetItem(Program.PlanetScanners) != null;
            if (!hasScanner)
                bot.LogError("Ship does not have planetscanner, can't start scanning planets");

            GetTargets();
            bot.onSystemChangedAndLoaded += Bot_onSystemChangedAndLoaded;
            bot.gameChat.onNewChatMessage += GameChat_onNewChatMessage;
            bot.onCannotJump += Bot_onCannotJump;
        }

        private void Bot_onCannotJump(string arg1, string arg2)
        {
            if (currentTargetGalaxy == null) return;
            bot.inaccessibleGalaxies.Add(currentTargetGalaxy.name);
            currentTargetGalaxy = null;
            rescanCooldown = 0;
        }

        private void Bot_onSystemChangedAndLoaded()
        {
            if (bot.currentLocation != currentTargetGalaxy) return;
            if (!string.IsNullOrEmpty(bot.currentLocation.ownedBy))
            {
                rescanCooldown = 0;
                currentTargetGalaxy = null;
                return;
            }
            GetTargets();
        }

        private void GameChat_onNewChatMessage(GameChat.ChatMessage message)
        {
            if (!message.message.StartsWith("Scan: ")) return;
            if (currentTargetSolarbody == null) return;

            var scan = new SolarbodyScanData
            {
                type = currentTargetSolarbody.type == Entity.EntityTypes.planet
                    ? SolarbodyScanData.Type.Planet
                    : SolarbodyScanData.Type.Moon,
                typeName = currentTargetSolarbody.type.ToString(),
                name = currentTargetSolarbody.name,
                scanString = message.message
            };

            var baseMatch = Regex.Match(scan.scanString, @"Base Slots:\s*(\d+)");
            if (baseMatch.Success)
                scan.BaseSlots = int.Parse(baseMatch.Groups[1].Value);

            var entryPattern = new Regex(@"\[([^\]]+)\]\s*\((\d+)\)");
            foreach (Match m in entryPattern.Matches(scan.scanString))
            {
                var resName = m.Groups[1].Value;
                var perSlot = int.Parse(m.Groups[2].Value);
                scan.contains.Add(new ResourceData
                {
                    Name = resName,
                    PerSlot = perSlot,
                    TotalAmount = perSlot * scan.BaseSlots
                });
            }

            scannedSolarbodies.Add(currentTargetSolarbody.id);
            unscannedSolarbodies.Remove(currentTargetSolarbody.id);
            currentScanData.planetScans.Add(scan);
            currentTargetSolarbody = null;
        }

        private void GetTargets()
        {
            if (!string.IsNullOrEmpty(bot.currentLocation.ownedBy))
            {
                rescanCooldown = 0;
                currentTargetGalaxy = null;
                return;
            }
            unscannedSolarbodies.Clear();
            foreach (var sb in bot.entityList.solarbodies)
            {
                if ((sb.type != Entity.EntityTypes.planet && sb.type != Entity.EntityTypes.moon) || sb.name.StartsWith("Comet"))
                    continue;
                unscannedSolarbodies.Add(sb.id);
            }
        }

        private long rescanCooldown;
        public override void Update()
        {
            base.Update();
            if (currentTargetGalaxy == null)
            {
                if (Program.time > rescanCooldown)
                {
                    rescanCooldown = Program.time + 5000;
                    UniverseMap.AstarSearch(bot!.currentLocation!, gal => {
                        if (scannedSystems.Any(s => s.galaxy == gal.name)) return true;
                        if (gal.layer != "Wild Space") return true;
                        if (!string.IsNullOrEmpty(gal.ownedBy)) return true;
                        if (gal.explored && gal.planets == 0 && gal.moons == 0) return true;
                        if (bot.inaccessibleGalaxies.Contains(gal.name)) return true;
                        currentTargetGalaxy = gal;
                        currentScanData.galaxy = gal.name;
                        return false;
                    }, ignoredSystems);
                }
                if (currentTargetGalaxy == null)
                {
                    LogAction("No system to scan");
                    bot.StopSilent();
                }
                return;
            }

            if (bot.currentLocation != currentTargetGalaxy)
            {
                LogAction($"Moving to [{currentTargetGalaxy.name}]");
                bot.SetPathTo(currentTargetGalaxy);
                bot.TraversePath();
                return;
            }

            if (currentTargetSolarbody == null)
            {
                if (!unscannedSolarbodies.Any())
                {
                    if (!string.IsNullOrEmpty(currentScanData.galaxy))
                    {
                        scannedSystems.Add(currentScanData);
                        var totals = currentScanData.TotalsByResource();
                        var outDir = Path.Combine("data", "totals");
                        Directory.CreateDirectory(outDir);
                        var outPath = Path.Combine(outDir, currentScanData.galaxy + "_totals.txt");
                        using var writer = new StreamWriter(outPath);

                        // Overall totals
                        writer.WriteLine($"Galaxy: {currentScanData.galaxy}");
                        foreach (var kv in totals)
                            writer.WriteLine($"{kv.Key}: {kv.Value}");
                        writer.WriteLine();

                        // CSV-friendly breakdown header
                        writer.WriteLine("Name,BaseSlots,Metals,NuclearWaste,SpaceOats,Blank,Silicon,Baobabs,Peasants");

                        var mainResources = new[] { "Metals", "Nuclear Waste", "Space Oats", "Silicon", "Baobabs", "Peasants" };

                        foreach (var scan in currentScanData.planetScans)
                        {
                            var perSlotDict = scan.contains.ToDictionary(r => r.Name, r => r.PerSlot);
                            var cols = new List<string> { scan.name, scan.BaseSlots.ToString() };

                            foreach (var res in mainResources)
                            {
                                perSlotDict.TryGetValue(res, out var psVal);
                                cols.Add(psVal.ToString());

                                // 2) after Space Oats, add a blank-column zero
                                if (res == "Space Oats")
                                    cols.Add("0");
                            }

                            writer.WriteLine(string.Join(",", cols));
                        }
                        writer.WriteLine();

                        // Additional resources
                        writer.WriteLine("Additional Resources:");
                        foreach (var scan in currentScanData.planetScans)
                        {
                            var perSlotDict = scan.contains.ToDictionary(r => r.Name, r => r.PerSlot);
                            foreach (var kv in perSlotDict)
                            {
                                if (!mainResources.Contains(kv.Key))
                                    writer.WriteLine($"\"{scan.name}\",{scan.BaseSlots},{kv.Key},{kv.Value}");
                            }
                        }
                    }
                    currentScanData = new GalaxyScanData();
                    scannedSolarbodies.Clear();
                    unscannedSolarbodies.Clear();
                    currentTargetGalaxy = null;
                    SaveScannedSystems();
                    return;
                }
                else
                {
                    Entity nearest = null!;
                    float nearestDist = float.MaxValue;
                    bot.entityList.Enumerate(e =>
                    {
                        if ((e.type != Entity.EntityTypes.planet && e.type != Entity.EntityTypes.moon) || !unscannedSolarbodies.Contains(e.id))
                            return true;
                        var d = Vector2.SqrDistance(bot.playerEntity.position, e.position);
                        if (d < nearestDist)
                        {
                            nearest = e;
                            nearestDist = d;
                        }
                        return true;
                    }, bot.entityList.solarbodies);
                    currentTargetSolarbody = nearest;
                }
            }

            var dist = Vector2.Distance(bot.playerEntity.position, currentTargetSolarbody.position);
            if (dist > 500)
            {
                LogAction($"Flying to [{currentTargetSolarbody.name}]");
                bot.Autopilot(currentTargetSolarbody);
            }
            else
            {
                LogAction($"Scanning [{currentTargetSolarbody.name}]");
                bot.SelectTarget(ref currentTargetSolarbody);
                var scanner = bot.inventory.GetItem(Program.PlanetScanners);
                bot.inventory.UseItem(scanner);
            }
        }

        public static List<GalaxyScanData> scannedSystems = new();
        const string path = "data/systemscans.json";

        public static void LoadScannedSystems()
        {
            scannedSystems.Clear();
            if (!File.Exists(path)) return;
            using var file = File.OpenText(path);
            var json = file.ReadToEnd();
            scannedSystems = JsonConvert.DeserializeObject<List<GalaxyScanData>>(json)! ?? new List<GalaxyScanData>();
        }

        public static void SaveScannedSystems()
        {
            var dir = Path.GetDirectoryName(path);
            if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
                Directory.CreateDirectory(dir);
            using var file = File.CreateText(path);
            var json = JsonConvert.SerializeObject(scannedSystems, Formatting.Indented);
            file.Write(json);
        }
    }
}
