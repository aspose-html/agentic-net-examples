// Save supplied local HTML with ResourceHandlingOptions.Default set to Embed so supplied local image resources are embedded.

using System;
using System.IO;
using System.Threading.Tasks;
using Aspose.Html;
using Aspose.Html.Saving;

class Program
{
    static async Task Main(string[] args)
    {
        try
        {
            string inputPath = "input.html";
            string outputPath = "output.html";

            if (!File.Exists(inputPath))
            {
                File.WriteAllText(inputPath, "<html><body><img src=\"sample.png\" /></body></html>");
            }

            using (HTMLDocument document = new HTMLDocument(inputPath))
            {
                HTMLSaveOptions options = new HTMLSaveOptions();
                options.ResourceHandlingOptions.Default = ResourceHandling.Embed;
                document.Save(outputPath, options);
            }

            Console.WriteLine("HTML saved with embedded resources to " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}