using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using ssbot_6_cs;

namespace ssbot_6_cs
{
    internal static class BotDebugTools
    {
        /// <summary>
        /// Dumps the GUI tree to a list of tuples containing dialog names and text.
        /// </summary>
        /// <param name="memory">The memory instance to read from.</param>
        /// <returns>A list of tuples containing dialog names and text.</returns>

        /// <summary>
        /// Recursively dumps the children of a GUI element.
        /// </summary>
        /// <param name="parent">The parent GUI element.</param>
        /// <param name="memory">The memory instance to read from.</param>
        /// <param name="depth">The current depth of recursion.</param>
        /// <param name="list">The list to store the dumped elements.</param>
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
        /// Dumps the GUI tree to a file.
        /// </summary>
        /// <param name="memory">The memory instance to read from.</param>
        /// <param name="filePath">The file path to write to.</param>

        /// <summary>
        /// Dumps the full GUI map to a file.
        /// </summary>
        /// <param name="memory">The memory instance to read from.</param>
        /// <param name="filePath">The file path to write to.</param>

        /// <summary>
        /// Dumps the formatted GUI tree to a file.
        /// </summary>
        /// <param name="memory">The memory instance to read from.</param>
        /// <param name="filePath">The file path to write to.</param>
        internal static void DumpFormattedGuiTree(Memory memory, string filePath = "gui_tree_formatted.txt")
        {
            var start = memory.Read<int>(memory.guiStart.finalAddress);
            SSGuiElement root = new();
            root.Read(memory, start);

            var output = new List<string>();
            DumpGuiElementRecursive(root, memory, output, "", true);

            File.WriteAllLines(filePath, output);
        }

        /// <summary>
        /// Recursively dumps a GUI element and its children.
        /// </summary>
        /// <param name="element">The GUI element to dump.</param>
        /// <param name="memory">The memory instance to read from.</param>
        /// <param name="output">The list to store the dumped elements.</param>
        /// <param name="indent">The current indentation level.</param>
        /// <param name="last">Indicates if the element is the last child.</param>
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

        /// <summary>
        /// Dumps raw memory to the log.
        /// </summary>
        /// <param name="mem">The memory instance to read from.</param>
        /// <param name="address">The address to read from.</param>
        /// <param name="bytes">The number of bytes to read.</param>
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

        /// <summary>
        /// Dumps the verbose GUI element tree to a file.
        /// </summary>
        /// <param name="memory">The memory instance to read from.</param>
        /// <param name="rootName">The root element name.</param>
        /// <param name="maxDepth">The maximum depth of recursion.</param>
        public static void DumpGuiElementTreeVerbose(Memory memory, string rootName = "shipsDialog", int maxDepth = 10)
        {
            var root = SSGuiElement.FindByName(memory, rootName, maxDepth, true);
            if (root == null)
            {
                Program.Log($"[GUI Debug] Could not find root '{rootName}'");
                return;
            }

            root.GetChildren(memory);
            var lines = new List<string>
                {
                    $"===== FULL GUI TREE DUMP: '{rootName}' ====="
                };
            DumpGuiElementRecursive(memory, root, lines, 0);

            string logsDir = Path.Combine(AppContext.BaseDirectory, "logs");
            Directory.CreateDirectory(logsDir);
            string path = Path.Combine(logsDir, $"gui_full_tree_{DateTime.Now:yyyyMMdd_HHmmss}.txt");

            File.WriteAllLines(path, lines);
            Program.Log($"[GUI Debug] Dumped deep GUI tree to {path}");
        }

        /// <summary>
        /// Recursively dumps a GUI element and its children.
        /// </summary>
        /// <param name="memory">The memory instance to read from.</param>
        /// <param name="element">The GUI element to dump.</param>
        /// <param name="output">The list to store the dumped elements.</param>
        /// <param name="depth">The current depth of recursion.</param>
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
        /// <summary>
        /// Inspects a GUI element by name.
        /// </summary>
        /// <param name="elementName">The name of the element to inspect.</param>
        /// <param name="mem">The memory instance to read from.</param>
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
            Program.Log($"Address is: {el.address:X}"); // ✅ Log the base address of the element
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

            // ✅ FIX: Create output StringBuilder and log its results
            var output = new StringBuilder();
            TryDumpGuiList(mem, el, output);
            Program.Log(output.ToString()); // Log the output
        }

        /// <summary>
        /// Logs all text of a GUI element and its children.
        /// </summary>
        /// <param name="el">The GUI element to log.</param>
        /// <param name="mem">The memory instance to read from.</param>
        /// <param name="indent">The current indentation level.</param>
        internal static void LogAllText(SSGuiElement el, Memory mem, string indent = "")
        {
            if (!string.IsNullOrWhiteSpace(el.text))
                Program.Log($"{indent}Text: '{el.text}'");

            el.GetChildren(mem);
            foreach (var child in el.children)
                LogAllText(child, mem, indent + "  ");
        }

        /// <summary>
        /// Tries to dump a GUI list.
        /// </summary>
        /// <param name="mem">The memory instance to read from.</param>
        /// <param name="el">The GUI element to dump.</param>
        /// <param name="output">Output string builder.</param>
        /// <summary>
        /// Tries to dump a GUI list, similar to how weapons are read.
        /// </summary>
        /// <param name="mem">The memory instance.</param>
        /// <param name="el">The GUI element being inspected.</param>
        /// <param name="output">String builder for output.</param>
        internal static void TryDumpGuiList(Memory mem, SSGuiElement el, StringBuilder output)
        {
            nint listAddress = (nint)mem.Read<uint>(el.address + 0x894);
            if (listAddress == 0)
            {
                output.AppendLine("  No valid list found at 0x894.");
                return;
            }

            var entries = mem.ReadList(listAddress);
            if (entries.Count == 0)
            {
                output.AppendLine("  List is empty.");
                return;
            }

            output.AppendLine($"  List at 0x894 ({entries.Count} items):");

            foreach (var entry in entries)
            {
                if (entry == 0) continue;

                // Extract known values based on identified offsets
                string name = mem.ReadWString(entry + 0x40) ?? "[UNKNOWN]";
                string alias = mem.ReadWString(entry + 0x80) ?? "[UNKNOWN]";
                string techLevel = mem.ReadWString(entry + 0xC0) ?? "[UNKNOWN]";
                string engine = mem.ReadWString(entry + 0x100) ?? "[UNKNOWN]";

                output.AppendLine($"    - Address: {entry:X}");
                output.AppendLine($"      - Ship Name: {name}");
                output.AppendLine($"      - Alias: {alias}");
                output.AppendLine($"      - Tech Level: {techLevel}");
                output.AppendLine($"      - Engine: {engine}");

                // Search for additional unknown values
                for (int offset = 0x140; offset <= 0x200; offset += 4)
                {
                    try
                    {
                        string possibleText = mem.ReadWString(entry + offset);
                        if (!string.IsNullOrWhiteSpace(possibleText) && possibleText.All(c => c >= 32 && c <= 126)) // Only printable ASCII
                        {
                            output.AppendLine($"      - Extra Info (Offset 0x{offset:X}): {possibleText}");
                        }
                    }
                    catch (Exception ex)
                    {
                        output.AppendLine($"      - [Error at offset 0x{offset:X}: {ex.Message}]");
                    }
                }

                output.AppendLine(); // Add spacing between entries
            }
        }
    }

    public static class Prompt
    {
        /// <summary>
        /// Shows a dialog with a text input.
        /// </summary>
        /// <param name="text">The text to display in the dialog.</param>
        /// <param name="caption">The caption of the dialog.</param>
        /// <returns>The text entered by the user.</returns>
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