// Load HTML, generate heading IDs, set ImageRenderingOptions HorizontalResolution to 150, render to PNG, save.

using System;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string htmlPath = "sample.html";
            string outputPath = "output.png";

            // Create a minimal HTML file if it does not exist
            if (!System.IO.File.Exists(htmlPath))
            {
                System.IO.File.WriteAllText(htmlPath,
                    "<html><body><h1>Title</h1><h2>Subtitle</h2></body></html>");
            }

            // Load the HTML document
            var document = new Aspose.Html.HTMLDocument(htmlPath);

            // Generate IDs for heading elements (h1‑h6) if missing
            string[] headingTags = new string[] { "h1", "h2", "h3", "h4", "h5", "h6" };
            int idCounter = 1;
            foreach (var tag in headingTags)
            {
                var collection = document.GetElementsByTagName(tag);
                for (int i = 0; i < collection.Length; i++)
                {
                    var node = collection[i];
                    var element = node as Aspose.Html.HTMLElement;
                    if (element != null && !element.HasAttribute("id"))
                    {
                        element.SetAttribute("id", "heading-" + idCounter);
                        idCounter++;
                    }
                }
            }

            // Configure image rendering options
            var imgOptions = new Aspose.Html.Rendering.Image.ImageRenderingOptions(
                Aspose.Html.Rendering.Image.ImageFormat.Png);
            imgOptions.HorizontalResolution = 150;
            imgOptions.VerticalResolution = 150;

            // Create an image device for PNG output
            var device = new Aspose.Html.Rendering.Image.ImageDevice(imgOptions, outputPath);

            // Render the document to PNG
            document.RenderTo(device);

            Console.WriteLine("Rendered PNG saved to " + outputPath);
        }
        catch (System.Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}