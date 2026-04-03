using System.Text;
using CleanArchitecture.Blazor.Application.ATXModels.DTOUsuarios;
using CleanArchitecture.Blazor.Application.ATXModels.Email;
using MailKit.Security;
using MimeKit;
using MimeKit.Text;
namespace AdministracionIT.Server.Correos;

public class EmailSenderService : IEmailSenderService
{
    private readonly SmtpSettings _smtpSettings;
    private readonly HttpClient _httpClient;
    public EmailSenderService(SmtpSettings smtpSettings, HttpClient httpClient)
    {
        _smtpSettings = smtpSettings;
        _httpClient = httpClient;
    }

    public async Task<bool> SenderEmailAsync(RestablecerClaveDTO userData, string username)
    {
        string accesoLink = string.Empty;
        accesoLink += "https://couriers.cl/abandono/";
        DateTime now = DateTime.Now;

        var response_html = await _httpClient.GetAsync("https://couriers.cl/html/PlantillaCorreo_claves.html");
        if (response_html.IsSuccessStatusCode)
        {
            var responseFile = await response_html.Content.ReadAsStringAsync();

            //var responseFile = await _httpClient.GetStringAsync(@"html/PlantillaCorreo_claves.html");
            StringBuilder body = new StringBuilder(responseFile);
            body.Replace("@ENCARGADO", username + " su contraseña ha sido restablecida");
            body.Replace("@USUARIO", "Usuario: " + username);
            body.Replace("@CLAVE", "Clave: " + userData.Clave);
            body.Replace("@FECHA", "Fecha: " + Convert.ToDateTime(now).ToString("dd/MM/yyyy HH:mm"));
            body.Replace("@InfoWeb", accesoLink);
            body.Replace("@ANIO", DateTime.Now.Year.ToString());
            body.Replace("@TITULO", "Sistema Abandono");

            var message = new MimeMessage
            {

                Subject = "Contraseña Restablecida",
                To = { MailboxAddress.Parse(userData.Email) },
                Body = new TextPart(TextFormat.Html)
                {
                    Text = body.ToString()
                },
                From = { MailboxAddress.Parse(_smtpSettings.SenderEmail) }
            };

            using (var smtp = new MailKit.Net.Smtp.SmtpClient())
            {
                smtp.ServerCertificateValidationCallback = (s, c, h, e) => true;

                await smtp.ConnectAsync(_smtpSettings.Server, _smtpSettings.Port, SecureSocketOptions.Auto);
                await smtp.AuthenticateAsync(_smtpSettings.SenderEmail, _smtpSettings.Password);
                var response = smtp.SendAsync(message);
                response.Wait();
                await smtp.DisconnectAsync(true);
            }
        }
        else
        {
            return false;
        }
        return true;
    }
}