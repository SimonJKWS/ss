using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Text.RegularExpressions;

namespace ssbot_6_cs {
    internal class Wormhole {
        public string name;
        public string leadsTo;

        public Wormhole(string name) {
            this.name = name;
            this.leadsTo = UniverseMap.GetGalaxyNameFromWormhole(name);
        }

        public override string ToString() {
            return name;
        }

        public static implicit operator string(Wormhole w) {
            return w.name;
        }
    }
    internal class Galaxy {
        public int id;
        public string name = "";
        public string layer = "";
        public string ownedBy = "";
        public float dangerFactor;
        public bool isInstance;
        public bool isDungeon;
        public List<Wormhole>? wormholes = new();
        public int dungeons;
        public int stars;
        public int planets;
        public int moons;
        public int asteroids;
        public int aistations;
        public int playerstations;

        public long prospectingCooldown;
        public string requirements = "";

        public bool explored;
        public bool scheduledForRemap;
        public bool isProto;

        public List<string> wormholeNames => wormholes!.ConvertAll(e => e.name);

        public override string ToString() {
            return name!;
        }
        public static implicit operator string(Galaxy g) {
            return g.name!;
        }
    }
    internal class GalaxyPath {
        public bool isValid;
        public bool isCompleted;
        public List<Galaxy> path;
        public int currentNode;

        public GalaxyPath(List<Galaxy> path, int currentNode, int distance) {
            this.path = path;
            this.currentNode = currentNode;
        }

        public GalaxyPath() {
            this.path = new List<Galaxy>();
            this.currentNode = 0;
        }

        public static GalaxyPath Invalid => new GalaxyPath() { isValid = false };

        public int Length() {
            return path.Count;
        }

        public Galaxy GetCurrentNode() {
            return path[currentNode];
        }

        public Galaxy GetNextNode() {
            if(currentNode + 1 >= path.Count) {
                return null;
            }
            return path[currentNode + 1];
        }

        public Galaxy GetPreviousNode() {
            if(currentNode - 1 < 0) {
                return null;
            }
            return path[currentNode - 1];
        }

        public Galaxy GetLastNode() {
            return path[path.Count - 1];
        }

        public Galaxy GetFirstNode() {
            return path[0];
        }

        public void Advance() {
            currentNode++;
        }

        public void Retreat() {
            currentNode--;
        }

        public bool IsLastNode() {
            return currentNode + 1 >= path.Count;
        }

        public bool IsFirstNode() {
            return currentNode - 1 < 0;
        }

        public bool IsEmpty() {
            return path.Count == 0;
        }

        public bool UpdateCurrentNode(Galaxy fromGalaxy) {
            int i = 0;
            foreach(Galaxy galaxy in path) {
                if(galaxy == fromGalaxy) {
                    currentNode = i;
                    return true;
                }
                i++;
            }
            return false;
        }
    }
    internal class GalaxyClaim {
        public static object mtx = new();
        public static List<GalaxyClaim> exploration = new();
        public static List<GalaxyClaim> prospecting = new();
        public static List<GalaxyClaim> dungeons = new();
        internal BotInstance? owner;
        public Galaxy? galaxy;
        public long autoExpireAt;

        private static long updateCooldown;

        public static bool IsClaimed(Galaxy galaxy, ref List<GalaxyClaim> list) {
            lock(mtx) {
                return list.Find(e => e.galaxy == galaxy) != null;
            }
        }
        public static GalaxyClaim Claim(Galaxy galaxy, BotInstance? by, ref List<GalaxyClaim> list) {
            if(IsClaimed(galaxy, ref list)) {
                return null;
            }
            lock(mtx) {
                GalaxyClaim claim = new();
                claim.galaxy = galaxy;
                claim.owner = null;
                claim.autoExpireAt = Program.time + 5 * 60 * 1000;
                list.Add(claim);
                return claim;
            }
        }

        public static void Unclaim(Galaxy galaxy, ref List<GalaxyClaim> list) {
            lock(mtx) {
                list.RemoveAll(e => e.galaxy == galaxy);
            }
        }
        public static void UnclaimAll(BotInstance bot) {
            lock(mtx) {
                exploration.RemoveAll(e => e.owner == bot);
                prospecting.RemoveAll(e => e.owner == bot);
                dungeons.RemoveAll(e => e.owner == bot);
            }
        }

        public static void UpdateClaims() {
            if(Program.time < updateCooldown) return;
            updateCooldown = Program.time + 1000;
            lock(mtx) {
                exploration.RemoveAll(e => e.autoExpireAt < Program.time);
                prospecting.RemoveAll(e => e.autoExpireAt < Program.time);
                dungeons.RemoveAll(e => e.autoExpireAt < Program.time);
            }
        }

        public static GalaxyClaim FindClaim(Galaxy galaxy, ref List<GalaxyClaim> inList) {
            lock(mtx) {
                return inList.Find(e => e.galaxy == galaxy);
            }
        }

        public void RefreshClaim() {
            autoExpireAt = Program.time + 1 * 60 * 1000;
        }
        public void RefreshClaim(long seconds) {
            autoExpireAt = Program.time + seconds * 1000;
        }
    }
    internal static class UniverseMap {
        public static object mtx = new();

        public static List<Galaxy> galaxies = new();
        public static List<Dungeon> dungeons = new();
        public static List<Wormhole> specialWormholes = new();

        public static Galaxy GetGalaxyByID(int ID) {
            lock(mtx) {
                foreach(Galaxy galaxy in galaxies) {
                    if(galaxy.id == ID) {
                        return galaxy;
                    }
                }
                return null;
            }
        }
        public static Galaxy GetGalaxyByName(string name) {
            lock(mtx) {
                return GetGalaxyByNameInternal(name);
            }
        }
        private static Galaxy GetGalaxyByNameInternal(string name) {
            foreach(Galaxy galaxy in galaxies) {
                if(galaxy.name == name) {
                    return galaxy;
                }
            }
            return null;
        }
        public static Galaxy GetGalaxyByPartialName(string partialName) {
            lock(mtx) {
                foreach(Galaxy galaxy in galaxies) {
                    if(galaxy.isDungeon) continue;
                    if(galaxy.name.Contains(partialName)) {
                        return galaxy;
                    }
                }
                return null;
            }
        }
        public static bool IsWarp4(string wormhole) {
            var galName = GetGalaxyNameFromWormhole(wormhole);
            return galName.StartsWith("Juxtaposition ") || galName.StartsWith("Concourse ") || galName.StartsWith("Subspace ");
        }
        public static bool IsViableForExploration(Galaxy galaxy, BotInstance? forBot, List<string> exclude) {
            if((galaxy.explored && !galaxy.scheduledForRemap) || galaxy.isDungeon) {
                return false;
            }
            if(exclude.Contains(galaxy.name)) {
                return false;
            }
            if(forBot != null && !forBot.hasWarp4 && IsWarp4(galaxy.name)) {
                return false;
            }
            if(GalaxyClaim.IsClaimed(galaxy, ref GalaxyClaim.exploration)) {
                return false;
            }
            if(Program.forbiddenSystems.Contains(galaxy.name) || Program.bossSystems.Contains(galaxy.name)) {
                return false;
            }
            if(galaxy.requirements != "") return false;
            return true;
        }
        public static Galaxy GetNearestUnexploredGalaxy(Galaxy fromPoint, BotInstance? forBot, List<string> exclude) {
            Galaxy ret = null;
            AstarSearch(fromPoint, gal => {
                if(Program.bossSystems.Contains(gal)) return true;
                if(IsViableForExploration(gal, forBot, exclude)) {
                    ret = gal;
                    return false;
                }
                foreach(var wh in gal.wormholeNames)
                {
                    if (wh.StartsWith("Hot Proto Wormhole"))
                    {
                        var galName = GetGalaxyByNameInternal(wh.Substring(19));
                        if (galName != null)
                        {
                            if (IsViableForExploration(galName, forBot, exclude))
                            {
                                ret = galName;
                                return false;
                            }
                        }
                    }
                    if (wh.StartsWith("Cold Proto Wormhole"))
                    {
                        var galName = GetGalaxyByNameInternal(wh.Substring(20));
                        if (galName != null)
                        {
                            if (IsViableForExploration(galName, forBot, exclude))
                            {
                                ret = galName;
                                return false;
                            }
                        }
                    }
                    if (wh.StartsWith("Warm Proto Wormhole"))
                    {
                        var galName = GetGalaxyByNameInternal(wh.Substring(20));
                        if (galName != null)
                        {
                            if (IsViableForExploration(galName, forBot, exclude))
                            {
                                ret = galName;
                                return false;
                            }
                        }
                    }
                }
                return true;
            }, exclude);
            if(ret != null) {
                var claim = GalaxyClaim.Claim(ret, forBot, ref GalaxyClaim.exploration);
                claim?.RefreshClaim(10);
            }
            return ret;
        }
        public static List<Galaxy> GetViableUnexploredGalaxies(BotInstance? forBot, List<string> exclude) {
            lock(mtx) {
                List<Galaxy> viable = new();
                foreach(Galaxy galaxy in galaxies) {
                    if(!IsViableForExploration(galaxy, forBot, exclude)) continue;
                    viable.Add(galaxy);
                }
                return viable;
            }
        }
        public static bool IsViableForProspecting(Galaxy galaxy, BotInstance? forBot, List<string> exclude, bool ignoreCooldown = false) {
            // Dungeons
            if(galaxy.isDungeon) {
                return false;
            }
            // Excludes
            if(exclude.Contains(galaxy.name)) {
                return false;
            }
            // Cooldown
            if(!ignoreCooldown && galaxy.prospectingCooldown > Program.time) return false;
            // Warp4
            if(forBot != null && !forBot.hasWarp4 && IsWarp4(galaxy.name)) {
                return false;
            }
            // Not in prospectable layer
            if(!Program.ProspectableLayers.Contains(galaxy.layer)) return false;
            // Claims
            if(GalaxyClaim.IsClaimed(galaxy, ref GalaxyClaim.prospecting)) {
                return false;
            }
            // Forbidden systems
            if(Program.forbiddenSystems.Contains(galaxy.name) || Program.bossSystems.Contains(galaxy.name)) {
                return false;
            }
            // No solarbodies
            if(galaxy.stars == 0 && galaxy.planets == 0 && galaxy.moons == 0) return false;
            // Has wormhole requirements
            if(galaxy.requirements != "") return false;
            // P2P layers
            if(forBot != null && !forBot.isp2p && Program.P2PLayers.Contains(galaxy.layer)) return false;
            return true;
        }
        private static object mtx_prospect = new();
        public static Galaxy GetNearestProspectableGalaxy(Galaxy fromPoint, BotInstance? forBot, List<string> exclude) {
            lock(mtx_prospect) {
                Galaxy ret = null;
                AstarSearch(fromPoint, gal => {
                    if(IsViableForProspecting(gal, forBot, exclude)) {
                        ret = gal;
                        return false;
                    }
                    return true;
                }, exclude);
                if(ret != null) {
                    var claim = GalaxyClaim.Claim(ret, forBot, ref GalaxyClaim.prospecting);
                    claim?.RefreshClaim(10);
                }
                return ret;
            }
        }
        public static List<Galaxy> GetViableProspectableGalaxies(BotInstance? forBot, List<string> exclude) {
            lock(mtx) {
                List<Galaxy> viable = new();
                foreach(Galaxy galaxy in galaxies) {
                    if(!IsViableForProspecting(galaxy, forBot, exclude)) continue;
                    viable.Add(galaxy);
                }
                return viable;
            }
        }
        public static Dungeon GetDungeonByLevel(string levelName) {
            lock(mtx) {
                levelName = GetGalaxyNameFromWormhole(levelName);
                // Iterate through dungeons, if any of the dungeon levels matches the levelName, return the dungeon
                foreach(Dungeon dungeon in dungeons) {
                    foreach(var dungeonLevel in dungeon.levels) {
                        if(dungeonLevel.galaxy == levelName) {
                            return dungeon;
                        }
                    }
                }
                return null;
            }
        }
        public static Dungeon GetDungeonByName(string dungeonName) {
            lock(mtx) {
                return dungeons.Find(dungeon => dungeon.name == dungeonName);
            }
        }
        public static Dungeon.DungeonLevel GetDungeonLevelByName(string dungeonName) {
            lock(mtx) {
                foreach(var dungeon in dungeons) {
                    var level = dungeon.levels.Find(e => e.galaxy == dungeonName);
                    if(level != null) {
                        return level;
                    }
                }
                return null;
            }
        }
        private static object mtxDgLock = new();
        public static string GetNearestDungeon(Galaxy fromPoint, Vector2 dfRange, BotInstance forBot, out GalaxyClaim claim, List<string> exclude = null) {
            if(dfRange.x > 10) {
                dfRange.x /= 100;
                dfRange.y /= 100;
            }
            string ret = "";
            lock(mtxDgLock) {
                Galaxy dgGal = null;
                AstarSearch(fromPoint, (Galaxy gal) => {
                    if(gal.name == "Sol") return true;
                    if(!forBot.botSettings.dgLayers.Contains(gal.layer)) return true;
                    if(gal.dangerFactor < dfRange.x || gal.dangerFactor > dfRange.y) {
                        return true;
                    }
                    // Get all dungeons that have this gal as root
                    List<Dungeon> dgs = dungeons.Where(dg => dg.rootGalaxy == gal.name).ToList();
                    List<string> bossLevels = new();
                    foreach(var dg in dgs) {
                        //foreach(var dgLevel in dg.levels) {
                        //    if(GetDungeonDepthLevel(dgLevel.galaxy) == 0) bossLevels.Add(dgLevel.galaxy);
                        //}
                        dgGal = GetGalaxyByNameInternal(dg.name);
                        if(dgGal != null && GalaxyClaim.IsClaimed(dgGal, ref GalaxyClaim.dungeons)) continue;
                        if(forBot.IsLockedOut(dg.name)) continue;

                        // If there are no boss levels then the dungeon is unexplored and thus available
                        if(!dg.isFullyExplored) {
                            ret = dg.name;
                            return false;
                        }
                        // Remove lockouts and excludes from bossLevels
                        //bossLevels.RemoveAll(bossLevel => {
                        //    if(exclude != null && exclude.Contains(bossLevel)) {
                        //        return true;
                        //    }
                        //    if(bot.IsLockedOut(bossLevel)) {
                        //        return true;
                        //    }
                        //    return false;
                        //});
                        var allSplits = ResolveDungeonSplits(dg, out var bosses);

                        if(bosses.Count == 0) {
                            ret = dg.name;
                            return false;
                        } else {
                            // Iterate over bosses, check if key or value are locked out and if yes then remove it
                            foreach(var boss in bosses) {
                                if(exclude != null && exclude.Contains(boss.Key)) {
                                    bosses.Remove(boss.Key);
                                    continue;
                                }
                                if(forBot.IsLockedOut(boss.Value) || forBot.IsLockedOut(boss.Key)) {
                                    bosses.Remove(boss.Key);
                                    continue;
                                }
                            }
                        }

                        // If there are any boss levels after filter then this dungeon is available at least partially
                        if(bosses.Count > 0) {
                            ret = dg.name;
                            return false;
                        } else {
                            continue;
                        }
                    }

                    // Continue searching
                    return true;
                }, exclude);
                if(ret != null && dgGal != null) {
                    claim = GalaxyClaim.Claim(dgGal, forBot, ref GalaxyClaim.dungeons);
                    claim?.RefreshClaim(30);
                } else {
                    claim = null;
                }
            }
            if(ret == "" && dfRange.x > 0) {
                dfRange.x -= 0.3f;
                ret = GetNearestDungeon(fromPoint, dfRange, forBot, out claim, exclude);
            }
            return ret;
        }
        public static int GetDungeonDepthLevel(string levelName) {
            const string pattern = @"\d+(?=\.[^.]+$)";

            Match match = Regex.Match(levelName, pattern);
            if(match.Success) {
                return int.Parse(match.Value);
            } else {
                return -1;
            }
        }

        public static Galaxy GoUpInDungeon(Galaxy galaxy) {
            var currentLevel = UniverseMap.GetDungeonDepthLevel(galaxy.name);
            if(currentLevel == -1) return null;
            foreach(var item in galaxy.wormholeNames) {
                var wormholeLevel = UniverseMap.GetDungeonDepthLevel(item);
                if(wormholeLevel > currentLevel) {
                    return UniverseMap.GetGalaxyByNameInternal(UniverseMap.GetGalaxyNameFromWormhole(item));
                }
            }
            return null;
        }

        public static Dungeon ResolveCurrentDungeon(Galaxy fromGalaxy) {
            var dungeonLevel = UniverseMap.GetDungeonLevelByName(fromGalaxy.name);
            if(dungeonLevel == null) return null;

            var currentGalaxy = UniverseMap.GetGalaxyByNameInternal(dungeonLevel.galaxy);
            while(currentGalaxy != null) {
                var dungeon = UniverseMap.GetDungeonByName(currentGalaxy.name);
                if(dungeon != null) return dungeon;
                currentGalaxy = GoUpInDungeon(currentGalaxy);
            }
            return null;
        }
        public static string ResolveCurrentDungeonSplit(Galaxy fromGalaxy) {
            var dungeonLevel = UniverseMap.GetDungeonLevelByName(fromGalaxy.name);
            if(dungeonLevel == null) return "";

            var currentGalaxy = UniverseMap.GetGalaxyByNameInternal(dungeonLevel.galaxy);
            Galaxy previousGalaxy = null;
            while(currentGalaxy != null) {
                var wormholes = currentGalaxy.wormholes;
                if(wormholes.Count > 2) {
                    if(previousGalaxy != null)
                        return previousGalaxy.name;
                    else
                        return "";
                }
                previousGalaxy = currentGalaxy;
                currentGalaxy = GoUpInDungeon(currentGalaxy);
            }
            return "";
        }
        public static List<string> ResolveDungeonSplits(Dungeon dungeon, out Dictionary<string, string> splitBossLevels) {
            List<string> uncheckedWormholes = new();
            List<string> checkedWormholes = new();
            List<string> checkedGalaxies = new();
            List<string> splits = new();
            splitBossLevels = new();
            string currentSplit = "";

            var dungeonEntranceGalaxy = GetGalaxyByNameInternal(dungeon.name);
            if(dungeonEntranceGalaxy == null) return new();
            foreach(var item in dungeonEntranceGalaxy.wormholes) {
                uncheckedWormholes.Add(item);
            }

            while(uncheckedWormholes.Count > 0) {
                var currentWormhole = uncheckedWormholes[0];
                uncheckedWormholes.RemoveAt(0);
                checkedWormholes.Add(currentWormhole);

                var galName = GetGalaxyNameFromWormhole(currentWormhole);
                var currentGalaxy = GetGalaxyByNameInternal(galName);
                if(currentGalaxy == null) continue;
                if(checkedGalaxies.Contains(currentGalaxy.name)) continue;
                checkedGalaxies.Add(currentGalaxy.name);

                var currentDgLevel = GetDungeonDepthLevel(currentGalaxy.name);
                if(currentDgLevel == -1) continue;
                Galaxy previousGalaxy = null;
                // Get gate to previous galaxy
                foreach(var item in currentGalaxy.wormholes) {
                    var thisWormholeLevel = GetDungeonDepthLevel(GetGalaxyNameFromWormhole(item));
                    if(thisWormholeLevel != currentDgLevel - 1 && thisWormholeLevel > currentDgLevel) {
                        previousGalaxy = GetGalaxyByNameInternal(GetGalaxyNameFromWormhole(item));
                        break;
                    }
                }

                // Get current split
                currentSplit = ResolveCurrentDungeonSplit(currentGalaxy);
                // If this is boss level then no more splits, write down the boss level
                if(currentDgLevel == 0) {
                    if(!splitBossLevels.ContainsKey(currentSplit)) {
                        splitBossLevels.Add(currentSplit, currentGalaxy.name);
                    }
                } else {
                    // Get unchecked wormholes
                    foreach(var item in currentGalaxy.wormholeNames) {
                        if(checkedWormholes.Contains(item)) continue;
                        var thisWormholeLevel = GetDungeonDepthLevel(GetGalaxyNameFromWormhole(item));
                        if(thisWormholeLevel == -1) continue;
                        uncheckedWormholes.Add(item);
                    }
                    // Check this gal for splits
                    if(currentGalaxy.wormholes.Count > 2) {
                        splits.AddRange(GetDungeonSplitsInWormholes(currentGalaxy.wormholeNames, currentGalaxy));
                        if(currentSplit != "") {
                            splits.Remove(currentSplit);
                        }
                    }
                }
                previousGalaxy = currentGalaxy;
            }
            // Filter splits - check the letter of split and keep only the splits with the lowest number for each unique letter
            Dictionary<string, List<string>> groups = new();
            foreach(var item in splits) {
                var letter = item[^1].ToString();
                if(!groups.ContainsKey(letter)) {
                    groups.Add(letter, new());
                }
                groups[letter].Add(item);
            }
            // Only pick the lowest number from each group leaving one in the list
            List<string> groupedSplits = new();
            foreach(var item in groups) {
                var lowest = item.Value[0];
                foreach(var item2 in item.Value) {
                    if(GetDungeonDepthLevel(item2) < GetDungeonDepthLevel(lowest)) {
                        lowest = item2;
                    }
                }
                groupedSplits.Add(lowest);
            }

            return groupedSplits;
        }
        public static List<string> GetDungeonSplitsInWormholes(List<string> wormholes, Galaxy fromGalaxy) {
            List<string> ret = new();
            var currentDGLevel = UniverseMap.GetDungeonDepthLevel(fromGalaxy.name);
            foreach(var item in wormholes) {
                var thisGateLevel = UniverseMap.GetDungeonDepthLevel(item);
                var galName = UniverseMap.GetGalaxyNameFromWormhole(item);
                if(thisGateLevel > currentDGLevel || thisGateLevel == -1) continue;
                ret.Add(UniverseMap.GetGalaxyNameFromWormhole(item));
            }
            return ret;
        }

        public static string GetGalaxyFromDungeon(string dungeonName) {
            dungeonName = GetGalaxyNameFromWormhole(dungeonName);
            string pattern = @"DG\s+(.*?)\s+\S+$";
            Match match = Regex.Match(dungeonName, pattern);

            if(match.Success) {
                return match.Groups[1].Value;
            }

            return dungeonName;
        }
        class Node {
            public Galaxy? galaxy;
            public Node? parent;
            public int gScore; // Cost of path from start to node
        }
        public static GalaxyPath GetPath(Galaxy from, Galaxy to, List<string>? ignoredGalaxies = null, bool hasWarp4 = true) {
            if(from == null || to == null) return GalaxyPath.Invalid;
            lock(mtx) {
                List<Galaxy> path = new List<Galaxy>();

                bool success = false;
                List<Node> openList = new List<Node>();
                List<Node> closedList = new List<Node>();

                Node startNode = new Node();
                startNode.galaxy = from;
                startNode.parent = null;
                startNode.gScore = 0;
                openList.Add(startNode);

                while(openList.Count > 0) {
                    // Get node with lowest gScore
                    Node currentNode = openList[0];
                    for(int i = 1; i < openList.Count; i++) {
                        if(openList[i].gScore < currentNode.gScore) {
                            currentNode = openList[i];
                        }
                    }
                    // Remove currentNode from openList
                    openList.Remove(currentNode);
                    closedList.Add(currentNode);
                    // If currentNode is goal, return path
                    if(currentNode.galaxy == to) {
                        success = true;
                        Node node = currentNode;
                        while(node != null) {
                            path.Add(node.galaxy);
                            node = node.parent;
                        }
                        path.Reverse();
                        break;
                    }
                    // If not goal then check its neighbours and add them to open list
                    foreach(Wormhole wormhole in currentNode.galaxy.wormholes) {
                        if(wormhole == null) continue;
                        string galName = wormhole.leadsTo;
                        Galaxy neighbour = GetGalaxyByNameInternal(galName);
                        // Validate neighbour
                        if(neighbour == null) continue;
                        bool isTarget = neighbour.name == to.name;
                        if(!isTarget) {
                            if(IsWarp4(neighbour) && !hasWarp4) continue;
                            if(ignoredGalaxies != null && ignoredGalaxies.Contains(neighbour.name)) continue; // Do not path through ignored galaxies
                            if(IsDungeon(neighbour.name) && GetDungeonDepthLevel(neighbour.name) == 0) continue; // Do not path through dungeon bosses
                        }                                                       
                        bool inClosedList = false; // If neighbour is in closedList, continue
                        foreach(Node node in closedList) {
                            if(node.galaxy == neighbour) {
                                inClosedList = true;
                                break;
                            }
                        }
                        if(inClosedList) {
                            continue;
                        }
                        // Calculate tentative gScore for neighbour
                        int tentativeGScore = currentNode.gScore + 1;
                        // If neighbour is not in openList, add it
                        bool inOpenList = false;
                        Node neighbourNode = null;
                        foreach(Node node in openList) {
                            if(node.galaxy == neighbour) {
                                inOpenList = true;
                                neighbourNode = node;
                                break;
                            }
                        }
                        if(!inOpenList) {
                            neighbourNode = new Node();
                            neighbourNode.galaxy = neighbour;
                            openList.Add(neighbourNode);
                        }
                        // If this path to neighbour is better than any previous one, set neighbour's parent to currentNode
                        if(tentativeGScore < neighbourNode.gScore || neighbourNode.parent == null) {
                            neighbourNode.parent = currentNode;
                            neighbourNode.gScore = tentativeGScore;
                        }
                    }
                }
                if(!success) path.Clear();

                GalaxyPath ret = new GalaxyPath();
                ret.path = path;
                ret.isValid = true;
                if(path.Count == 0) ret.isValid = false;
                ret.isCompleted = false;
                return ret;
            }
        }
        public delegate bool AstarSearchCallback(Galaxy galaxy);
        public static void AstarSearch(Galaxy start, AstarSearchCallback callback, List<string>? ignoredGalaxies = null) {
            if(start == null) return;
            if(callback == null) return;
            lock(mtx) {
                List<Galaxy> path = new List<Galaxy>();

                List<Node> openList = new List<Node>();
                List<Node> closedList = new List<Node>();

                Node startNode = new Node();
                startNode.galaxy = start;
                startNode.parent = null;
                startNode.gScore = 0;
                openList.Add(startNode);

                while(openList.Count > 0) {
                    // Get node with lowest gScore
                    Node currentNode = openList[0];
                    for(int i = 1; i < openList.Count; i++) {
                        if(openList[i].gScore < currentNode.gScore) {
                            currentNode = openList[i];
                        }
                    }
                    // Remove currentNode from openList
                    openList.Remove(currentNode);
                    closedList.Add(currentNode);
                    // Invoke callback for current node, if it returns false then break the loop
                    if(!callback(currentNode.galaxy)) {
                        return;
                    }
                    // If not goal then check its neighbours and add them to open list
                    foreach(string wormholeName in currentNode.galaxy.wormholes) {
                        if(wormholeName == null) continue;
                        string galName = GetGalaxyNameFromWormhole(wormholeName);
                        Galaxy neighbour = GetGalaxyByNameInternal(galName);
                        // Validate neighbour
                        if(neighbour == null) continue;
                        if(ignoredGalaxies != null && ignoredGalaxies.Contains(neighbour.name)) continue; // Do not path through ignored galaxies
                        if(IsDungeon(neighbour.name) && GetDungeonDepthLevel(neighbour.name) == 0) continue; // Do not path through dungeon bosses
                                                                                                             // If neighbour is in closedList, continue
                        bool inClosedList = false;
                        foreach(Node node in closedList) {
                            if(node.galaxy == neighbour) {
                                inClosedList = true;
                                break;
                            }
                        }
                        if(inClosedList) {
                            continue;
                        }
                        // Calculate tentative gScore for neighbour
                        int tentativeGScore = currentNode.gScore + 1;
                        // If neighbour is not in openList, add it
                        bool inOpenList = false;
                        Node neighbourNode = null;
                        foreach(Node node in openList) {
                            if(node.galaxy == neighbour) {
                                inOpenList = true;
                                neighbourNode = node;
                                break;
                            }
                        }
                        if(!inOpenList) {
                            neighbourNode = new Node();
                            neighbourNode.galaxy = neighbour;
                            openList.Add(neighbourNode);
                        }
                        // If this path to neighbour is better than any previous one, set neighbour's parent to currentNode
                        if(tentativeGScore < neighbourNode.gScore || neighbourNode.parent == null) {
                            neighbourNode.parent = currentNode;
                            neighbourNode.gScore = tentativeGScore;
                        }
                    }
                }
            }
        }
        public static int GetDistance(Galaxy from, Galaxy to) {
            GalaxyPath path = GetPath(from, to, null);
            if(path.path.Count == 0) return int.MaxValue;
            return path.path.Count;
        }

        /// <summary>
        /// Returns true if new galaxy was added, false if error occurred or an existing galaxy was updated
        /// </summary>
        public static bool AddGalaxy(Galaxy system) {
            lock(mtx) {
                system.explored = true;
                ExtractGalaxiesFromWormholes(system, system.wormholeNames);
                if(!IsDungeon(system.name)) {
                    ExtractDungeonsFromWormholes(ref system);
                }
                // Check if system already exists
                foreach(Galaxy galaxy in galaxies) {
                    if(galaxy.name == system.name || (system.id != 0 && galaxy.id == system.id)) {
                        // Update system data
                        galaxy.id = system.id;
                        galaxy.layer = system.layer;
                        galaxy.dangerFactor = system.dangerFactor;
                        galaxy.isInstance = system.isInstance;
                        galaxy.dungeons = system.dungeons;
                        galaxy.stars = system.stars;
                        galaxy.planets = system.planets;
                        galaxy.moons = system.moons;
                        galaxy.asteroids = system.asteroids;
                        galaxy.aistations = system.aistations;
                        galaxy.playerstations = system.playerstations;
                        galaxy.explored = true;
                        galaxy.scheduledForRemap = false;
                        galaxy.wormholes = system.wormholes;
                        Save();
                        return false;
                    }
                }
                galaxies.Add(system);
                Save();
                return true;
            }
        }
        public static void RemoveGalaxy(Galaxy system) {
            lock(mtx) {
                galaxies.Remove(system);
            }
        }
        public static void AddSpecialWormhole(Wormhole wh) {
            lock(mtx) {
                specialWormholes.Add(wh);
            }
        }
        public static List<int> GetConnections(Galaxy system) {
            List<int> connections = new List<int>();
            foreach(string wormhole in system.wormholes) {
                string galNameFromWormhole = GetGalaxyNameFromWormhole(wormhole);
                foreach(Galaxy galaxy in galaxies) {
                    if(galaxy.name == galNameFromWormhole) {
                        connections.Add(galaxy.id);
                    }
                }
            }
            return connections;
        }

        public static void ExtractGalaxiesFromWormholes(Galaxy rootGalaxy, List<string> wormholes) {
            // Go through wormholes, extract galaxy name from wormhole and add it as new unexplored galaxy
            foreach(string wormhole in wormholes) {
                if(specialWormholes.Find(e => e.name == wormhole) != null) {
                    Program.Log("UniverseMap: Skipping special wormhole during extraction: " + wormhole);
                    continue;
                }
                string galaxyName = GetGalaxyNameFromWormhole(wormhole);
                if(!string.IsNullOrEmpty(galaxyName)) {
                    Galaxy galaxy = GetGalaxyByNameInternal(galaxyName);
                    if(galaxy == null) {
                        // Add as new galaxy
                        Galaxy newGalaxy = new Galaxy();
                        newGalaxy.explored = false;
                        newGalaxy.name = galaxyName;
                        newGalaxy.isDungeon = IsDungeon(wormhole);
                        newGalaxy.layer = rootGalaxy.layer;
                        newGalaxy.isProto = (wormhole.StartsWith("Hot Proto Wormhole") || wormhole.StartsWith("Warm Proto Wormhole") || wormhole.StartsWith("Cold Proto Wormhole"));
                        //newGalaxy.wormholes.Add("Gate to " + system.name);

                        Program.Log("UniverseMap: New galaxy added from wormhole: " + newGalaxy.name);
                        galaxies.Add(newGalaxy);
                    }
                }
            }
        }
        public static void ExtractDungeonsFromWormholes(ref Galaxy galaxy) {
            lock(mtx) {
                foreach(var wormhole in galaxy.wormholes) {
                    string galaxyName = GetGalaxyNameFromWormhole(wormhole);
                    if(galaxyName == "" || !galaxyName.Contains("DG ")) continue;
                    Dungeon dungeon = new();
                    dungeon.name = galaxyName;
                    dungeon.rootGalaxy = galaxy.name;
                    dungeon.depth = GetDungeonDepthLevel(galaxyName);
                    dungeons.Add(dungeon);
                    Program.Log("UniverseMap: New dungeon added from wormhole: " + dungeon.name);
                }
            }
        }

        public static bool IsDungeon(string gateName) {
            if(gateName.Contains("DG ")) {
                return true;
            }
            return false;
        }
        public static string GetGalaxyNameFromWormhole(string wormholeName)
        {
            if (wormholeName.Contains("Cold Proto Wormhole to "))
            {
                return wormholeName.Substring(24);
            }
            if (wormholeName.Contains("Hot Proto Wormhole to "))
            {
                return wormholeName.Substring(23);
            }
            if (wormholeName.Contains("Warm Proto Wormhole to "))
            {
                return wormholeName.Substring(24);
            }
            if (wormholeName.Contains("Gate to ")) {
                return wormholeName.Substring(8);
            }
            if(wormholeName.Contains("Wormhole to ")) {
                return wormholeName.Substring(12);
            }
            if(wormholeName.Contains("Rift to ")) {
                return wormholeName.Substring(8);
            }
            if(wormholeName.Contains("Gateway to ")) {
                return wormholeName.Substring(11);
            }
            return wormholeName;
        }

        public static void Save() {
            string universeFilePath = Path.Combine(Program.DATA_FOLDER, "universe.json");
            string dungeonFilePath = Path.Combine(Program.DATA_FOLDER, "dungeons.json");
            if(!Directory.Exists(Program.DATA_FOLDER)) {
                Directory.CreateDirectory(Program.DATA_FOLDER);
            }
            lock(mtx) {
                // Put dungeons as last
                galaxies = galaxies.OrderBy(g => g.isDungeon).ToList();
                // Save universe
                using(StreamWriter file = File.CreateText(universeFilePath)) {
                    if(file != null) {
                        var j = JsonConvert.SerializeObject(galaxies, Formatting.Indented);
                        file.Write(j.ToString());
                        file.Close();
                    }
                }
                // Save dungeons
                using(StreamWriter file = File.CreateText(dungeonFilePath)) {
                    if(file != null) {
                        JArray j = new JArray();
                        foreach(Dungeon dungeon in dungeons) {
                            JObject jDungeon = new JObject {
                                            { "name", dungeon.name },
                                            { "rootGalaxy", dungeon.rootGalaxy },
                                            { "depth", dungeon.depth },
                                            { "isFullyExplored", dungeon.isFullyExplored },
                                            { "levels", JToken.Parse(JsonConvert.SerializeObject(dungeon.levels, Formatting.Indented)) }
                                        };
                            j.Add(jDungeon);
                        }
                        //var j = JsonConvert.SerializeObject(dungeons, Formatting.Indented);
                        file.Write(j.ToString());
                        file.Close();
                    }
                }
                // Save special wormholes
                using(StreamWriter file = File.CreateText(Path.Combine(Program.DATA_FOLDER, "specialWormholes.json"))) {
                    if(file != null) {
                        var j = JsonConvert.SerializeObject(specialWormholes, Formatting.Indented);
                        file.Write(j.ToString());
                        file.Close();
                    }
                }
                // End
            }
        }

        public static void Load() {
            string universeFilePath = Path.Combine(Program.DATA_FOLDER, "universe.json");
            string dungeonFilePath = Path.Combine(Program.DATA_FOLDER, "dungeons.json");
            // Load universe
            if(!File.Exists(universeFilePath)) {
                Program.Log("UniverseMap: No universe file found");
            } else {
                using(StreamReader file = File.OpenText(universeFilePath)) {
                    if(file != null) {
                        galaxies = JsonConvert.DeserializeObject<List<Galaxy>>(file.ReadToEnd());
                        file.Close();
                        // Remove galaxies with duplicated names from galaxy list
                        HashSet<string> uniqueGalaxyNames = new HashSet<string>();
                        List<Galaxy> uniqueGalaxies = new List<Galaxy>();
                        foreach(Galaxy galaxy in galaxies) {
                            if(!uniqueGalaxyNames.Contains(galaxy.name)) {
                                uniqueGalaxyNames.Add(galaxy.name);
                                uniqueGalaxies.Add(galaxy);
                            }
                        }
                        galaxies = uniqueGalaxies;

                        Program.Log("Loaded " + galaxies.Count + " galaxies");
                    } else {
                        Program.LogError("Unable to open file: universe.json");
                    }
                }
            }
            // Load dungeons
            if(!File.Exists(dungeonFilePath)) {
                Program.Log("UniverseMap: No dungeons file found");
            } else {
                using(StreamReader file = File.OpenText(dungeonFilePath)) {
                    if(file != null) {
                        JArray j = JArray.Parse(file.ReadToEnd());
                        foreach(JObject jDungeon in j) {
                            Dungeon dungeon = new Dungeon();
                            dungeon.name = (string)jDungeon["name"];
                            dungeon.rootGalaxy = (string)jDungeon["rootGalaxy"];
                            dungeon.depth = (int)jDungeon["depth"];
                            if(jDungeon["isFullyExplored"] != null) dungeon.isFullyExplored = (bool)jDungeon["isFullyExplored"];
                            dungeon.levels = JsonConvert.DeserializeObject<List<Dungeon.DungeonLevel>>(jDungeon["levels"].ToString());
                            dungeons.Add(dungeon);
                        }
                        //dungeons = JsonConvert.DeserializeObject<List<Dungeon>>(file.ReadToEnd());
                        file.Close();
                        Program.Log("Loaded " + dungeons.Count + " dungeons");
                    } else {
                        Program.LogError("Unable to open file: dungeons.json");
                    }
                }
            }
            // Load special wormholes
            if(!File.Exists(Path.Combine(Program.DATA_FOLDER, "specialWormholes.json"))) {
                Program.Log("UniverseMap: No special wormholes file found");
            } else {
                using(StreamReader file = File.OpenText(Path.Combine(Program.DATA_FOLDER, "specialWormholes.json"))) {
                    if(file != null) {
                        specialWormholes = JsonConvert.DeserializeObject<List<Wormhole>>(file.ReadToEnd());
                        file.Close();
                        Program.Log("Loaded " + specialWormholes.Count + " special wormholes");
                    } else {
                        Program.LogError("Unable to open file: specialWormholes.json");
                    }
                }
            }
            // End
        }

    }
}
