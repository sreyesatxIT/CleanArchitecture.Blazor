

using System.Text;
using CleanArchitecture.Blazor.Application.ATXModels.Login;
using Newtonsoft.Json;

namespace AdministracionIT.Server.Repositorio
{
    public class AccountRepositorio : IAccountRepositorio
    {
        private readonly IHttpClientFactory _ClientFactory;

        public AccountRepositorio(IHttpClientFactory ClientFactory)
        {
            _ClientFactory = ClientFactory;
        }

        /*public async<ResponseDTO<LoginResponse>> LoginAsync(string url, LoginRequest itemLogin)
        {
            var request = new HttpRequestMessage(HttpMethod.Post, url);
            if (itemLogin != null)
            {
                request.Content = new StringContent(

                        JsonConvert.SerializeObject(itemLogin), Encoding.UTF8, "application/json"
                    );
            }
            else
            {
                return new LoginRequest();
            }

            var client = _ClientFactory.CreateClient();

            HttpResponseMessage respuesta = await client.SendAsync(request);

            //Validar Retorno datos
            if (respuesta.StatusCode == System.Net.HttpStatusCode.OK)
            {
                var jsonString = await respuesta.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<T>(jsonString);
            }
            else
            {
                return LoginRequest();
            }
        }*/

        public async Task<LoginResponse> LoginAsync(string url, LoginRequest itemLogin)        
        {
            var request = new HttpRequestMessage(HttpMethod.Post, url);
            if (itemLogin != null)
            {
                request.Content = new StringContent(

                        JsonConvert.SerializeObject(itemLogin), Encoding.UTF8, "application/json"
                    );
            }
            else
            {
                return new LoginResponse();
            }

            var client = _ClientFactory.CreateClient();

            HttpResponseMessage respuesta = await client.SendAsync(request);

            //Validar Retorno datos
            if (respuesta.StatusCode == System.Net.HttpStatusCode.OK)
            {
                var jsonString = await respuesta.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<LoginResponse>(jsonString);
            }
            else
            {
                return new LoginResponse();
            }
        }
    }
}
