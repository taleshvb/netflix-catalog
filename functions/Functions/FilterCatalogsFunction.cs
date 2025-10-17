using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Netflix.Catalog.Functions.Services;
using System.Text.Json;

namespace Netflix.Catalog.Functions.Functions
{
    public class FilterCatalogsFunction
    {
        private readonly SqlService _sql;
        public FilterCatalogsFunction(SqlService sql) => _sql = sql;

        [Function("FilterCatalogs")]
        public async Task<HttpResponseData> Run([HttpTrigger(AuthorizationLevel.Function, "get", Route = "catalogos/filtro")] HttpRequestData req)
        {
            var response = req.CreateResponse();
            try
            {
                var query = System.Web.HttpUtility.ParseQueryString(req.Url.Query);
                var genero = query["genero"];
                int? ano = null;
                if (int.TryParse(query["ano"], out var parsed)) ano = parsed;

                var result = await _sql.FilterAsync(genero, ano);
                response.StatusCode = System.Net.HttpStatusCode.OK;
                response.Headers.Add("Content-Type", "application/json");
                await response.WriteStringAsync(JsonSerializer.Serialize(result));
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
