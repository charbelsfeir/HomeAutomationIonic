using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Home
{
    public class Alarm
    {
        public int AlarmID { get; set; }
        public bool status { get; set; }
        public DateTime starttime { get; set; }
        public DateTime endtime { get; set; }
        public bool startstatus { get; set; }
        public bool endstatus { get; set; }
        public int elecstate_first { get; set; }
        public int elecstate_second { get; set; }
        public int elecstate_third { get; set; }
        [JsonIgnore]
        public bool NextStepAlarmList { get; set; }

    }
}
