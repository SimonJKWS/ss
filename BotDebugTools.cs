using System;
using System.Collections.Generic;
using System.IO;
using ssbot_6_cs;

namespace ssbot_6_cs
{
    public static class BotDebugTools
    {
        /// <summary>
        /// Dumps all GUI elements starting from the root window into a flat list.
        /// </summary>
        public static List<(string DialogName, string Text)> DumpGuiTree(Memory memory)
        {
            List<(string, string)> guiList = new();
            var root = SSGuiElement.GetFirstWindow(memory);
            DumpGuiChildrenRecursive(root, memory, 0, guiList);
            return guiList;
        }

        /// <summary>
        /// Recursively traverses GUI children, populating the list with dialog names and text.
        /// </summary>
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
        /// Logs GUI tree to a file for easier offline inspection.
        /// </summary>
        public static void DumpGuiTreeToFile(Memory memory, string filePath = "gui_dump.txt")
        {
            var guiList = DumpGuiTree(memory);
            using StreamWriter writer = new StreamWriter(filePath, false);

            foreach (var (name, text) in guiList)
            {
                writer.WriteLine($"[{name}] {text}");
            }
        }
    }
}
