using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Home
{
    public class deviceamper
    {

        public DateTime deviceDateTime { get; set; }
        public string DINFO_Name { get; set; }
        public float deviceAmper { get; set; }
        [JsonIgnore]
        public List<HourlyGraph> hourlyGraphs { get; set; }
    }
}
