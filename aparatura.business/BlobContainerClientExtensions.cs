using Azure.Storage.Blobs;

namespace aparatura.business;

public static class BlobContainerClientExtensions
{
    public static Uri ImageUrl(this BlobContainerClient container, string image)
        => container.GetBlobClient(image).Uri;
}