namespace ssbot_6_cs {
    internal class GameChat {
        public struct ChatMessage {
            public string message;
            public string sender;
            public string tab;

            public ChatMessage(nint address, Memory memory) {
                try {
                    this.tab = memory.ReadString(address + Memory.Offsets.chat_tab);
                    // Read chat tokens
                    nint addrstart = (nint)memory.Read<uint>(address + Memory.Offsets.chat_message);
                    nint addrend = (nint)memory.Read<uint>(address + Memory.Offsets.chat_message + 0x4);
                    nint current = addrstart;
                    while(current < addrend) {
                        var textToken = memory.ReadWString(current);
                        message += textToken;
                        current += 0x70;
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

        public System.Action<ChatMessage>? onNewChatMessage;
        public Memory memory;
        public List<ChatMessage> newMessages = new();
        public int totalMessages { get; private set; }

        public void Initialize(Memory memory) {
            this.memory = memory;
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
        }

        public void ReReadForDebug() {
            Invalidate();
            Update(false);
        }
    }
}
