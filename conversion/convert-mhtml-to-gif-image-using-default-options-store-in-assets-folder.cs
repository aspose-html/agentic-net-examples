// Convert MHTML to GIF image using default ImageSaveOptions and store the result in the project"s assets folder.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Define input MHTML file path
            string inputPath = "input.mhtml";

            // Create a minimal MHTML file if it does not exist
            if (!System.IO.File.Exists(inputPath))
            {
                string mhtmlContent = 
                    "From: <Saved by Aspose>\r\n" +
                    "Subject: Test\r\n" +
                    "MIME-Version: 1.0\r\n" +
                    "Content-Type: multipart/related; boundary=\"----=_NextPart_000_0000\"\r\n\r\n" +
                    "------=_NextPart_000_0000\r\n" +
                    "Content-Type: text/html; charset=\"utf-8\"\r\n\r\n" +
                    "<html><body><h1>Hello, MHTML!</h1></body></html>\r\n" +
                    "------=_NextPart_000_0000--";
                System.IO.File.WriteAllText(inputPath, mhtmlContent);
            }

            // Ensure assets folder exists
            string assetsFolder = "assets";
            System.IO.Directory.CreateDirectory(assetsFolder);

            // Define output GIF path
            string outputPath = System.IO.Path.Combine(assetsFolder, "output.gif");

            // Open MHTML file stream
            using (System.IO.Stream stream = System.IO.File.OpenRead(inputPath))
            {
                // Create default ImageSaveOptions for GIF
                Aspose.Html.Saving.ImageSaveOptions options = 
                    new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Gif);

                // Perform conversion
                Aspose.Html.Converters.Converter.ConvertMHTML(stream, options, outputPath);
            }

            System.Console.WriteLine("MHTML successfully converted to GIF at: " + outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error during conversion: " + ex.Message);
        }
    }
}