// Convert a large Markdown file to BMP format using streaming to avoid high memory consumption.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.md";
            string outputPath = "output.bmp";

            // Create a sample markdown file if it does not exist
            if (!System.IO.File.Exists(inputPath))
            {
                System.IO.File.WriteAllText(inputPath, "# Sample Markdown\n\nThis is a **test** markdown file.");
            }

            // Open the markdown file as a stream to avoid loading the whole file into memory
            using (System.IO.Stream markdownStream = System.IO.File.OpenRead(inputPath))
            {
                // Convert Markdown stream to an HTMLDocument
                var htmlDoc = Aspose.Html.Converters.Converter.ConvertMarkdown(markdownStream, "about:blank");

                // Configure image save options for BMP format
                var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Bmp);

                // Convert the HTMLDocument to a BMP image file (streaming output)
                Aspose.Html.Converters.Converter.ConvertHTML(htmlDoc, options, outputPath);
            }

            Console.WriteLine("Conversion completed. BMP saved to: " + System.IO.Path.GetFullPath(outputPath));
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine("Error: " + ex.Message);
        }
    }
}