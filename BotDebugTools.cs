using System;
using System.Collections.Generic;
using System.IO;
using ssbot_6_cs;

namespace ssbot_6_cs
{
    internal static class BotDebugTools
    {
        /// <summary>
        /// Recursively collects all dialogName + text entries in the GUI.
        /// </summary>
        internal static List<(string DialogName, string Text)> DumpGuiTree(Memory memory)
        {
            List<(string, string)> guiList = new();
            var root = SSGuiElement.GetFirstWindow(memory);
            DumpGuiChildrenRecursive(root, memory, 0, guiList);
            return guiList;
        }

        private static void DumpGuiChildrenRecursive(SSGuiElement parent, Memory memory, int depth, List<(string, string)> list)
        {
            parent.GetChildren(memory);
            foreach (var child in parent.children)
            {
                list.Add((child.dialogName, child.text));
                DumpGuiChildrenRecursive(child, memory, depth + 1, list);
            }
        }

        /// <summary>
        /// Writes the GUI tree dump to a file.
        /// </summary>
        internal static void DumpGuiTreeToFile(Memory memory, string filePath = "gui_dump.txt")
        {
            var guiList = DumpGuiTree(memory);
            using StreamWriter writer = new StreamWriter(filePath, false);

            foreach (var (name, text) in guiList)
            {
                writer.WriteLine($"[{name}] {text}");
            }
        }

        /// <summary>
        /// Uses the existing MapBelow-style method to dump GUI layout (same logic as BotWindow's context menu).
        /// </summary>
        internal static void DumpFullGuiMap(Memory memory, string filePath = "gui_map.txt")
        {
            string dumpStr = "";

            var start = memory.Read<int>(memory.guiStart.finalAddress);
            SSGuiElement a = new();
            a.Read(memory, start);
            a.MapBelow(memory, 4, "0x38, 0x20", ref dumpStr);

            dumpStr += "===== GUI2\r\n";

            start = memory.Read<int>(memory.gui2Start.finalAddress);
            SSGuiElement b = new();
            b.Read(memory, start);
            b.MapBelow(memory, 4, "0x40, 0x8", ref dumpStr);

            nint addr = (nint)memory.Read<uint>(memory.characterSelectionWindow);
            SSGuiElement c = new();
            c.Read(memory, addr);
            c.MapBelow(memory, 3, "?", ref dumpStr);

            File.WriteAllText(filePath, dumpStr);
        }

        /// <summary>
        /// Dumps a clearly formatted, indented GUI tree to a file for easier parent-child inspection.
        /// </summary>
        internal static void DumpFormattedGuiTree(Memory memory, string filePath = "gui_tree_formatted.txt")
        {
            var start = memory.Read<int>(memory.guiStart.finalAddress);
            SSGuiElement root = new();
            root.Read(memory, start);

            var output = new List<string>();
            DumpGuiElementRecursive(root, memory, output, "", true);

            File.WriteAllLines(filePath, output);
        }

        private static void DumpGuiElementRecursive(SSGuiElement element, Memory memory, List<string> output, string indent, bool last)
        {
            element.GetChildren(memory);

            string connector = last ? "└─ " : "├─ ";
            string label = $"[{element.dialogName}]";
            if (!string.IsNullOrEmpty(element.text))
                label += $" \"{element.text}\"";

            if (element.children.Count > 0)
                label = $">>> {label} <<<";

            output.Add(indent + connector + label);

            for (int i = 0; i < element.children.Count; i++)
            {
                var child = element.children[i];
                bool isLast = i == element.children.Count - 1;
                DumpGuiElementRecursive(child, memory, output, indent + (last ? "   " : "│  "), isLast);
            }
        }
    }
}
