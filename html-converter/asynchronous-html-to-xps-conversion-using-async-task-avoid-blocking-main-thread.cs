// Perform asynchronous HTML to XPS conversion with async Task methods to avoid blocking the main thread.

using System;
using System.IO;
using System.Threading.Tasks;

class Program
{
    static async Task Main()
    {
        try
        {
            await ConvertHtmlToXpsAsync();
            Console.WriteLine("HTML to XPS conversion completed successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }

    private static async Task ConvertHtmlToXpsAsync()
    {
        string documentPath = "sample.html";
        string outputPath = "output.xps";

        // Create a minimal HTML file if it does not exist
        if (!File.Exists(documentPath))
        {
            File.WriteAllText(documentPath, "<!DOCTYPE html><html><body><h1>Hello, Aspose.HTML!</h1></body></html>");
        }

        var document = new Aspose.Html.HTMLDocument(documentPath);
        var options = new Aspose.Html.Saving.XpsSaveOptions();

        await Task.Run(() =>
        {
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);
        });
    }
}