// Download external SVG files using HttpClient with asynchronous GetAsync calls.

using System;
using System.Net.Http;
using System.Threading.Tasks;
using System.IO;
using Aspose.Html.Saving;
using Aspose.Html.Converters;

class Program
{
    static async Task Main(string[] args)
    {
        try
        {
            // Sample SVG URLs
            string[] svgUrls = new string[]
            {
                "https://dev.w3.org/SVG/tools/svgweb/samples/svg-files/acid.svg",
                "https://dev.w3.org/SVG/tools/svgweb/samples/svg-files/helloworld.svg"
            };

            // Ensure output directory exists
            string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "output");
            Directory.CreateDirectory(outputDir);

            using (HttpClient httpClient = new HttpClient())
            {
                for (int i = 0; i < svgUrls.Length; i++)
                {
                    string url = svgUrls[i];
                    // Download SVG content asynchronously
                    HttpResponseMessage response = await httpClient.GetAsync(url);
                    response.EnsureSuccessStatusCode();
                    string svgContent = await response.Content.ReadAsStringAsync();

                    // Prepare conversion options
                    PdfSaveOptions options = new PdfSaveOptions();

                    // Define output PDF path
                    string outputPath = Path.Combine(outputDir, $"svg_{i}.pdf");

                    // Convert SVG content to PDF
                    Aspose.Html.Converters.Converter.ConvertSVG(svgContent, url, options, outputPath);

                    Console.WriteLine($"Downloaded and converted SVG from '{url}' to '{outputPath}'.");
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}