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

        internal static void DumpGuiTreeToFile(Memory memory, string filePath = "gui_dump.txt")
        {
            var guiList = DumpGuiTree(memory);
            using StreamWriter writer = new StreamWriter(filePath, false);
            foreach (var (name, text) in guiList)
                writer.WriteLine($"[{name}] {text}");
        }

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

        public static void DumpRawMemory(Memory mem, nint address, int bytes = 128)
        {
            var raw = mem.ReadBytes(address, bytes);
            Program.Log("-- Raw Memory Dump --");
            for (int i = 0; i < raw.Length; i += 4)
            {
                if (i + 4 <= raw.Length)
                {
                    uint val = BitConverter.ToUInt32(raw, i);
                    Program.Log($"0x{address + i:X}: 0x{val:X8}");
                }
            }
        }
        public static void DumpGuiElementTreeVerbose(Memory memory, string rootName = "shipsDialog", int maxDepth = 10)
        {
            var root = SSGuiElement.FindByName(memory, rootName, maxDepth, true);
            if (root == null)
            {
                Program.Log($"[GUI Debug] Could not find root '{rootName}'");
                return;
            }

            root.GetChildren(memory);
            var lines = new List<string>();
            lines.Add($"===== FULL GUI TREE DUMP: '{rootName}' =====");
            DumpGuiElementRecursive(memory, root, lines, 0);

            string logsDir = Path.Combine(AppContext.BaseDirectory, "logs");
            Directory.CreateDirectory(logsDir);
            string path = Path.Combine(logsDir, $"gui_full_tree_{DateTime.Now:yyyyMMdd_HHmmss}.txt");

            File.WriteAllLines(path, lines);
            Program.Log($"[GUI Debug] Dumped deep GUI tree to {path}");
        }

        private static void DumpGuiElementRecursive(Memory memory, SSGuiElement element, List<string> output, int depth)
        {
            if (depth > 20) return; // prevent infinite loop

            string indent = new string(' ', depth * 2);
            string highlight = !string.IsNullOrWhiteSpace(element.text) ? " 🟨" : "";

            output.Add($"{indent}- Name: '{element.name}' | Type: {element.type} | Pos: {element.position} | Size: {element.size} | Visible: {element.visible} | Enabled: {element.enabled} | Text: '{element.text}'{highlight}");

            try
            {
                element.GetChildren(memory);
                foreach (var child in element.children)
                {
                    DumpGuiElementRecursive(memory, child, output, depth + 1);
                }
            }
            catch (Exception e)
            {
                output.Add($"{indent}  [EXCEPTION] {e.Message}");
            }
        }
    }

    internal static class GUIInspector
    {
        internal static void Inspect(string elementName, Memory mem)
        {
            var root = SSGuiElement.GetFirstWindow(mem);
            root.GetChildren(mem);

            var el = SSGuiElement.FindByName(mem, elementName, 6, true);
            if (el == null)
            {
                Program.LogError($"[GUIInspector] Element '{elementName}' not found.");
                return;
            }

            el.Read(mem, el.address);
            el.GetChildren(mem);

            Program.Log($"===== GUI Inspection: {el.name} =====");
            Program.Log($"Type: {el.type}, Pos: {el.position}, Size: {el.size}, Visible: {el.visible}, Enabled: {el.enabled}");
            Program.Log($"Text: '{el.text}'");

            BotDebugTools.DumpRawMemory(mem, el.address, 128);
            LogAllText(el, mem);

            if (el.children.Count > 0)
            {
                Program.Log($"Children ({el.children.Count}):");
                foreach (var child in el.children)
                {
                    Program.Log($" - {child.name} (Type: {child.type}, Text: '{child.text}')");
                }

                if (el.children.Count >= 5 && el.children.All(c => c.size.y == el.children[0].size.y))
                {
                    Program.Log("[GUIInspector] This looks like a list container.");
                }
            }

            TryDumpGuiList(mem, el);
        }

        internal static void LogAllText(SSGuiElement el, Memory mem, string indent = "")
        {
            if (!string.IsNullOrWhiteSpace(el.text))
                Program.Log($"{indent}Text: '{el.text}'");

            el.GetChildren(mem);
            foreach (var child in el.children)
                LogAllText(child, mem, indent + "  ");
        }

        internal static void TryDumpGuiList(Memory mem, SSGuiElement el)
        {
            Program.Log($"[ListProbe] Probing {el.name} at {el.address:X}");

            var commonOffsets = new[] { 0x894, 0x88C, 0x8A0, 0x80C, 0x7F4 };

            foreach (var offset in commonOffsets)
            {
                try
                {
                    var listPtr = (nint)mem.Read<uint>(el.address + offset);
                    var entries = mem.ReadList(listPtr);

                    if (entries.Count == 0) continue;

                    Program.Log($"[ListProbe] Offset 0x{offset:X} yielded {entries.Count} entries");

                    foreach (var ptr in entries.Take(10)) // preview only
                    {
                        var guiEl = new SSGuiElement();
                        guiEl.Read(mem, ptr);
                        guiEl.GetChildren(mem);

                        foreach (var child in guiEl.children)
                        {
                            if (!string.IsNullOrWhiteSpace(child.text))
                                Program.Log($"[ListRow] Child Text: {child.text}");
                        }
                    }
                }
                catch (Exception ex)
                {
                    Program.Log($"[ListProbe] Offset 0x{offset:X} failed: {ex.Message}");
                }
            }
        }
    }

    public static class Prompt
    {
        public static string ShowDialog(string text, string caption)
        {
            Form prompt = new Form()
            {
                Width = 400,
                Height = 150,
                Text = caption,
                StartPosition = FormStartPosition.CenterScreen
            };
            Label textLabel = new Label() { Left = 20, Top = 20, Text = text, Width = 340 };
            TextBox inputBox = new TextBox() { Left = 20, Top = 50, Width = 340 };
            Button confirmation = new Button() { Text = "OK", Left = 280, Width = 80, Top = 80, DialogResult = DialogResult.OK };
            prompt.Controls.Add(inputBox);
            prompt.Controls.Add(confirmation);
            prompt.Controls.Add(textLabel);
            prompt.AcceptButton = confirmation;

            return prompt.ShowDialog() == DialogResult.OK ? inputBox.Text : string.Empty;
        }
    }


}
