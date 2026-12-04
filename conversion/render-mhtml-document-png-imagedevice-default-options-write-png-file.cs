// Render an MHTML document to PNG using ImageDevice with default options and write the PNG file.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output paths
            string inputPath = "sample.mhtml";
            string outputPath = "output.png";

            // Create a minimal MHTML file if it does not exist
            if (!System.IO.File.Exists(inputPath))
            {
                string minimalMhtml = "<html><body><h1>Hello MHTML</h1></body></html>";
                System.IO.File.WriteAllText(inputPath, minimalMhtml);
            }

            // Open the MHTML file as a stream
            using (System.IO.Stream stream = System.IO.File.OpenRead(inputPath))
            {
                // Create default image rendering options
                var renderingOptions = new Aspose.Html.Rendering.Image.ImageRenderingOptions();

                // Create an image device for PNG output
                var device = new Aspose.Html.Rendering.Image.ImageDevice(renderingOptions, outputPath);

                // Render the MHTML content to the image device
                var renderer = new Aspose.Html.Rendering.MhtmlRenderer();
                renderer.Render(device, stream);
            }

            Console.WriteLine("MHTML has been rendered to PNG successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}