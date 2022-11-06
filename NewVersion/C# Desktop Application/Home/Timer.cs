using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Threading;
using System.Diagnostics;
using System.Timers;

namespace Home
{
    public class Timer
    {
          

        public bool status { get; set; }
        public string timeMode { get; set; }
        public int time { get; set; }
        public bool onoff { get; set; }
        public DateTime starttime { get; set; }
        public DateTime endtime { get; set; }
    }
    
}
