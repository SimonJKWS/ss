using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace ssbot_6_cs {
    internal class SSGuiElement {
        public nint address;
        public bool enabled;
        public Vector2 position;
        public string text;
        public string dialogName;
        public List<nint> controlsOwned;
        public List<SSGuiElement> children = new();
        public nint owner;
        public string name => dialogName;
        public string type => GetType().Name;
        public Vector2 size => new Vector2(120, 20); // Set real size if available
        public bool visible => enabled; // Adjust if needed

        private static long guiScanCooldown;

        // 0xC - controls under this?
        // 0x24 - controls that owns this?
        // 0x614 - ?
        // 89C - table?

        public void Toggle(Memory memory, bool state) {
            memory.Write(state, address + 0x98);
        }

        public virtual void Read(Memory memory, nint address) {
            this.address = address;
            controlsOwned = memory.ReadVector(address + 0xC);
            owner = memory.ReadAddress(address + 0x24);
            position = memory.ReadGUIPos(address + 0x38);
            enabled = memory.Read<bool>(address + 0x98);
            text = memory.ReadWString(address + 0x9C);
            dialogName = memory.ReadControlName(address + 0x494);
        }

        public void Refresh(Memory memory) {
            Read(memory, this.address);
        }

        public void GetChildren(Memory memory) {
            children.Clear();
            foreach(var item in controlsOwned) {
                SSGuiElement child = new();
                child.Read(memory, item);
                children.Add(child);
            }
        }

        public void MapBelow(Memory memory, int depth, string str, ref string dumpStr) {
            if(depth == 0) return;
            GetChildren(memory);
            int a = 0;
            foreach(var item in children) {
                var thisStr = str + ", 0xC, 0x" + (a * 4).ToString("X");
                item.MapBelow(memory, depth - 1, thisStr, ref dumpStr);
                dumpStr += thisStr + " = " + item.address.ToString("X") + ", " + item.dialogName + " / " + item.text + "\r\n";
                a++;
            }
        }

        public SSGuiElement FindChildByName(Memory memory, string dialogName, int depth) {
            if(depth == 0) return null;
            GetChildren(memory);
            foreach(var item in children) {
                if(item.dialogName == dialogName) return item;
                var found = item.FindChildByName(memory, dialogName, depth - 1);
                if(found != null) return found;
            }
            return null;
        }
        public SSGuiElement FindChildByText(Memory memory, string text, int depth, bool ignoreSafety = false) {
            if(!ignoreSafety && Program.time < guiScanCooldown) return null;
            guiScanCooldown = Program.time + 3000;
            if(depth == 0) return null;
            GetChildren(memory);
            foreach(var item in children) {
                if(item.text == text) return item;
                var found = item.FindChildByText(memory, text, depth - 1);
                if(found != null) return found;
            }
            return null;
        }

        public static SSGuiElement FindByName(Memory memory, string dialogName, int depth, bool ignoreSafety = false) {
            if(!ignoreSafety && Program.time < guiScanCooldown) return null;
            guiScanCooldown = Program.time + 3000;
            var start = memory.ReadAddress(memory.guiStart.finalAddress);
            SSGuiElement b = new();
            b.Read(memory, start);

            return b.FindChildByName(memory, dialogName, depth);
        }
        public static SSGuiElement FindByText(Memory memory, string text, int depth) {
            if(Program.time < guiScanCooldown) return null;
            guiScanCooldown = Program.time + 3000;
            var start = memory.ReadAddress(memory.guiStart.finalAddress);
            SSGuiElement b = new();
            b.Read(memory, start);

            return b.FindChildByText(memory, text, depth);
        }

        public static SSGuiElement GetFirstWindow(Memory memory) {
            var start = memory.ReadAddress(memory.guiStart.finalAddress);
            SSGuiElement a = new();
            a.Read(memory, start);
            return a;
        }

        public static async void Click(SSGuiElement element, BotInstance bot) {
            await bot.LeftClick(element.position + new Vector2(10, 10));
        }
    }
}
