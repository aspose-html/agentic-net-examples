// Save supplied local HTML and resources with HTMLDocument.Save by passing FileSystemResourceHandler configured with a supplied local output folder.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string sourcePath = "input.html";
            string outputFolder = "output";

            // Ensure output folder exists
            System.IO.Directory.CreateDirectory(outputFolder);

            // Create a minimal sample HTML file if it does not exist
            if (!System.IO.File.Exists(sourcePath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello World</h1><img src=\"image.png\" /></body></html>";
                System.IO.File.WriteAllText(sourcePath, sampleHtml);
                // Create a placeholder image file referenced in the HTML
                string imagePath = System.IO.Path.Combine(System.IO.Path.GetDirectoryName(sourcePath) ?? "", "image.png");
                System.IO.File.WriteAllBytes(imagePath, new byte[0]);
            }

            // Load the HTML document from the local file
            var document = new Aspose.Html.HTMLDocument(sourcePath);

            // Configure the resource handler to save resources to the output folder
            var resourceHandler = new Aspose.Html.Saving.ResourceHandlers.FileSystemResourceHandler(outputFolder);

            // Save the HTML document along with its resources
            document.Save(resourceHandler);

            Console.WriteLine("HTML and resources have been saved to: " + outputFolder);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}