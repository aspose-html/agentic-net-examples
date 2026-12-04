// Convert a Markdown file with embedded images to a PNG ensuring images are rendered correctly through an intermediate HTMLDocument.

using System;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Define file paths
            string markdownPath = "sample.md";
            string imagePath = "image.png";
            string outputPath = "output.png";

            // Create a simple PNG image
            using (Bitmap bitmap = new Bitmap(200, 200))
            {
                using (Graphics graphics = Graphics.FromImage(bitmap))
                {
                    graphics.Clear(Color.Blue);
                }
                bitmap.Save(imagePath, System.Drawing.Imaging.ImageFormat.Png);
            }

            // Write markdown content with an embedded image
            string markdownContent = "# Sample Markdown\n\n" +
                                     "This is a sample markdown file with an embedded image.\n\n" +
                                     "![Sample Image](" + imagePath + ")\n";
            File.WriteAllText(markdownPath, markdownContent);

            // Convert markdown to HTMLDocument
            Aspose.Html.HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(markdownPath);

            // Set up image save options for PNG format
            Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Png);

            // Convert HTMLDocument to PNG
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);

            Console.WriteLine("Markdown has been converted to PNG successfully.");
            Console.WriteLine("Output file: " + Path.GetFullPath(outputPath));
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}