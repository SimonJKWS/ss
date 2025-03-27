using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using ssbot_6_cs;

namespace ssbot_6_cs
{
    internal static class BotDebugTools
    {
        public static void DumpGuiTreeAsMemoryAddresses(BotInstance bot, string baseLabel = "guiStart")
        {
            var memory = bot.memory;

            nint baseAddr = baseLabel switch
            {
                "gui2Start" => memory.gui2Start.finalAddress,
                "gui3Start" => memory.gui3Start.finalAddress,
                _ => memory.guiStart.finalAddress
            };

            nint guiStart = memory.ReadAddress(baseAddr);
            SSGuiElement root = new();
            root.Read(memory, guiStart);

            List<string> output = new();
            output.Add("// ===== GUI MemoryAddress Dump =====");

            string label = baseLabel switch
            {
                "gui2Start" => "GUI2_BASE",
                "gui3Start" => "GUI_BASE",  // Still GUI_BASE as that's the underlying static address
                _ => "GUI_BASE"
            };

            List<int> basePath = baseLabel switch
            {
                "gui2Start" => new List<int> { 0x38, 0x24 },
                "gui3Start" => new List<int> { 0x38, 0x4 },
                _ => new List<int> { 0x38, 0x20 }
            };

            Traverse(memory, root, label, basePath, output, 0);

            string file = $"VerifiedGuiPointers_{baseLabel}.cs";
            File.WriteAllLines(file, output);
            bot.Log($"[GUI Dump] Written to {file}");
        }
        public static void DumpGuiTreeAsMemoryAddresses2(BotInstance bot, string baseLabel = "gui2Start")
        {
            var memory = bot.memory;

            nint baseAddr = baseLabel switch
            {
                "guiStart" => memory.gui2Start.finalAddress,
                "gui3Start" => memory.gui3Start.finalAddress,
                _ => memory.gui2Start.finalAddress
            };

            nint gui2Start = memory.ReadAddress(baseAddr);
            SSGuiElement root = new();
            root.Read(memory, gui2Start);

            List<string> output = new();
            output.Add("// ===== GUI MemoryAddress Dump =====");

            string label = baseLabel switch
            {
                "guiStart" => "GUI_BASE",
                "gui3Start" => "GUI_BASE",  // Still GUI_BASE as that's the underlying static address
                _ => "GUI2_BASE"
            };

            List<int> basePath = baseLabel switch
            {
                "guiStart" => new List<int> { 0x38, 0x20 },
                "gui3Start" => new List<int> { 0x38, 0x4 },
                _ => new List<int> { 0x40, 0x8 }
            };

            Traverse(memory, root, label, basePath, output, 0);

            string file = $"VerifiedGuiPointers_{baseLabel}.cs";
            File.WriteAllLines(file, output);
            bot.Log($"[GUI Dump] Written to {file}");
        }

        public static void DumpGuiTreeAsMemoryAddresses3(BotInstance bot, string baseLabel = "guiStart3")
        {
            var memory = bot.memory;

            nint baseAddr = baseLabel switch
            {
                "gui2Start" => memory.gui2Start.finalAddress,
                "gui3Start" => memory.guiStart.finalAddress,
                _ => memory.gui3Start.finalAddress
            };

            nint gui3Start = memory.ReadAddress(baseAddr);
            SSGuiElement root = new();
            root.Read(memory, gui3Start);

            List<string> output = new();
            output.Add("// ===== GUI MemoryAddress Dump =====");

            string label = baseLabel switch
            {
                "gui2Start" => "GUI2_BASE",
                "gui3Start" => "GUI_BASE",  // Still GUI_BASE as that's the underlying static address
                _ => "GUI3_BASE"
            };

            List<int> basePath = baseLabel switch
            {
                "gui2Start" => new List<int> { 0x38, 0x24 },
                "guiStart" => new List<int> { 0x38, 0x20 },
                _ => new List<int> { 0x38, 0x4 }
            };

            Traverse(memory, root, label, basePath, output, 0);

            string file = $"VerifiedGuiPointers_{baseLabel}.cs";
            File.WriteAllLines(file, output);
            bot.Log($"[GUI Dump] Written to {file}");
        }

        private static void Traverse(Memory memory, SSGuiElement element, string baseLabel, List<int> path, List<string> output, int indent)
        {
            string name = element.dialogName ?? "";
            string text = element.text ?? "";

            if (string.IsNullOrWhiteSpace(name) && string.IsNullOrWhiteSpace(text)) return;

            string fieldName = FormatFieldName(name, text);
            string pathStr = string.Join(", ", path.Select(p => $"0x{p:X}"));

            // Type inference
            string typeComment = "";
            int? offset = null;

            bool isList = name.IndexOf("list", StringComparison.OrdinalIgnoreCase) >= 0;
            bool isToggle = name.IndexOf("toggle", StringComparison.OrdinalIgnoreCase) >= 0 || text == "-";
            bool isText = !string.IsNullOrWhiteSpace(text);

            if (isText)
            {
                offset = 0x9C;
                typeComment = "TEXT";
            }
            if (isToggle)
            {
                offset = 0x98;
                typeComment = "TOGGLE";
            }
            if (isList)
            {
                // No offset, just a list comment (you’ll read 0x894 manually)
                typeComment = "LIST @ 0x894";
            }

            string offsetStr = offset.HasValue ? $", 0x{offset:X}" : "";
            string comment = $"// {name} {(string.IsNullOrWhiteSpace(typeComment) ? "" : $"({typeComment})")}".Trim();

            string line = $"public MemoryAddress {fieldName} = new({baseLabel}, new List<int> {{ {pathStr} }}{offsetStr});";
            output.Add($"\n{comment}\n{line}");

            // Recurse
            element.GetChildren(memory);
            for (int i = 0; i < element.children.Count; i++)
            {
                var child = element.children[i];
                var newPath = new List<int>(path) { 0xC, i * 4 };
                Traverse(memory, child, baseLabel, newPath, output, indent + 1);
            }
        }

        private static string FormatFieldName(string name, string fallback)
        {
            string baseName = !string.IsNullOrWhiteSpace(name) ? name : fallback;
            if (string.IsNullOrWhiteSpace(baseName)) return "unnamedElement";

            baseName = new string(baseName.Where(char.IsLetterOrDigit).ToArray());
            if (string.IsNullOrEmpty(baseName)) return "unnamedElement";

            if (char.IsDigit(baseName[0])) baseName = "_" + baseName;
            return char.ToLowerInvariant(baseName[0]) + baseName.Substring(1);
        }


    }
 

}
