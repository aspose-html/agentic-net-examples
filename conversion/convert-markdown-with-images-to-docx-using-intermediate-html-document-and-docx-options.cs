// Convert a Markdown file with images to DOCX by rendering an intermediate HTMLDocument with DOCX options.

using System;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;
using Aspose.Html.Converters;
using Aspose.Html.Saving;
using Aspose.Html;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare output directory
            string outputDir = Path.Combine(Environment.CurrentDirectory, "Output");
            Directory.CreateDirectory(outputDir);

            // Create sample markdown file with an image reference
            string sourcePath = Path.Combine(outputDir, "document.md");
            string markdownContent = "# Sample Document\n\nThis is a sample markdown with an image.\n\n![Alt text](image.png)";
            File.WriteAllText(sourcePath, markdownContent);

            // Create a placeholder image file referenced in the markdown
            string imagePath = Path.Combine(outputDir, "image.png");
            using (Bitmap bmp = new Bitmap(100, 100))
            {
                using (Graphics g = Graphics.FromImage(bmp))
                {
                    g.Clear(Color.Red);
                }
                bmp.Save(imagePath, ImageFormat.Png);
            }

            // Convert Markdown to HTMLDocument
            Aspose.Html.HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(sourcePath);

            // Prepare DOCX save options (default settings)
            Aspose.Html.Saving.DocSaveOptions options = new Aspose.Html.Saving.DocSaveOptions();

            // Define output DOCX path
            string savePath = Path.Combine(outputDir, "document-output.docx");

            // Convert HTMLDocument to DOCX
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, savePath);

            Console.WriteLine("Conversion completed successfully.");
            Console.WriteLine("Markdown file: " + sourcePath);
            Console.WriteLine("DOCX output: " + savePath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}