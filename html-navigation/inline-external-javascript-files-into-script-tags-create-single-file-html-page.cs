// Inline external JavaScript files into script tags to create a single‑file HTML page.

using System;

public class Program
{
    public static void Main()
    {
        try
        {
            // Create temporary directory and sample files
            string tempDir = System.IO.Path.GetTempPath();
            string scriptPath = System.IO.Path.Combine(tempDir, "script.js");
            System.IO.File.WriteAllText(scriptPath, "console.log('Hello from external script');");
            string htmlPath = System.IO.Path.Combine(tempDir, "sample.html");
            string htmlContent = "<html><head><script src=\"script.js\"></script></head><body><h1>Test</h1></body></html>";
            System.IO.File.WriteAllText(htmlPath, htmlContent);

            // Load the HTML document
            var document = new Aspose.Html.HTMLDocument(htmlPath);

            // Configure save options to embed external JavaScript
            var options = new Aspose.Html.Saving.HTMLSaveOptions();
            options.ResourceHandlingOptions.JavaScript = Aspose.Html.Saving.ResourceHandling.Embed;

            // Save the single‑file HTML page
            string outputPath = System.IO.Path.Combine(tempDir, "single_file.html");
            document.Save(outputPath, options);

            System.Console.WriteLine("Single‑file HTML saved to: " + outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}