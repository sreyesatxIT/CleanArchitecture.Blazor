

using System.Net.Http.Headers;
using System.Security.Claims;
using System.Text;
using Blazored.LocalStorage;
using CleanArchitecture.Blazor.Application.ATXModels.Login;
using CleanArchitecture.Blazor.Server.UI.AuthProviders;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace AdministracionIT.Server.Controllers;

[Route("api/[controller]")]
[ApiController]
public class LoginController : Controller
{
	private readonly HttpClient _httpClient;
	private readonly AuthenticationStateProvider _authStateProvider;
	private readonly ILocalStorageService _localStorage;
	private readonly string baseUrl;
	private ClaimsPrincipal _sinInformacion = new ClaimsPrincipal(new ClaimsIdentity());

	public LoginController(HttpClient httpClient, AuthenticationStateProvider authStateProvider,
		ILocalStorageService localStorage)
	{
		_httpClient = httpClient;
		_authStateProvider = authStateProvider;
		_localStorage = localStorage;
		baseUrl = "https://couriers.cl/Presuncion/api/User/login";
	}

	[HttpPost]
	[Route("Acceso")]
	public async Task<LoginResponse> Acceso([FromBody] LoginRequest itemLogin)
	{
		try
		{
			using (var client = new HttpClient())
			{
				ClaimsPrincipal claimsPrincipal;
				var request = new HttpRequestMessage(HttpMethod.Post, baseUrl);
				request.Content = new StringContent(JsonConvert.SerializeObject(itemLogin), Encoding.UTF8, "application/json");
				request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
				var response = await client.SendAsync(request);

				if (response.StatusCode == System.Net.HttpStatusCode.OK)
				{
					LoginResponse respuesta = await response.Content.ReadFromJsonAsync<LoginResponse>();

					if (respuesta != null)
					{
						await _localStorage.SetItemAsync("accessToken", respuesta.token);
						((AuthProvider)_authStateProvider).NotifyUserAuthentication(respuesta.token);
						_httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("bearer", respuesta.token);

						claimsPrincipal = new ClaimsPrincipal(new ClaimsIdentity(new List<Claim>
				{
					new Claim(ClaimTypes.Name, respuesta.nombre ),
					new Claim(ClaimTypes.Email, respuesta.correo ),
					new Claim(ClaimTypes.UserData, respuesta.username )
				}, "JwtAuth"));

						//((AuthProvider)_authStateProvider).NotifyUserItemsAuthentication(respuesta, claimsPrincipal);
					}
					else
					{
						claimsPrincipal = _sinInformacion;
						await _localStorage.RemoveItemAsync("accessToken");
					}
					return respuesta;
				}
				else
				{
					return new LoginResponse();
				}
			}
		}
		catch (Exception ex)
		{
			return new LoginResponse();
		}
	}
}
