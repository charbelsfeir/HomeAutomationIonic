using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Home
{
    public class HourlyGraph
    {
        public string HINFO_Name { get; set; }
        public DateTime HdeviceDateTime { get; set; }
        public float HdeviceAmper { get; set; }
        [JsonIgnore]
        public List<DailyGraph> dailyGraphs { get; set; }
    }
}
