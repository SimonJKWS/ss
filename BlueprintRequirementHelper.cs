using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

public class BuildRequirement
{
    public string Name { get; set; }
    public long Amount { get; set; }
    public long? Manhours { get; set; }
    public long? Workforce { get; set; }
    public List<BuildRequirement> SubRequirements { get; } = new List<BuildRequirement>();
}

public static class BlueprintRequirementHelper
{
    private static readonly Dictionary<string, string> AllItemBlocks = new(StringComparer.OrdinalIgnoreCase);
    private static readonly Dictionary<string, List<string>> ItemToBlueprints = new(StringComparer.OrdinalIgnoreCase);
    private static bool _indexBuilt;

    private static readonly HashSet<string> IgnoredItems = new(StringComparer.OrdinalIgnoreCase)
    {
        "Credits",
    };

    public static void LoadAllItemsFile(string path)
    {
        var raw = File.ReadAllText(path);
        AllItemBlocks.Clear();
        var headerRx = new Regex(@"^\s*\*\s*(?<name>.+?),", RegexOptions.Multiline);
        var matches = headerRx.Matches(raw);
        for (int i = 0; i < matches.Count; i++)
        {
            var name = matches[i].Groups["name"].Value.Trim();
            var start = matches[i].Index;
            var end = i < matches.Count - 1 ? matches[i + 1].Index : raw.Length;
            AllItemBlocks[name] = raw.Substring(start, end - start);
        }
        BuildItemToBlueprintIndex();
    }

    private static void BuildItemToBlueprintIndex()
    {
        if (_indexBuilt) return;
        foreach (var kv in AllItemBlocks)
        {
            if (!kv.Key.EndsWith("Blueprint", StringComparison.OrdinalIgnoreCase)) continue;

            foreach (var line in kv.Value.Split('\n'))
            {
                var m = Regex.Match(line, @"Item:\s*\[\[(?<item>[^\]]+)\]\]", RegexOptions.IgnoreCase);
                if (m.Success)
                {
                    var prod = m.Groups["item"].Value.Trim();
                    if (!ItemToBlueprints.TryGetValue(prod, out var list))
                        ItemToBlueprints[prod] = list = new List<string>();
                    list.Add(kv.Key);
                }
            }
        }
        _indexBuilt = true;
    }

    public static BuildRequirement GetFullBuildRequirements(string itemName)
        => BuildRecursive(itemName, 1, new HashSet<string>(StringComparer.OrdinalIgnoreCase));

    private static BuildRequirement BuildRecursive(string itemName, long amount, HashSet<string> ancestors)
    {
        if (ancestors.Contains(itemName)) return null;
        ancestors.Add(itemName);

        var node = new BuildRequirement { Name = itemName, Amount = amount };
        var isBlueprint = itemName.EndsWith("Blueprint", StringComparison.OrdinalIgnoreCase);

        // 1) If node is a blueprint, get its stats
        if (isBlueprint && AllItemBlocks.TryGetValue(itemName, out var bpBlock))
        {
            var mh = Regex.Match(bpBlock, @"Manhours:\s*([0-9,]+)", RegexOptions.IgnoreCase);
            if (mh.Success) node.Manhours = long.Parse(mh.Groups[1].Value.Replace(",", ""));
            var wf = Regex.Match(bpBlock, @"Maximum workforce:\s*([0-9,]+)", RegexOptions.IgnoreCase);
            if (wf.Success) node.Workforce = long.Parse(wf.Groups[1].Value.Replace(",", ""));
        }
        // 2) Else if not blueprint but has producers, inherit first producer's stats
        else if (!isBlueprint && ItemToBlueprints.TryGetValue(itemName, out var producers) && producers.Count > 0)
        {
            var firstBp = producers[0];
            if (AllItemBlocks.TryGetValue(firstBp, out var pb))
            {
                var mh = Regex.Match(pb, @"Manhours:\s*([0-9,]+)", RegexOptions.IgnoreCase);
                if (mh.Success) node.Manhours = long.Parse(mh.Groups[1].Value.Replace(",", ""));
                var wf = Regex.Match(pb, @"Maximum workforce:\s*([0-9,]+)", RegexOptions.IgnoreCase);
                if (wf.Success) node.Workforce = long.Parse(wf.Groups[1].Value.Replace(",", ""));
            }
        }

        // Terminal: ignored or no block
        if (IgnoredItems.Contains(itemName) || !AllItemBlocks.TryGetValue(itemName, out var block))
            return node;

        // Recurse materials
        if (isBlueprint)
        {
            foreach (var (n, amt) in ParseMaterials(block))
            {
                var c = BuildRecursive(n, amt * amount, new HashSet<string>(ancestors));
                if (c != null) node.SubRequirements.Add(c);
            }
        }
        else if (ItemToBlueprints.TryGetValue(itemName, out var prods2))
        {
            foreach (var bp in prods2)
            {
                if (!AllItemBlocks.TryGetValue(bp, out var blk2)) continue;
                foreach (var (n, amt) in ParseMaterials(blk2))
                {
                    var c = BuildRecursive(n, amt * amount, new HashSet<string>(ancestors));
                    if (c != null) node.SubRequirements.Add(c);
                }
            }
        }

        return node;
    }

    private static IEnumerable<(string name, long amount)> ParseMaterials(string block)
    {
        var list = new List<(string, long)>();
        var lines = block.Split('\n');
        bool inMaterials = false;

        foreach (var raw in lines)
        {
            var line = raw.Trim();
            // start on either Initial or Periodic Materials
            if (line.StartsWith("Initial Materials:", StringComparison.OrdinalIgnoreCase) ||
                line.StartsWith("Periodic Materials:", StringComparison.OrdinalIgnoreCase))
            {
                inMaterials = true;
                continue;
            }

            // once we see Weight: or Size:, we're done
            if (inMaterials && (line.StartsWith("Weight:", StringComparison.OrdinalIgnoreCase) ||
                                line.StartsWith("Size:", StringComparison.OrdinalIgnoreCase)))
            {
                break;
            }

            if (!inMaterials)
                continue;

            // skip any purely blank lines in the middle
            if (string.IsNullOrWhiteSpace(line))
                continue;

            // now attempt to parse either [[Item]] or Credits
            var mItem = Regex.Match(line, @"^([0-9,]+)\s+\[\[([^\]]+)\]\](\*)?", RegexOptions.None);
            if (mItem.Success)
            {
                var amt = long.Parse(mItem.Groups[1].Value.Replace(",", ""));
                var name = mItem.Groups[2].Value + (mItem.Groups[3].Success ? "*" : "");
                list.Add((name, amt));
                continue;
            }

            var mCred = Regex.Match(line, @"^([0-9,]+)\s+Credits", RegexOptions.IgnoreCase);
            if (mCred.Success)
            {
                var amt = long.Parse(mCred.Groups[1].Value.Replace(",", ""));
                list.Add(("Credits", amt));
            }
        }

        return list;
    }

    public static Dictionary<string, long> FlattenRequirements(BuildRequirement req)
    {
        var d = new Dictionary<string, long>(StringComparer.OrdinalIgnoreCase);
        void Recur(BuildRequirement r)
        {
            if (r == null) return;
            d.TryGetValue(r.Name, out var cur);
            d[r.Name] = cur + r.Amount;
            foreach (var s in r.SubRequirements) Recur(s);
        }
        Recur(req);
        return d;
    }

    public static void PrintRequirementsTree(BuildRequirement req, TextWriter w, string indent = "", bool last = true)
    {
        if (req == null) return;
        w.Write(indent);
        w.Write(last ? "└── " : "├── ");
        var sb = new StringBuilder($"{req.Name} (x{req.Amount:N0})");
        if (req.Manhours.HasValue)
        {
            sb.Append($"  Manhours {req.Manhours.Value:N0} | Workforce: ");
            sb.Append(req.Workforce.HasValue ? req.Workforce.Value.ToString("N0") : "∞");
        }
        w.WriteLine(sb.ToString());
        for (int i = 0; i < req.SubRequirements.Count; i++)
        {
            PrintRequirementsTree(req.SubRequirements[i], w,
                indent + (last ? "    " : "│   "), i == req.SubRequirements.Count - 1);
        }
    }

    public static void PrintShoppingList(BuildRequirement req, TextWriter w)
    {
        foreach (var kv in FlattenRequirements(req).OrderBy(k => k.Key))
            w.WriteLine($"{kv.Key}: {kv.Value:N0}");
    }
}
