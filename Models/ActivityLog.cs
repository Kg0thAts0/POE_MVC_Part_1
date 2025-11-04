namespace POE_MVC_Part_1.Models
{
    public class ActivityLog
    {
        public int LogID { get; set; }
        public string UserRole { get; set; }
        public string ActionPerformed { get; set; }
        public DateTime Timestamp { get; set; }
    }
}
