using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Home.Inverter
{
    public class SaveInvInfo
    {
        public int MaxCurrent { get; set; }
        public int ChargeSourcePriority { get; set; }

        public List<PowerPeakLogs> PowerPeakLogs { get; set; }
    }
}
