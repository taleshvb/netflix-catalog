using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Netflix.Catalog.Functions.Services;

namespace Netflix.Catalog.Functions.Functions
{
    public class UploadCapaFunction
    {
        private readonly BlobService _blobService;
        public UploadCapaFunction(BlobService blobService) { _blobService = blobService; }

        [Function("UploadCapa")]
        public async Task<HttpResponseData> Run([HttpTrigger(AuthorizationLevel.Function, "post", Route = "catalogos/capa")] HttpRequestData req)
        {
            var response = req.CreateResponse();
            try
            {
                var form = await req.ReadFormAsync();
                var file = form.Files.FirstOrDefault(f => f.Name == "file") ?? form.Files.FirstOrDefault();
                if (file == null)
                {
                    response.StatusCode = System.Net.HttpStatusCode.BadRequest;
                    await response.WriteStringAsync("{\"error\":\"file missing\"}");
                    return response;
                }

                var fileName = $"{Guid.NewGuid()}_{file.FileName}";
                using var stream = file.OpenReadStream();
                var url = await _blobService.UploadAsync(stream, fileName, file.ContentType ?? "application/octet-stream");

                response.StatusCode = System.Net.HttpStatusCode.OK;
                response.Headers.Add("Content-Type", "application/json");
                await response.WriteStringAsync($"{{\"url\":\"{url}\"}}");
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
