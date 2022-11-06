using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Home
{
    public class Config
    {
        public float SolarCurrentLimit { get; set; }
        public float MotorCurrentLimit { get; set; }
        public float EdlCurrentLimit { get; set; }
        public int HeaterTempLimit { get; set; }
    }
}
