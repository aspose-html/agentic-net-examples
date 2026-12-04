// Load an HTML file with LoadOptions that ignore script elements, then apply background color changes.

using System;
using System.IO;
using System.Linq;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare a minimal HTML file
            string inputPath = "sample.html";
            if (!File.Exists(inputPath))
            {
                File.WriteAllText(inputPath,
                    "<!DOCTYPE html><html><head><title>Sample</title></head><body><p>Demo content</p><script>console.log('script');</script></body></html>");
            }

            string outputPath = "output.html";

            // Configure to ignore script execution (default sandbox has no script permission)
            Aspose.Html.Configuration config = new Aspose.Html.Configuration();

            // Load the HTML document with the configuration
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath, config);

            // Access the <body> element
            var body = (Aspose.Html.HTMLElement)document.GetElementsByTagName("body").First();

            // Change background color
            body.Style.BackgroundColor = "lightblue";

            // Save the modified document
            document.Save(outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}