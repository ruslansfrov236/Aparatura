using System.IO.Compression;

namespace aparatura.webapp.Filter;

public sealed class CompressResponseMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext context)
    {
        var path = context.Request.Path;

        // CSS və JS üçün uzunmüddətli cache
        if (path.StartsWithSegments("/css") ||
            path.StartsWithSegments("/js"))
        {
            context.Response.Headers.CacheControl =
                "public,max-age=31536000,immutable";

            await next(context);
            return;
        }

        // Digər static faylları compression-dan keçirilmə
        if (Path.HasExtension(path))
        {
            await next(context);
            return;
        }

        // Gzip dəstəyi yoxdursa
        var acceptsGzip = context.Request.Headers.AcceptEncoding
            .Any(x => x.Contains("gzip", StringComparison.OrdinalIgnoreCase));

        if (!acceptsGzip)
        {
            await next(context);
            return;
        }

        var originalBody = context.Response.Body;

        await using var memory = new MemoryStream();

        context.Response.Body = memory;

        try
        {
            await next(context);

            context.Response.Body = originalBody;

            var contentType = context.Response.ContentType ?? "";

            var shouldCompress =
                (context.Response.StatusCode == StatusCodes.Status200OK ||
                 context.Response.StatusCode == StatusCodes.Status201Created) &&
                contentType.Contains(
                    "application/json",
                    StringComparison.OrdinalIgnoreCase) &&
                memory.Length > 0;

            if (!shouldCompress)
            {
                memory.Position = 0;
                await memory.CopyToAsync(originalBody);
                return;
            }

            context.Response.Headers.ContentEncoding = "gzip";
            context.Response.Headers.Vary = "Accept-Encoding";
            context.Response.Headers.Remove("Content-Length");
            context.Response.ContentLength = null;

            memory.Position = 0;

            await using var gzip = new GZipStream(
                originalBody,
                CompressionLevel.Optimal,
                leaveOpen: true);

            await memory.CopyToAsync(gzip);
        }
        finally
        {
            context.Response.Body = originalBody;
        }
    }
}