namespace Home.Models
{
    public class MobileApplianceModel
    {
        public int id { get; set; }
        public string name { get; set; }
        public bool state { get; set; }
        public double current { get; set; }
        public Alarm alarm { get; set; }
        public Timer timer { get; set; }
    }
}