// Convert Markdown to JPEG with antialiasing enabled and a dark teal background via ImageSaveOptions through an intermediate HTMLDocument.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare markdown source file
            string sourcePath = "sample.md";
            string markdownContent = "# Sample Title\n\nThis is a **markdown** document converted to JPEG.";
            System.IO.File.WriteAllText(sourcePath, markdownContent);

            // Convert markdown to HTMLDocument
            Aspose.Html.HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(sourcePath);

            // Configure image save options
            Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Jpeg);
            options.UseAntialiasing = true;
            options.HorizontalResolution = 300;
            options.VerticalResolution = 300;
            options.BackgroundColor = System.Drawing.Color.FromArgb(0, 64, 64); // dark teal

            // Convert HTMLDocument to JPEG
            string savePath = "output.jpg";
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, savePath);

            Console.WriteLine("Markdown successfully converted to JPEG: " + savePath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}