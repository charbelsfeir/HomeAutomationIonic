using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Home.Models
{
    public class ReceivedNanoArduinoMessage
    {
        public float voltage { get; set; }
        public float current { get; set; }
        public float power { get; set; }
        public float energy { get; set; }
    }
}
