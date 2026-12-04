// Convert a batch of HTML files to JPEG images with varying quality settings based on file size.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output folders
            string inputFolder = System.IO.Path.Combine(System.IO.Directory.GetCurrentDirectory(), "InputHtml");
            string outputFolder = System.IO.Path.Combine(System.IO.Directory.GetCurrentDirectory(), "OutputImages");

            // Ensure folders exist
            System.IO.Directory.CreateDirectory(inputFolder);
            System.IO.Directory.CreateDirectory(outputFolder);

            // Optional: create a minimal sample HTML file if none exist
            string[] existingFiles = System.IO.Directory.GetFiles(inputFolder, "*.html");
            if (existingFiles.Length == 0)
            {
                string samplePath = System.IO.Path.Combine(inputFolder, "sample.html");
                System.IO.File.WriteAllText(samplePath, "<!DOCTYPE html><html><body><h1>Sample</h1><p>This is a test.</p></body></html>");
            }

            // Process each HTML file
            foreach (string htmlPath in System.IO.Directory.GetFiles(inputFolder, "*.html"))
            {
                // Determine resolution based on file size
                long fileSize = new System.IO.FileInfo(htmlPath).Length;
                int resolution;
                if (fileSize < 100 * 1024) // < 100 KB
                {
                    resolution = 72;
                }
                else if (fileSize < 500 * 1024) // < 500 KB
                {
                    resolution = 150;
                }
                else // >= 500 KB
                {
                    resolution = 300;
                }

                // Load HTML document
                using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlPath))
                {
                    // Configure image save options
                    Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Jpeg);
                    options.HorizontalResolution = resolution;
                    options.VerticalResolution = resolution;

                    // Define output image path
                    string outputPath = System.IO.Path.Combine(outputFolder, System.IO.Path.GetFileNameWithoutExtension(htmlPath) + ".jpg");

                    // Convert HTML to JPEG
                    Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);
                }
            }

            Console.WriteLine("Conversion completed successfully.");
        }
        catch (System.Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}