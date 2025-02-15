using System.Diagnostics;

namespace ssbot_6_cs {
    internal class GameChat {
        public struct ChatMessage {
            public string message;
            public string sender;
            public string tab;

            public ChatMessage(nint address, Memory memory) {
                try {
                    this.tab = memory.ReadString(address + Memory.Offsets.chat_tab);
                    if (this.tab == "Team") return;
                    
                    // Read chat tokens
                    nint addrstart = (nint)memory.Read<uint>(address + Memory.Offsets.chat_message);
                    nint addrend = (nint)memory.Read<uint>(address + Memory.Offsets.chat_message + 0x4);
                    nint current = addrstart;
                    while(current < addrend) {
                        var textToken = memory.ReadWString(current);
                        message += textToken;
                        current += 0x98;
                    }

                    // Extract sender name from buffer
                    if(tab != "Event") {
                        int start = this.message?.IndexOf("(") ?? 0;
                        if(start == 0) {
                            this.sender = "?";
                        } else {
                            int end = this.message.IndexOf(")");
                            if(start != -1 && end != -1 && end > start) {
                                this.sender = this.message.Substring(start + 1, end - start - 1);
                            } else {
                                this.sender = "";
                            }
                            // Remove sender from message
                            this.message = this.message.Substring(end + 1);
                        }
                    } else this.sender = "";
                } catch(Exception e) {
                    Program.LogError(e.Message);
                }
            }

            public override string ToString() {
                return $"[{tab}] ({sender}): {message}";
            }
        }
        public struct ChatTab {
            public nint id;
            public string name;
        }

        public BotInstance bot;
        public List<ChatTab> chatTabs = new();
        public System.Action<ChatMessage>? onNewChatMessage;
        public Memory memory;
        public List<ChatMessage> newMessages = new();
        public int totalMessages { get; private set; }

        public void Initialize(BotInstance bot) {
            this.bot = bot;
            this.memory = bot.memory;
            UpdateChatTabs();
            Update(true);
        }

        private object updateLock = new();
        public void Update(bool discard = false) {
            lock(updateLock) {
                this.newMessages.Clear();
                nint start = (nint)memory.Read<uint>(memory.chatMessageListBegin.finalAddress);
                nint end = (nint)memory.Read<uint>(memory.chatMessageListEnd.finalAddress);
                start += (this.totalMessages * Memory.Offsets.chat_messageSize);

                int totalToRead = (int)((end - start) / Memory.Offsets.chat_messageSize);
                if(totalToRead > 1e6) {
                    Program.Log("Too many messages to read: " + totalToRead.ToString());
                    return;
                }
                if(totalToRead > 0) {
                    // For loop, read each message
                    for(int i = 0; i < totalToRead; i++) {
                        ChatMessage message = new ChatMessage(start + (i * Memory.Offsets.chat_messageSize), memory);
                        if(message.message == null) continue;
                        this.newMessages.Add(message);
                        // Call callbacks
                        if(!discard) {
                            try {
                                onNewChatMessage?.Invoke(message);
                            }catch(System.Exception e) {
                                Program.LogException(e);
                            }
                        }
                    }
                    this.totalMessages += totalToRead;
                }
            }
        }
        public void Invalidate() {
            totalMessages = 0;
            newMessages.Clear();
            UpdateChatTabs();
        }
        public void UpdateChatTabs() {
            chatTabs.Clear();
            var addr = memory.chatTabs + 0x254;

            var list = memory.ReadList2(addr);
            foreach(var item in list) {
                var newTab = new ChatTab();
                newTab.name = memory.ReadStrangeWString(item + 0x8);
                newTab.id = memory.ReadAddress(item + 0xC);
                chatTabs.Add(newTab);
            }
        }

        // Sending messages
        public void SetTargetTab(string name) {
            var targetTab = chatTabs.Find(tab => tab.name == name);
            if(targetTab.id == 0) targetTab = chatTabs.Find(tab => tab.name == "Event");
            memory.Write<uint>((uint)targetTab.id, memory.chatTabs + 0x29C);
        }
        public void SetChatInput(string text) {
            SetTargetTab("Event");
            var chatInputLength = memory.Read<int>(memory.chatInput + 0xA0);
            if(chatInputLength < text.Length) {
                // Open input
                long timer = Program.time + 10000;
                while(!IsChatOpen() && Program.time < timer) {
                    OpenInput();
                    Thread.Sleep(50);
                }
                if(!IsChatOpen()) {
                    bot.LogError("Failed to open chat input");
                    return;
                }
                //// Hold W until length is correct
                //timer = Program.time + 5000;
                //while(chatInputLength < text.Length && Program.time < timer) {
                //    bot.SendKey((char)0x57);
                //    chatInputLength = memory.Read<int>(memory.chatInput + 0xA0);
                //    bot.SendKey((char)0x56);
                //    Thread.Sleep(500);
                //}
                //if(chatInputLength < text.Length) {
                //    bot.LogError("Failed to prepare chat input");
                //    return;
                //}
            }

            memory.WriteWString(text, memory.chatInput + 0x9C);
        }
        public bool IsChatOpen() {
            return memory.Read<bool>(memory.chatInput + 0x98);
        }

        public void OpenInput() {
            if(IsChatOpen()) return;
            bot.SendKey((char)0x0D);
        }
        public void CloseInput() {
            if(!IsChatOpen()) return;
            memory.WriteWString("\0", memory.chatInput + 0x9C);
            bot.SendKey((char)0x0D);
        }

        public bool isTyping { get; private set; }
        public async void SendMessage(string tab, string msg) {
            if(isTyping) return;
            isTyping = true;
            UpdateChatTabs();
            // Open chat
            var timer = Program.time + 10000;
            while(!IsChatOpen() && Program.time < timer) {
                OpenInput();
                await Task.Delay(50);
            }
            await Task.Delay(50);
            SetChatInput(msg);
            SetTargetTab(tab);
            // Close chat
            timer = Program.time + 10000;
            await Task.Delay(50);
            while(IsChatOpen() && Program.time < timer) {
                bot.SendKey((char)0x0D);
                await Task.Delay(50);
            }

            isTyping = false;
        }

        public void ReReadForDebug() {
            Invalidate();
            Update(false);
        }
    }
}
