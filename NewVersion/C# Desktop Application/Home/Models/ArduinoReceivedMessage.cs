using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Home.Models
{
    public class ArduinoReceivedMessage
    {
        public List<float> Current { get; set; }
        public int HouseTemp { get; set; }
        public int HeaterTemp { get; set; }
        public int WaterLevel { get; set; }
        public int ElecState { get; set; }
        //public int Voltage { get; set; }
       /* public int Power { get; set; }
        public float TotalAmp { get; set; }
        public int Energy { get; set; }*/
    }
}
