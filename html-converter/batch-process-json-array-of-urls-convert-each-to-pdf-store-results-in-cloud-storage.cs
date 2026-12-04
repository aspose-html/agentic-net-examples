// Batch process a JSON array of URLs, converting each to PDF and storing results in cloud storage.

using System;
using System.IO;
using System.Text.Json;
using Aspose.Html;
using Aspose.Html.Net;
using Aspose.Html.Services;
using Aspose.Html.Saving;
using Aspose.Html.Converters;

public sealed class TimeoutHandler : Aspose.Html.Net.MessageHandler
{
    public override void Invoke(Aspose.Html.Net.INetworkOperationContext context)
    {
        context.Request.Timeout = System.TimeSpan.FromSeconds(30);
        Next(context);
    }
}

public class Program
{
    public static Aspose.Html.Configuration CreateConfiguration()
    {
        Aspose.Html.Configuration configuration = new Aspose.Html.Configuration();
        Aspose.Html.Services.INetworkService networkService = configuration.GetService<Aspose.Html.Services.INetworkService>();
        networkService.MessageHandlers.Add(new TimeoutHandler());
        return configuration;
    }

    public static void Main()
    {
        try
        {
            // Sample JSON array of URLs
            string jsonUrls = "[\"https://example.com\", \"https://www.w3.org\"]";

            // Parse JSON
            using (JsonDocument doc = JsonDocument.Parse(jsonUrls))
            {
                JsonElement root = doc.RootElement;
                if (root.ValueKind != JsonValueKind.Array)
                {
                    Console.WriteLine("Invalid JSON: expected an array of URLs.");
                    return;
                }

                // Prepare output directories
                string outputDir = Path.Combine(Path.GetTempPath(), "AsposeHtmlPdfOutput");
                string cloudDir = Path.Combine(Path.GetTempPath(), "AsposeHtmlPdfCloudStorage");
                Directory.CreateDirectory(outputDir);
                Directory.CreateDirectory(cloudDir);

                int index = 0;
                foreach (JsonElement element in root.EnumerateArray())
                {
                    if (element.ValueKind != JsonValueKind.String)
                        continue;

                    string url = element.GetString();
                    if (string.IsNullOrWhiteSpace(url))
                        continue;

                    // Create configuration with timeout handler
                    Aspose.Html.Configuration configuration = CreateConfiguration();

                    // Define PDF output path
                    string pdfFileName = $"document_{index + 1}.pdf";
                    string pdfPath = Path.Combine(outputDir, pdfFileName);

                    // Load HTML document from URL and convert to PDF
                    using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(url, configuration))
                    {
                        Aspose.Html.Saving.PdfSaveOptions options = new Aspose.Html.Saving.PdfSaveOptions();
                        Aspose.Html.Converters.Converter.ConvertHTML(document, options, pdfPath);
                    }

                    // Simulate storing the PDF in cloud storage by copying to a separate folder
                    string cloudPath = Path.Combine(cloudDir, pdfFileName);
                    File.Copy(pdfPath, cloudPath, true);

                    Console.WriteLine($"Converted URL '{url}' to PDF and stored at '{cloudPath}'.");
                    index++;
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}