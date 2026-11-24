using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Text;

namespace aparatura.business.Abstract.Handler
{
    public interface IFileHandler
    {
        Task SetCacheForExistingImagesAsync();
        Task<string> UploadProductFile(IFormFile formFile);
        Task<string> UploadFileAsync(IFormFile file);
        Task<List<string>> UploadMultipleFilesAsync(IFormCollection formCollection);
        Task DeleteFile(string filePath);
         Uri ImageUrl(string image);
        Task<Stream> AddWatermarkAsync(Stream imageStream, string extension);
    }
}
