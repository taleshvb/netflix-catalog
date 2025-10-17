using Azure.Storage.Blobs;

namespace Netflix.Catalog.Functions.Services
{
    public class BlobService
    {
        private readonly BlobContainerClient _container;

        public BlobService(string connectionString, string containerName)
        {
            var client = new BlobServiceClient(connectionString);
            _container = client.GetBlobContainerClient(containerName);
            _container.CreateIfNotExists();
        }

        public async Task<string> UploadAsync(Stream stream, string fileName, string contentType)
        {
            var blobClient = _container.GetBlobClient(fileName);
            await blobClient.UploadAsync(stream, overwrite: true);
            await blobClient.SetHttpHeadersAsync(new Azure.Storage.Blobs.Models.BlobHttpHeaders { ContentType = contentType });
            return blobClient.Uri.ToString();
        }
    }
}
