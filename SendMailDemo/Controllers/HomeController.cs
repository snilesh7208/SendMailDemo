using Microsoft.AspNetCore.Mvc;
using SendMailDemo.Models;
using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;

namespace SendMailDemo.Controllers
{
    public class HomeController : Controller
    {
        [HttpGet]
        public IActionResult Contact()
        {
            // Show popup agar TempData me success message hai
            if (TempData["Success"] != null)
                ViewBag.SuccessMessage = TempData["Success"].ToString();

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Contact(ContactModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            // HTML encode user inputs
            var name = WebUtility.HtmlEncode(model.Name ?? "");
            var email = WebUtility.HtmlEncode(model.Email ?? "");
            var messageText = WebUtility.HtmlEncode(model.Message ?? "");

            // Modern HTML email body
            string htmlBody = $@"
<html>
  <body style='font-family: Arial, sans-serif; background-color: #f4f7f9; padding: 30px;'>
    <div style='max-width: 600px; margin: auto; background: #ffffff; border-radius: 12px; padding: 25px; box-shadow: 0 4px 12px rgba(0,0,0,0.08);'>
      
      <div style='text-align: center; border-bottom: 2px solid #2563eb; padding-bottom: 10px; margin-bottom: 20px;'>
        <h2 style='color: #2563eb; margin: 0;'>📬 New Contact Form Message</h2>
        <p style='color: #555; font-size: 14px; margin: 5px 0;'>A new enquiry has been received from your website.</p>
      </div>

      <table style='width: 100%; border-collapse: collapse;'>
        <tr>
          <td style='padding: 10px; font-weight: bold; color: #333; width: 120px;'>👤 Name:</td>
          <td style='padding: 10px; color: #555;'>{model.Name}</td>
        </tr>
        <tr style='background-color: #f9fafb;'>
          <td style='padding: 10px; font-weight: bold; color: #333;'>📧 Email:</td>
          <td style='padding: 10px; color: #555;'>{model.Email}</td>
        </tr>
        <tr>
          <td style='padding: 10px; font-weight: bold; color: #333; vertical-align: top;'>💬 Message:</td>
          <td style='padding: 10px; color: #555;'>{model.Message}</td>
        </tr>
      </table>

      <div style='margin-top: 30px; text-align: center;'>
        <a href='https://www.yourwebsite.com' 
           style='background-color: #2563eb; color: white; text-decoration: none; padding: 10px 20px; border-radius: 8px; font-weight: 600;'>
           View Dashboard
        </a>
      </div>

      <hr style='border:none; border-top:1px solid #eee; margin: 25px 0;'>

      <p style='font-size: 13px; color: #777; text-align: center;'>
        📅 Sent on {DateTime.Now:dddd, dd MMM yyyy hh:mm tt}<br>
        💡 This is an automated message from your contact form.
      </p>
    </div>
  </body>
</html>";

            // Mail Config
            var fromAddress = new MailAddress("snilesh2797@gmail.com", "Website Contact");
            var toAddress = new MailAddress("snilesh2797@gmail.com");
            const string fromPassword = "hoexwdkojlfybbwp"; // Gmail App Password

            using (var smtp = new SmtpClient
            {
                Host = "smtp.gmail.com",
                Port = 587,
                EnableSsl = true,
                DeliveryMethod = SmtpDeliveryMethod.Network,
                UseDefaultCredentials = false,
                Credentials = new NetworkCredential(fromAddress.Address, fromPassword)
            })
            {
                using (var message = new MailMessage(fromAddress, toAddress)
                {
                    Subject = "Website Contact — New Message",
                    Body = htmlBody,
                    IsBodyHtml = true
                })
                {
                    await smtp.SendMailAsync(message);
                }
            }

            // ✅ Mail send hone ke baad hi redirect kar
            TempData["Success"] = "Data sent successfully!";
            ModelState.Clear(); // form clear karne ke liye
            return RedirectToAction("Contact");
        }
    }
}
