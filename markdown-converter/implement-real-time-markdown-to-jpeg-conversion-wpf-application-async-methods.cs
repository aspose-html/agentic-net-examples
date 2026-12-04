// Implement real‑time conversion of Markdown to JPEG within a WPF application using async methods.

using System;
using System.IO;
using System.Threading.Tasks;

class Program
{
    static async Task Main(string[] args)
    {
        try
        {
            // Define input markdown file and output JPEG path
            string sourcePath = "sample.md";
            string savePath = "output.jpg";

            // Sample markdown content
            string markdown = "# Hello World\nThis is a **markdown** sample converted to JPEG.";

            // Write markdown content to file
            File.WriteAllText(sourcePath, markdown);

            // Convert markdown to HTMLDocument asynchronously
            Aspose.Html.HTMLDocument document = await Task.Run(() =>
                Aspose.Html.Converters.Converter.ConvertMarkdown(sourcePath));

            // Configure image save options for JPEG
            var options = new Aspose.Html.Saving.ImageSaveOptions(
                Aspose.Html.Rendering.Image.ImageFormat.Jpeg);
            options.UseAntialiasing = true;
            options.HorizontalResolution = 300;
            options.VerticalResolution = 300;

            // Convert HTMLDocument to JPEG asynchronously
            await Task.Run(() =>
                Aspose.Html.Converters.Converter.ConvertHTML(document, options, savePath));

            // Clean up
            document.Dispose();

            Console.WriteLine($"Markdown has been converted to JPEG successfully: {Path.GetFullPath(savePath)}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}