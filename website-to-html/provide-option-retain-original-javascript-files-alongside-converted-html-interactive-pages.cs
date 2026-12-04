// Provide an option to retain original JavaScript files alongside converted HTML for interactive pages.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare sample input files
            string inputHtmlPath = "sample.html";
            string scriptPath = "script.js";
            string outputFolder = "output";

            // Create a minimal HTML file that references an external JavaScript file
            string htmlContent = "<!DOCTYPE html><html><head><title>Sample</title><script src=\"script.js\"></script></head><body><h1>Hello World</h1></body></html>";
            File.WriteAllText(inputHtmlPath, htmlContent);

            // Create a simple JavaScript file
            string jsContent = "console.log('JavaScript retained');";
            File.WriteAllText(scriptPath, jsContent);

            // Ensure output directory exists
            Directory.CreateDirectory(outputFolder);

            // Configure HTML processing to allow script execution (if needed)
            Aspose.Html.Configuration config = new Aspose.Html.Configuration();
            config.Security |= Aspose.Html.Sandbox.Scripts;

            // Load the HTML document with the configuration
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputHtmlPath, config);

            // Set up save options to retain original JavaScript files
            Aspose.Html.Saving.HTMLSaveOptions saveOptions = new Aspose.Html.Saving.HTMLSaveOptions();
            // Save JavaScript files as separate resources instead of embedding or discarding them
            saveOptions.ResourceHandlingOptions.JavaScript = Aspose.Html.Saving.ResourceHandling.Save;
            // Optionally, save other resources (images, CSS) as separate files as well
            saveOptions.ResourceHandlingOptions.Default = Aspose.Html.Saving.ResourceHandling.Save;

            // Save the document; resources (including the original script.js) will be copied to the output folder
            string outputHtmlPath = Path.Combine(outputFolder, "converted.html");
            document.Save(outputHtmlPath, saveOptions);

            Console.WriteLine("HTML conversion completed. Output saved to: " + outputHtmlPath);
            Console.WriteLine("Original JavaScript file retained in the output folder.");
        }
        catch (System.Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}