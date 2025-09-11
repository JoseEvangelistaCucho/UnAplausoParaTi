using System.Text;
using System.Text.Json;
using UnAplausoParaTi.Application.DataBase;
using UnAplausoParaTi.Models;
using UnAplausoParaTi.Logger;
using UnAplausoParaTi.Application.Common;

namespace UnAplausoParaTi.Application.Sesion.Queries
{
    public class UserQuery 
    {
        public string Usuario { get; set; }
        public string Contraseña { get; set; }
    }
    public class UserQueryHandler
    {
        private readonly IConexionBD _conexion;
        private readonly Log _logger;

        public UserQueryHandler(IConexionBD conexion,Log log)
        {
            _logger = log;
            _conexion = conexion;
        }

        public async Task<Respuesta<string>> Handle(UserQuery request, CancellationToken cancellationToken)
        {
            _logger.LogInformation("UserQueryHandler: " + request.Usuario);

            Respuesta<string> respuesta = new Respuesta<string>();

            bool isAuthenticated = false;
            try
            {
                HttpClient client = new HttpClient();

                UserInfo requestDlap = new UserInfo()
                {
                    app = "44",
                    emp = "Electrodunas",
                    pwd = request.Contraseña,
                    usr = request.Usuario
                };
                string json = JsonSerializer.Serialize(requestDlap);

                var content = new StringContent(json, Encoding.UTF8, "application/json");

                using HttpResponseMessage peticion = await client.PostAsync("https://aplweb-1.aplint.electrodunas.com/ServiciosELD/api/Autorizacion/Login", content);

                peticion.EnsureSuccessStatusCode();

                string respuestaBody = await peticion.Content.ReadAsStringAsync();

                ResponseDlap respuestaDlap = JsonSerializer.Deserialize<ResponseDlap>(respuestaBody);

                _logger.LogError("UserQueryHandler isAuthenticated: " + JsonSerializer.Serialize(respuestaDlap));

                if (respuestaDlap.ladp_success)
                {

                }
                else
                {
                    respuesta.IdRespuesta = 99;
                    respuesta.Mensaje = MensajeError.ErrorDLap;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("ERROR UserQueryHandler:" + ex.Message.ToString());
                respuesta.IdRespuesta = 99;
                respuesta.Mensaje = MensajeError.ErrorGeneral;
            }
            return respuesta;
        }
    }
}
