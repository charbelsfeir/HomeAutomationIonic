using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Home
{
    public class Alarm
    {
        public bool status { get; set; }
        public DateTime starttime { get; set; }
        public DateTime endtime { get; set; }
        public bool startstatus { get; set; }
        public bool endstatus { get; set; }
    }
}
