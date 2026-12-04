// Load HTML, collect headings, generate IDs, set AnyPage custom size, render to PNG with FitToContentWidth, save.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output paths
            string htmlPath = "sample.html";
            string outputPath = "output.png";

            // Create a minimal HTML file if it does not exist
            if (!System.IO.File.Exists(htmlPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Title</h1><h2>Section</h2><p>Paragraph.</p></body></html>";
                System.IO.File.WriteAllText(htmlPath, sampleHtml);
            }

            // Load the HTML document
            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlPath))
            {
                // Collect all heading elements (h1–h6) and assign IDs if missing
                for (int level = 1; level <= 6; level++)
                {
                    string tagName = "h" + level;
                    Aspose.Html.Collections.HTMLCollection headings = document.GetElementsByTagName(tagName);
                    for (int i = 0; i < headings.Length; i++)
                    {
                        Aspose.Html.HTMLElement heading = headings[i] as Aspose.Html.HTMLElement;
                        if (heading != null)
                        {
                            if (string.IsNullOrEmpty(heading.GetAttribute("id")))
                            {
                                // Simple generated ID based on tag and index
                                string generatedId = tagName + "_" + i;
                                heading.SetAttribute("id", generatedId);
                            }
                        }
                    }
                }

                // Configure image rendering options
                Aspose.Html.Rendering.Image.ImageRenderingOptions options =
                    new Aspose.Html.Rendering.Image.ImageRenderingOptions(Aspose.Html.Rendering.Image.ImageFormat.Png);
                options.PageSetup.PageLayoutOptions = Aspose.Html.Rendering.PageLayoutOptions.FitToContentWidth;

                // Set custom page size (e.g., 800x600 pixels)
                Aspose.Html.Drawing.Size pageSize = new Aspose.Html.Drawing.Size(
                    Aspose.Html.Drawing.Unit.FromPixels(800),
                    Aspose.Html.Drawing.Unit.FromPixels(600));
                options.PageSetup.AnyPage = new Aspose.Html.Drawing.Page(pageSize);

                // Render the document to PNG
                Aspose.Html.Rendering.Image.ImageDevice device =
                    new Aspose.Html.Rendering.Image.ImageDevice(options, outputPath);
                document.RenderTo(device);
            }

            System.Console.WriteLine("Rendering completed. Output saved to " + outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}