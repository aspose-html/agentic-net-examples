// Convert Markdown to HTML and then use the HTMLDocument API to render it as a BMP image.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string outputDir = System.IO.Path.Combine(System.Environment.CurrentDirectory, "Output");
            System.IO.Directory.CreateDirectory(outputDir);

            string markdownContent = "### Hello, World!\r\n[visit applications](https://products.aspose.app/html/family)";
            string markdownPath = System.IO.Path.Combine(outputDir, "sample.md");
            System.IO.File.WriteAllText(markdownPath, markdownContent);

            using (Aspose.Html.HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(markdownPath))
            {
                Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Bmp);
                string imagePath = System.IO.Path.Combine(outputDir, "output.bmp");
                Aspose.Html.Converters.Converter.ConvertHTML(document, options, imagePath);
                Console.WriteLine("Conversion completed. Image saved to: " + imagePath);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}