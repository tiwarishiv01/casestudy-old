namespace HotelSysAPI.src.Configurations
{
    public class MailSettings
    {
        public required string SmtpServer { get; set; }
        public int SmtpPort { get; set; }
        public required string SenderName { get; set; }
        public required string SenderEmail { get; set; }
        public required string Password { get; set; }
    }
}