namespace CrystalQuartz.WebFramework.Request
{
    using System.IO;
    using System.Reflection;
    using CrystalQuartz.WebFramework.HttpAbstractions;

    public abstract class AbstractFileRequestHandler : IRequestHandler
    {
        private readonly Assembly _resourcesAssembly;
        private readonly string _resourcePrefix;

        protected AbstractFileRequestHandler(Assembly resourcesAssembly, string resourcePrefix)
        {
            _resourcesAssembly = resourcesAssembly;
            _resourcePrefix = resourcePrefix;
        }

        public RequestHandlingResult WriteResourceToStream(string resourceName, IRequest request, string contentType)
        {
            var inputStream = _resourcesAssembly.GetManifestResourceStream(resourceName);

            if (inputStream == null)
            {
                return new RequestHandlingResult(true, new Response(
                    "text/plain",
                    404,
                    async stream =>
                    {
                        var body = System.Text.Encoding.UTF8.GetBytes("Not found");
                        await stream.WriteAsync(body, 0, body.Length);
                        await stream.FlushAsync();
                    }));
            }

            var buffer = new byte[81920];

            return new RequestHandlingResult(
                true,
                new Response(contentType, 200, async outputStream =>
                {
                    int read;
                    while ((read = await inputStream.ReadAsync(buffer, 0, buffer.Length)) > 0)
                    {
                        await outputStream.WriteAsync(buffer, 0, read);
                    }

                    await outputStream.FlushAsync();
                }));
        }

        public RequestHandlingResult HandleRequest(IRequest request)
        {
            return HandleRequest(request, GetPath(request));
        }

        protected abstract string? GetPath(IRequest context);

        protected RequestHandlingResult HandleRequest(IRequest request, string? initialPath)
        {
            if (string.IsNullOrEmpty(initialPath))
            {
                return RequestHandlingResult.NotHandled;
            }

            string relativePath = initialPath!.TrimStart('/');
            string resourceName = _resourcePrefix + relativePath;
            string contentType = Path.GetExtension(relativePath).ToLowerInvariant().Replace(".", string.Empty);

            return WriteResourceToStream(resourceName, request, GetContentType(contentType));
        }

        private string GetContentType(string type)
        {
            switch (type)
            {
                case "css":
                    return "text/css";
                case "gif":
                    return "image/gif";
                case "png":
                    return "image/png";
                case "html":
                    return "text/html";
                case "js":
                    return "application/javascript";
                case "woff":
                    return "application/font-woff";
                default:
                    return string.Empty;
            }
        }
    }
}