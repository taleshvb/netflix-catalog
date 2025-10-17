using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Netflix.Catalog.Functions.Models;
using Netflix.Catalog.Functions.Services;
using System.Text.Json;

namespace Netflix.Catalog.Functions.Functions
{
    public class CreateCatalogFunction
    {
        private readonly SqlService _sql;
        public CreateCatalogFunction(SqlService sql) => _sql = sql;

        [Function("CreateCatalog")]
        public async Task<HttpResponseData> Run([HttpTrigger(AuthorizationLevel.Function, "post", Route = "catalogos")] HttpRequestData req)
        {
            var response = req.CreateResponse();
            try
            {
                var body = await new StreamReader(req.Body).ReadToEndAsync();
                var item = JsonSerializer.Deserialize<CatalogItem>(body, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                if (item == null)
                {
                    response.StatusCode = System.Net.HttpStatusCode.BadRequest;
                    await response.WriteStringAsync("{\"error\":\"invalid body\"}");
                    return response;
                }

                var id = await _sql.CreateCatalogAsync(item);
                response.StatusCode = System.Net.HttpStatusCode.Created;
                response.Headers.Add("Content-Type", "application/json");
                await response.WriteStringAsync($"{{\"id\":{id}}}");
                return response;
            }
            catch (Exception ex)
            {
                response.StatusCode = System.Net.HttpStatusCode.InternalServerError;
                await response.WriteStringAsync($"{{\"error\":\"{ex.Message}\"}}");
                return response;
            }
        }
    }
}
