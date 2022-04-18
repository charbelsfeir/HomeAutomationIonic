using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Home
{
    public class DailyCheckups
    {
        public DateTime dateTime { get; set; }
        //public float deviceamper { get; set; }
        public List<deviceamper> deviceampers { get; set; }
        [JsonIgnore]
        public List<HourlyGraph> hourlyGraphs { get; set; }
        //public object this[string propertyName]
        //{
        //    get { return this.GetType().GetProperty(propertyName).GetValue(this, null); }
        //    set { this.GetType().GetProperty(propertyName).SetValue(this, value, null); }
        //}
    }
}
