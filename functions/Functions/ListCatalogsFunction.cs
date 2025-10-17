using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Netflix.Catalog.Functions.Services;
using System.Text.Json;

namespace Netflix.Catalog.Functions.Functions
{
    public class ListCatalogsFunction
    {
        private readonly SqlService _sql;
        public ListCatalogsFunction(SqlService sql) => _sql = sql;

        [Function("ListCatalogs")]
        public async Task<HttpResponseData> Run([HttpTrigger(AuthorizationLevel.Function, "get", Route = "catalogos")] HttpRequestData req)
        {
            var response = req.CreateResponse();
            try
            {
                var items = await _sql.ListAllAsync();
                response.StatusCode = System.Net.HttpStatusCode.OK;
                response.Headers.Add("Content-Type", "application/json");
                await response.WriteStringAsync(JsonSerializer.Serialize(items));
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
