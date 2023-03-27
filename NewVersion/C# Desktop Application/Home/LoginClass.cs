using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Home
{
    public class LoginClass
    {
       public string username { get; set; }
        public string password { get; set; }
        public bool Onstartup { get; set; }
        [JsonIgnore]
        public bool islogged { get; set; }
        
        [JsonIgnore]
        public bool isExited { get; set; }
        public DateTime shutdown_datetime { get; set; }
        public bool disable_shutdown { get; set; }
    }
}
