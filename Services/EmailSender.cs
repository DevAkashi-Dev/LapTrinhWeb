using Microsoft.AspNetCore.Identity.UI.Services;
using System.Threading.Tasks;

namespace WebsiteBanHang.Services
{
    public class EmailSender : IEmailSender
    {
        public Task SendEmailAsync(string email, string subject, string htmlMessage)
        {
            // Dummy implementation that does nothing but satisfies DI
            return Task.CompletedTask;
        }
    }
}
