using Microsoft.AspNetCore.Mvc;
using System.Xml.Linq;

namespace credit_data.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class ServicesController : ControllerBase
    {
        [HttpGet, Route("GetServiceInfo")]
        public async Task<object> GetServiceInfo()
        {
            try
            {
                byte[] bytes = await System.IO.File.ReadAllBytesAsync("readme.txt");

                return File(bytes, "application/txt", "info.txt");
            }
            catch (Exception ex)
            {
                return new XDocument(
                    new XElement("Error", $"Ошибка выполнения запроса в методе GetPdfCreditReport. {ex.Message}", new XAttribute("Code", -1))).ToString();
            }
        }

        [HttpPut, Route("UpdateUserList")]
        public async Task UpdateCreditReport()
        {
            try
            {
                await Response.WriteAsync("Update success!");
            }
            catch (Exception ex)
            {
                await Response.WriteAsync(new XDocument(
                    new XElement("Error", $"Ошибка выполнения запроса. {ex.Message}", new XAttribute("Code", -1))).ToString());
            }
        }
    }
}
