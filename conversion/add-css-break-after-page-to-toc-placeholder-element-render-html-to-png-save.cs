// Add CSS style "break-after: page" to TOC placeholder element, then render HTML to PNG and save as toc_break.png.

using System;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Sample HTML with a TOC placeholder element
            string htmlContent = "<html><body><div id='toc'>Table of Contents</div><p>Content page 1</p></body></html>";

            // Load HTML from string
            var htmlDocument = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Find the TOC placeholder element by its id
            var tocElement = htmlDocument.GetElementById("toc");
            if (tocElement != null)
            {
                // Add CSS style "break-after: page"
                tocElement.SetAttribute("style", "break-after: page;");
            }

            // Set up image rendering options for PNG output
            var imgOptions = new Aspose.Html.Rendering.Image.ImageRenderingOptions();
            imgOptions.Format = Aspose.Html.Rendering.Image.ImageFormat.Png;

            // Create image device with output file path
            var imgDevice = new Aspose.Html.Rendering.Image.ImageDevice(imgOptions, "toc_break.png");

            // Render HTML to PNG
            htmlDocument.RenderTo(imgDevice);
        }
        catch (Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}