// Load HTML, generate heading IDs, set AnyPage size, render to JPEG with ScaleToPage flags, save.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Dom;
using Aspose.Html.Rendering.Image;
using Aspose.Html.Drawing;
using Aspose.Html.Rendering;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output paths
            string htmlPath = "sample.html";
            string outputPath = "output.jpg";

            // Create a minimal HTML file if it does not exist
            if (!File.Exists(htmlPath))
            {
                string sampleHtml = @"<!DOCTYPE html>
<html>
<head><title>Sample</title></head>
<body>
<h1>Title</h1>
<h2>Section</h2>
<p>Some content.</p>
<h3>Subsection</h3>
</body>
</html>";
                File.WriteAllText(htmlPath, sampleHtml);
            }

            // Load the HTML document
            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlPath))
            {
                // Generate IDs for heading elements (h1-h6) if missing
                string[] headingTags = new[] { "h1", "h2", "h3", "h4", "h5", "h6" };
                foreach (string tag in headingTags)
                {
                    Aspose.Html.Collections.HTMLCollection headings = document.GetElementsByTagName(tag);
                    for (int i = 0; i < headings.Length; i++)
                    {
                        var element = headings[i] as Aspose.Html.Dom.Element;
                        if (element != null && !element.HasAttribute("id"))
                        {
                            string generatedId = tag + "_" + (i + 1);
                            element.SetAttribute("id", generatedId);
                        }
                    }
                }

                // Configure image rendering options
                Aspose.Html.Rendering.Image.ImageRenderingOptions options = new Aspose.Html.Rendering.Image.ImageRenderingOptions(Aspose.Html.Rendering.Image.ImageFormat.Jpeg);
                options.PageSetup.PageLayoutOptions = Aspose.Html.Rendering.PageLayoutOptions.ScaleToPageWidth | Aspose.Html.Rendering.PageLayoutOptions.ScaleToPageHeight;
                options.PageSetup.AnyPage = new Aspose.Html.Drawing.Page(new Aspose.Html.Drawing.Size(800, 600));

                // Create image device and render
                Aspose.Html.Rendering.Image.ImageDevice device = new Aspose.Html.Rendering.Image.ImageDevice(options, outputPath);
                document.RenderTo(device);
            }

            Console.WriteLine("HTML rendered to JPEG successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}