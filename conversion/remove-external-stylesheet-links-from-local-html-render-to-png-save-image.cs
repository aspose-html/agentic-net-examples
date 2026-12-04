// Remove external stylesheet link elements from supplied local HTML, render the edited document to PNG, and save the image.

using System;
using System.IO;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Input and output paths
            string inputPath = "sample.html";
            string tempPath = "modified.html";
            string outputPath = "result.png";

            // Create a minimal sample HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = @"<!DOCTYPE html>
<html>
<head>
    <link rel=""stylesheet"" href=""styles.css"">
    <title>Test</title>
</head>
<body>
    <h1>Hello, World!</h1>
    <p>This is a sample page.</p>
</body>
</html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document
            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath))
            {
                // Remove external stylesheet link elements
                Aspose.Html.Collections.HTMLCollection links = document.GetElementsByTagName("link");
                for (int i = links.Length - 1; i >= 0; i--)
                {
                    Aspose.Html.Dom.Element link = (Aspose.Html.Dom.Element)links[i];
                    string rel = link.GetAttribute("rel");
                    if (!string.IsNullOrEmpty(rel) && rel.Equals("stylesheet", StringComparison.OrdinalIgnoreCase))
                    {
                        if (link.ParentNode != null)
                        {
                            link.ParentNode.RemoveChild(link);
                        }
                    }
                }

                // Save the edited document to a temporary file
                document.Save(tempPath);
            }

            // Prepare image save options for PNG
            Aspose.Html.Saving.ImageSaveOptions imgOptions = new Aspose.Html.Saving.ImageSaveOptions();
            imgOptions.Format = Aspose.Html.Rendering.Image.ImageFormat.Png;

            // Convert the edited HTML to PNG
            Aspose.Html.Converters.Converter.ConvertHTML(tempPath, imgOptions, outputPath);

            Console.WriteLine("Image saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}