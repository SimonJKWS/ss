using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ssbot_6_cs {
    internal class SSGuiElement {
        public nint address;
        public Vector2 position;
        public string text;
        public string dialogName;
        public List<nint> controlsOwned;
        public List<SSGuiElement> children = new();
        public nint owner;

        // 0xC - controls under this?
        // 0x24 - controls that owns this?
        // 0x614 - ?


        public virtual void Read(Memory memory, nint address) {
            this.address = address;
            controlsOwned = memory.ReadVector(address + 0xC);
            owner = memory.Read<int>(address + 0x24);
            position = memory.ReadGUIPos(address + 0x38);
            text = memory.ReadWString(address + 0x9C);
            dialogName = memory.ReadWString(address + 0x494);
        }

        public void GetChildren(Memory memory) {
            children.Clear();
            foreach(var item in controlsOwned) {
                SSGuiElement child = new();
                child.Read(memory, item);
                children.Add(child);
            }
        }

        public void MapBelow(Memory memory, int depth) {
            if(depth == 0) return;
            GetChildren(memory);
            foreach(var item in children) {
                item.MapBelow(memory, depth - 1);
            }

            void ChildrenToString(SSGuiElement element, ref string str, int depth) {
                if(element.children.Count == 0) return;
                int a = 0;
                foreach(var item in element.children) {
                    for(int i = 0; i < depth; i++) {
                        str += "-";
                    }
                    str += (a*4).ToString("X") + ", " + item.address.ToString("X") + ", " + item.dialogName + "\r\n";
                    ChildrenToString(item, ref str, depth + 1);
                    a++;
                }
            }
            string str = "";
            ChildrenToString(this, ref str, 0);
            // Dump to file
            System.IO.File.WriteAllText("dump.txt", str);
        }
    }
}
