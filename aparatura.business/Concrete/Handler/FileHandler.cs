

using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using SixLabors.ImageSharp.Formats.Webp;

namespace aparatura.business.Concrete.Handler
{
    public sealed class FileHandler : IFileHandler
    {

        private IWebHostEnvironment _environment;
        private AzureDto _azureDto;
        private BlobContainerClient _container;

        public FileHandler(IOptions<AzureDto> _options)
        {
            _azureDto = _options.Value;
            _container = new BlobContainerClient(_azureDto.ConnectionString, _azureDto.ConnectionName);
        }

        public Uri ImageUrl(string image)
       => _container.GetBlobClient(image).Uri;

        public async Task<Stream> AddWatermarkAsync(Stream imageStream, string extension)
        {
            using var image = await Image.LoadAsync<Rgba32>(imageStream);

            // Font yarat
            var font = SystemFonts.CreateFont("Arial", image.Width / 40, FontStyle.Bold);
            var text = "aparatura.az";

            // BU VARİANT DAHA STABİLDİR
            var textOptions = new TextOptions(font);
            var textSize = TextMeasurer.MeasureSize(text, textOptions);
            float centerX = (image.Width - textSize.Width) / 2;
            float centerY = (image.Height - textSize.Height) / 2;


            image.Mutate(ctx =>
            {

                ctx.DrawText(text, font, Color.White.WithAlpha(0.15f), new PointF(centerX, centerY));


            });

            var ms = new MemoryStream();
            await image.SaveAsPngAsync(ms);
            ms.Position = 0;

            return ms;
        }
        public async Task DeleteFile(string filePath)
        {
         
            var blobClient = _container.GetBlobClient(filePath);

            await blobClient.DeleteIfExistsAsync();
        }

        public async Task<string> UploadFileAsync(IFormFile file)
        {
            int maxNumber = 0;

            await foreach (var blobItem in _container.GetBlobsAsync())
            {
                var name = Path.GetFileNameWithoutExtension(blobItem.Name);

                if (name.StartsWith("image-") &&
                    int.TryParse(name.Replace("image-", ""), out int number))
                {
                    maxNumber = Math.Max(maxNumber, number);
                }
            }

            var fileName = $"image-{maxNumber + 1}.png";

            await using var inputStream = file.OpenReadStream();

            using var image = await Image.LoadAsync(inputStream);

            await using var memoryStream = new MemoryStream();

            await image.SaveAsWebpAsync(
                memoryStream,
                new WebpEncoder
                {
                    Quality = 80
                });

            memoryStream.Position = 0;

            var blob = _container.GetBlobClient(fileName);

            await blob.UploadAsync(
                memoryStream,
                new BlobUploadOptions
                {
                    HttpHeaders = new BlobHttpHeaders
                    {
                        ContentType = "image/png",
                        CacheControl = "public, max-age=31536000, immutable"
                    }
                });

            return fileName;
        }

        public async Task<List<string>> UploadMultipleFilesAsync(IFormCollection formCollection)
        {
            int maxNumber = 0;

            await foreach (var blobItem in _container.GetBlobsAsync())
            {
                var name = Path.GetFileNameWithoutExtension(blobItem.Name);

                if (name.StartsWith("image-") &&
                    int.TryParse(name.Replace("image-", ""), out var number))
                {
                    maxNumber = Math.Max(maxNumber, number);
                }
            }

            var uploadedFileNames = new List<string>();
            int nextNumber = maxNumber + 1;

            foreach (var formFile in formCollection.Files)
            {
                if (formFile.Length <= 0)
                    continue;

                var fileName = $"image-{nextNumber}.png";

                using var image = await Image.LoadAsync(formFile.OpenReadStream());
                using var memoryStream = new MemoryStream();

                await image.SaveAsync(memoryStream, new PngEncoder());

                memoryStream.Position = 0;

                var blobClient = _container.GetBlobClient(fileName);

                await blobClient.UploadAsync(memoryStream, overwrite: false);

                uploadedFileNames.Add(fileName);

                nextNumber++;
            }

            return uploadedFileNames;
        }

        public async Task<string> UploadProductFile(IFormFile formFile)
        {
            int maxNumber = 0;

            await foreach (var blobItem in _container.GetBlobsAsync())
            {
                var name = Path.GetFileNameWithoutExtension(blobItem.Name);

                if (name.StartsWith("image-") &&
                    int.TryParse(name.Replace("image-", ""), out var number))
                {
                    maxNumber = Math.Max(maxNumber, number);
                }
            }

            var fileName = $"image-{maxNumber + 1}.png";

            // Orijinal şəkli oxu
            await using var inputStream = formFile.OpenReadStream();

            // Watermark əlavə et
            await using var watermarkedStream =
                await AddWatermarkAsync(inputStream, Path.GetExtension(formFile.FileName));

            watermarkedStream.Position = 0;

            var blobClient = _container.GetBlobClient(fileName);

            await blobClient.UploadAsync(watermarkedStream, overwrite: false);

            return fileName;
        }
        public async Task SetCacheForExistingImagesAsync()
        {
            await foreach (var blobItem in _container.GetBlobsAsync())
            {
                if (!blobItem.Name.StartsWith("image-"))
                    continue;

                var blob = _container.GetBlobClient(blobItem.Name);

                var properties = await blob.GetPropertiesAsync();

                await blob.SetHttpHeadersAsync(
                    new BlobHttpHeaders
                    {
                        ContentType = properties.Value.ContentType,
                        CacheControl = "public, max-age=31536000, immutable"
                    });
            }
        }
    }
}