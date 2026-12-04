// For a supplied Markdown document, create a document with heading, paragraph, list, and image inside a list item, then save.

using System;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;
using Aspose.Html;
using Aspose.Html.Converters;
using Aspose.Html.Saving;

class Program
{
    static void Main()
    {
        try
        {
            // Define paths
            string sourcePath = "sample.md";
            string imagePath = "image.png";
            string outputPath = "output.html";

            // Create sample markdown content with heading, paragraph, list, and image inside a list item
            string markdownContent = "# Sample Heading\n\nThis is a paragraph.\n\n- Item 1\n- Item 2 with image ![Alt text](" + imagePath + ")\n- Item 3";

            // Write markdown file
            File.WriteAllText(sourcePath, markdownContent);

            // Create a placeholder image file
            using (Bitmap bmp = new Bitmap(100, 100))
            {
                using (Graphics g = Graphics.FromImage(bmp))
                {
                    g.Clear(Color.LightGray);
                }
                bmp.Save(imagePath, ImageFormat.Png);
            }

            // Convert markdown to HTMLDocument
            HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(sourcePath);

            // Save the resulting HTML document
            HTMLSaveOptions saveOptions = new HTMLSaveOptions();
            document.Save(outputPath, saveOptions);

            Console.WriteLine("Conversion completed successfully. Output saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}