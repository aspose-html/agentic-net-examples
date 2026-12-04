// Verify the response Content-Type header matches the expected file type before saving.

using System;
using System.Collections.Generic;
using System.IO;

class ResponseHeaderHandler : Aspose.Html.Net.MessageHandler
{
    public static List<string> capturedHeaders = new List<string>();

    public override void Invoke(Aspose.Html.Net.INetworkOperationContext context)
    {
        Next(context);
        foreach (object headerItem in context.Response.Headers)
        {
            if (headerItem != null)
            {
                capturedHeaders.Add(headerItem.ToString());
            }
        }
    }
}

class Program
{
    static string GetMimeTypeForDocumentOptions(object options)
    {
        if (options is Aspose.Html.Saving.PdfSaveOptions)
            return "application/pdf";
        if (options is Aspose.Html.Saving.DocSaveOptions)
            return "application/vnd.openxmlformats-officedocument.wordprocessingml.document";
        if (options is Aspose.Html.Saving.XpsSaveOptions)
            return "application/vnd.ms-xpsdocument";
        return "application/octet-stream";
    }

    static void Main()
    {
        try
        {
            var configuration = new Aspose.Html.Configuration();
            var networkService = configuration.GetService<Aspose.Html.Services.INetworkService>();
            networkService.MessageHandlers.Add(new ResponseHeaderHandler());

            string url = "https://example.com";
            using (var document = new Aspose.Html.HTMLDocument(url, configuration))
            {
                var options = new Aspose.Html.Saving.PdfSaveOptions();
                string outputPath = "output.pdf";

                Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);

                string expectedMime = GetMimeTypeForDocumentOptions(options);
                string contentTypeHeader = null;

                foreach (var hdr in ResponseHeaderHandler.capturedHeaders)
                {
                    if (hdr.StartsWith("Content-Type:", StringComparison.OrdinalIgnoreCase))
                    {
                        contentTypeHeader = hdr.Substring("Content-Type:".Length).Trim();
                        break;
                    }
                }

                if (contentTypeHeader == null)
                {
                    Console.WriteLine("Content-Type header not found.");
                }
                else if (!string.Equals(contentTypeHeader, expectedMime, StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine($"MIME type mismatch. Expected: {expectedMime}, Actual: {contentTypeHeader}. Deleting output.");
                    if (File.Exists(outputPath))
                        File.Delete(outputPath);
                }
                else
                {
                    Console.WriteLine($"Conversion succeeded. MIME type verified: {contentTypeHeader}");
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}