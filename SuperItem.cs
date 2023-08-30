using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ssbot_6_cs {
    internal class SuperItem {
        public string itemName = "";
        public delegate bool SuperItemConditionCallback(BotInstance forBot);
        public SuperItemConditionCallback? useConditions;
    }

}
