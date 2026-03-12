namespace IndoorFarmingBackend.Services
{
    public interface IMailService
    {
        void SendOtpEmail(string toEmail, string otp);
        void SendInvoiceEmail(string toEmail, string userName, string invoiceNumber, double amount, string itemDetails);
        void SendSubscriptionConfirmationEmail(string toEmail, string userName, string planName, double amount);
    }

    public class MailService : IMailService
    {
        private readonly ILogger<MailService> _logger;
        private readonly IConfiguration _configuration;

        public MailService(ILogger<MailService> logger, IConfiguration configuration)
        {
            _logger = logger;
            _configuration = configuration;
        }

        private void SendEmail(string toEmail, string subject, string body)
        {
            try
            {
                var emailSettings = _configuration.GetSection("EmailSettings");
                var smtpClient = new System.Net.Mail.SmtpClient(emailSettings["SmtpServer"])
                {
                    Port = int.Parse(emailSettings["Port"]!),
                    Credentials = new System.Net.NetworkCredential(emailSettings["Username"], emailSettings["Password"]),
                    EnableSsl = true,
                };

                var mailMessage = new System.Net.Mail.MailMessage
                {
                    From = new System.Net.Mail.MailAddress(emailSettings["SenderEmail"]!, emailSettings["SenderName"]),
                    Subject = subject,
                    Body = body,
                    IsBodyHtml = true,
                };

                mailMessage.To.Add(toEmail);

                smtpClient.Send(mailMessage);
                _logger.LogInformation($"[MAIL] Email sent to {toEmail}: {subject}");
            }
            catch (Exception ex)
            {
                _logger.LogError($"[MAIL] Error sending email to {toEmail}: {ex.Message}");
            }
        }

        public void SendOtpEmail(string toEmail, string otp)
        {
            string subject = "Your OTP Verification Code";
            string body = $"<h3>Your OTP for Indoor Farming App is: <b>{otp}</b></h3><p>This code expires in 5 minutes.</p>";
            SendEmail(toEmail, subject, body);
        }

        public void SendInvoiceEmail(string toEmail, string userName, string invoiceNumber, double amount, string itemDetails)
        {
            string subject = $"Invoice #{invoiceNumber} - Payment Successful";
            string body = $"Dear {userName},<br><br>Thank you for your purchase.<br>Invoice: {invoiceNumber}<br>Total Amount: ₹{amount}<br>Items: {itemDetails}<br><br>Regards,<br>Indoor Farming Team";
            SendEmail(toEmail, subject, body);
        }

        public void SendSubscriptionConfirmationEmail(string toEmail, string userName, string planName, double amount)
        {
            string subject = "Subscription Confirmed";
            string body = $"Dear {userName},<br><br>Your subscription to the <b>{planName}</b> plan has been confirmed.<br>Amount Paid: ₹{amount}<br><br>Thank you!";
            SendEmail(toEmail, subject, body);
        }
    }
}
