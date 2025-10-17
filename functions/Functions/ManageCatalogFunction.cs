using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Netflix.Catalog.Functions.Models;
using Netflix.Catalog.Functions.Services;
using System.Text.Json;

namespace Netflix.Catalog.Functions.Functions
{
    public class ManageCatalogFunction
    {
        private readonly SqlService _sql;
        public ManageCatalogFunction(SqlService sql) => _sql = sql;

        [Function("UpdateCatalog")]
        public async Task<HttpResponseData> Update([HttpTrigger(AuthorizationLevel.Function, "put", Route = "catalogos/{id:int}")] HttpRequestData req, int id)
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

                var rows = await _sql.UpdateAsync(id, item);
                response.StatusCode = rows > 0 ? System.Net.HttpStatusCode.OK : System.Net.HttpStatusCode.NotFound;
                await response.WriteStringAsync($"{{\"rows\":{rows}}}");
                return response;
            }
            catch (Exception ex)
            {
                response.StatusCode = System.Net.HttpStatusCode.InternalServerError;
                await response.WriteStringAsync($"{{\"error\":\"{ex.Message}\"}}");
                return response;
            }
        }

        [Function("DeleteCatalog")]
        public async Task<HttpResponseData> Delete([HttpTrigger(AuthorizationLevel.Function, "delete", Route = "catalogos/{id:int}")] HttpRequestData req, int id)
        {
            var response = req.CreateResponse();
            try
            {
                var rows = await _sql.DeleteAsync(id);
                response.StatusCode = rows > 0 ? System.Net.HttpStatusCode.OK : System.Net.HttpStatusCode.NotFound;
                await response.WriteStringAsync($"{{\"rows\":{rows}}}");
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
