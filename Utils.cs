using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ssbot_6_cs {
    internal static class Utils {
        public static string GenerateTradeImport(long sellprice, long buyprice, long maxbuy, long maxsell, long maxmake, string name) {
            return sellprice + " | " + buyprice + " | " + maxbuy + " | " + maxsell + " | " + maxmake + " | " + name;
        }
    }
}
