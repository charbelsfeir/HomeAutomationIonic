namespace Home.Models
{
    public class NotificationModel
    {
        public string title { get; set; }
        public string content { get; set; }
        public int alertLevel { get; set; }
        public long dateTime { get; set; }
    }
}