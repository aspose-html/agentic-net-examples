// Create a custom ImageDevice, render HTML, and write the resulting PNG to a memory stream.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string htmlContent = "<html><body><h1>Hello, Aspose.HTML!</h1></body></html>";
            using (var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank"))
            {
                var renderingOptions = new Aspose.Html.Rendering.Image.ImageRenderingOptions();
                renderingOptions.Format = Aspose.Html.Rendering.Image.ImageFormat.Png;

                using (var memoryStream = new System.IO.MemoryStream())
                {
                    using (var imageDevice = new Aspose.Html.Rendering.Image.ImageDevice(renderingOptions, memoryStream))
                    {
                        new Aspose.Html.Rendering.HtmlRenderer().Render(imageDevice, document);
                    }

                    memoryStream.Position = 0;

                    // Optional: write the PNG to a file for verification
                    using (var fileStream = System.IO.File.Create("output.png"))
                    {
                        memoryStream.CopyTo(fileStream);
                    }

                    System.Console.WriteLine("PNG rendered to memory stream. Size: {0} bytes", memoryStream.Length);
                }
            }
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}