using System.Net;
using System.Net.Mail;

namespace Demo.Presention.Utilities
{
    public static class EmailSeeting
    {
        public static void SendEmail(Email email)
        {
            var client = new SmtpClient("smtp.gmail.com", 587);
            client.EnableSsl = true;
            client.Credentials = new NetworkCredential("arady6903@gmail.com", "rrlbxaacllkbolsd");
            client.Send("arady6903@gmail.com", email.To, email.Subject, email.Body);
        }
    }
}
