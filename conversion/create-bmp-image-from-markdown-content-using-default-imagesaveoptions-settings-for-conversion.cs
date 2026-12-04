// Create a BMP image from Markdown content using default ImageSaveOptions settings for conversion.

class Program
{
    static void Main()
    {
        try
        {
            string outputDir = System.IO.Path.Combine(System.IO.Directory.GetCurrentDirectory(), "Output");
            System.IO.Directory.CreateDirectory(outputDir);
            string outputPath = System.IO.Path.Combine(outputDir, "markdown_image.bmp");

            string markdown = "### Hello, World!\r\n[visit applications](https://products.aspose.app/html/family)";
            byte[] markdownBytes = System.Text.Encoding.UTF8.GetBytes(markdown);

            using (var markdownStream = new System.IO.MemoryStream(markdownBytes))
            {
                var htmlDocument = Aspose.Html.Converters.Converter.ConvertMarkdown(markdownStream, "about:blank");
                using (htmlDocument)
                {
                    var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Bmp);
                    Aspose.Html.Converters.Converter.ConvertHTML(htmlDocument, options, outputPath);
                }
            }

            System.Console.WriteLine("BMP image saved to: " + outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}