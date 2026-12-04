// Validate that the generated GIF file exists and has a non-zero file size after conversion.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string htmlPath = "sample.html";
            string outputPath = "output.gif";

            // Create a minimal HTML file if it does not exist
            if (!System.IO.File.Exists(htmlPath))
            {
                System.IO.File.WriteAllText(htmlPath, "<html><body><h1>Hello World</h1></body></html>");
            }

            // Load the HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlPath);

            // Set up GIF conversion options
            Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Gif);

            // Perform the conversion
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);

            // Validate the generated GIF file
            if (System.IO.File.Exists(outputPath))
            {
                long fileSize = new System.IO.FileInfo(outputPath).Length;
                if (fileSize > 0)
                {
                    Console.WriteLine("GIF conversion succeeded. File size: " + fileSize + " bytes.");
                }
                else
                {
                    Console.WriteLine("GIF file was created but is empty.");
                }
            }
            else
            {
                Console.WriteLine("GIF file was not created.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}