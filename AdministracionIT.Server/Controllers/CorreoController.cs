using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using AdministracionIT.Server.Models;
using System.Security.Cryptography;
using System.Text;
using AdministracionIT.Server.Correos;
using CleanArchitecture.Blazor.Application.ATXModels.DTOUsuarios;

namespace AdministracionIT.Server.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CorreoController : Controller
{

    private readonly IEmailSenderService _sendemail;
    private readonly UserManager<ApplicationUser> _userManager;
    public CorreoController(IEmailSenderService sendEmail, UserManager<ApplicationUser> userManager)
    {
        _sendemail = sendEmail;
        _userManager = userManager;
    }
    [HttpPost("EmvairCorreo")]
    public async Task<ActionResult> RestablecerClave(RestablecerClaveDTO model)
    {

        var usuario = await _userManager.FindByEmailAsync(model.Email);
        string strClave = GetRandomAlphanumericString(8);

        var sb = new StringBuilder();
        sb.Append(strClave);
        sb.Insert(4, ".");
        string strClaveAdd = sb.ToString();

        model.Clave = strClaveAdd;

        if (usuario is null)
        {
            return BadRequest("Error al restablecer contraseña"); ;
        }
        else
        {
            var token = await _userManager.GeneratePasswordResetTokenAsync(usuario);
            var ForgotPasswordlink = Url.Action(nameof(ResetPassword), "Correo", new { token, email = usuario.Email }, Request.Scheme);

            try
            {
                var resetPasswordResult = _userManager.ResetPasswordAsync(usuario, token, model.Clave);

                if (resetPasswordResult.Result.Succeeded)
                {
                    var responseUseremail = await _sendemail.SenderEmailAsync(model, usuario.UserName);
                    if (responseUseremail)
                    {
                        return Ok();
                    }                        
                }
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        return BadRequest("Error al restablecer contraseña");
    }



    [HttpGet("reset-password")]
    public async Task<IActionResult> ResetPassword(ResetPassword resetPassword)
    {

        var user = await _userManager.FindByEmailAsync(resetPassword.Email);

        if (user != null)
        {
            var resetPasswordResult = _userManager.ResetPasswordAsync(user, resetPassword.Token, resetPassword.Password);
            if (!resetPasswordResult.Result.Succeeded)
            {
                foreach (var error in resetPasswordResult.Result.Errors)
                {
                    ModelState.AddModelError(error.Code, error.Description);
                }
                return Ok(ModelState);
            }

            return StatusCode(StatusCodes.Status200OK);
        }

        return StatusCode(StatusCodes.Status400BadRequest);
    }


    public static string GetRandomAlphanumericString(int length)
    {
        const string alphanumericCharacters =
            "ABCDEFGHIJKLMNOPQRSTUVWXYZ" +
            "abcdefghijklmnopqrstuvwxyz" +
            "0123456789";
        return GetRandomString(length, alphanumericCharacters);
    }
    //
    public static string GetRandomString(int length, IEnumerable<char> characterSet)
    {
        if (length < 0)
            throw new ArgumentException("length must not be negative", "length");
        if (length > int.MaxValue / 8)
            throw new ArgumentException("length is too big", "length");
        if (characterSet == null)
            throw new ArgumentNullException("characterSet");
        var characterArray = characterSet.Distinct().ToArray();
        if (characterArray.Length == 0)
            throw new ArgumentException("characterSet must not be empty", "characterSet");

        var bytes = new byte[length * 8];
        new RNGCryptoServiceProvider().GetBytes(bytes);
        var result = new char[length];
        for (int i = 0; i < length; i++)
        {
            ulong value = BitConverter.ToUInt64(bytes, i * 8);
            result[i] = characterArray[value % (uint)characterArray.Length];
        }
        return new string(result);
    }
}

