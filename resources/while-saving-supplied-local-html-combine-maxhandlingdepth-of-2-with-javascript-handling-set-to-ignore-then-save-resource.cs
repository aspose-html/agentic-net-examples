// While saving supplied local HTML, combine MaxHandlingDepth of 2 with JavaScript handling set to Ignore, then save resources to a local directory.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Paths for input HTML and output resources directory
            string inputPath = "input.html";
            string outputDir = "output_resources";

            // Create a minimal sample HTML file if it does not exist
            if (!System.IO.File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title><script src=\"script.js\"></script></head><body><h1>Hello World</h1><img src=\"image.png\" alt=\"Sample Image\"/></body></html>";
                System.IO.File.WriteAllText(inputPath, sampleHtml);
                // Create dummy script and image files referenced by the HTML
                System.IO.File.WriteAllText("script.js", "console.log('test');");
                System.IO.File.WriteAllBytes("image.png", new byte[0]);
            }

            // Ensure the output directory exists
            if (!System.IO.Directory.Exists(outputDir))
            {
                System.IO.Directory.CreateDirectory(outputDir);
            }

            // Load the HTML document from the local file
            var document = new Aspose.Html.HTMLDocument(inputPath);

            // Configure HTML save options
            var options = new Aspose.Html.Saving.HTMLSaveOptions();
            options.ResourceHandlingOptions.MaxHandlingDepth = 2;
            options.ResourceHandlingOptions.JavaScript = Aspose.Html.Saving.ResourceHandling.Ignore;

            // Create a resource handler that saves resources to the specified directory
            var resourceHandler = new Aspose.Html.Saving.ResourceHandlers.FileSystemResourceHandler(outputDir);

            // Save the document while extracting resources to the directory
            document.Save(resourceHandler, options);

            Console.WriteLine("Document saved and resources extracted to: " + System.IO.Path.GetFullPath(outputDir));
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}