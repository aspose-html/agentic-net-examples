// Change HTMLSaveOptions.ResourceHandlingOptions.JavaScript handling to Embed, then save the HTML and resources to a local folder.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Saving;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Define input HTML file and output folder
            string inputPath = "sample.html";
            string scriptPath = "script.js";
            string outputFolder = "output";

            // Ensure sample HTML file exists
            if (!File.Exists(inputPath))
            {
                // Create a simple HTML file with an external script reference
                string htmlContent = "<!DOCTYPE html><html><head><script src=\"script.js\"></script></head><body>Hello, Aspose.HTML!</body></html>";
                File.WriteAllText(inputPath, htmlContent);
            }

            // Ensure the referenced script file exists
            if (!File.Exists(scriptPath))
            {
                string scriptContent = "console.log('Embedded script executed');";
                File.WriteAllText(scriptPath, scriptContent);
            }

            // Load the HTML document from the file
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Configure save options to embed JavaScript resources
            Aspose.Html.Saving.HTMLSaveOptions options = new Aspose.Html.Saving.HTMLSaveOptions();
            options.ResourceHandlingOptions.JavaScript = Aspose.Html.Saving.ResourceHandling.Embed;

            // Ensure the output folder exists
            Directory.CreateDirectory(outputFolder);

            // Save the HTML document and its resources to the output folder
            document.Save(outputFolder, options);

            Console.WriteLine("HTML document saved with embedded JavaScript to folder: " + outputFolder);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}