// Convert HTML to PNG while enabling antialiasing to improve vector shape rendering.

using System;
using System.IO;

public class Program
{
    public static void Main()
    {
        try
        {
            string documentPath = "sample.html";
            string outputPath = "output.png";

            if (!File.Exists(documentPath))
            {
                File.WriteAllText(documentPath, "<html><body><svg width=\"200\" height=\"200\"><rect width=\"200\" height=\"200\" style=\"fill:blue;stroke:black;stroke-width:5;\"/></svg></body></html>");
            }

            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(documentPath);

            Aspose.Html.Rendering.Image.ImageRenderingOptions opt = new Aspose.Html.Rendering.Image.ImageRenderingOptions();
            opt.UseAntialiasing = true;

            Aspose.Html.Rendering.Image.ImageDevice device = new Aspose.Html.Rendering.Image.ImageDevice(opt, outputPath);

            document.RenderTo(device);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}