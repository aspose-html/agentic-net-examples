// Render populated HTML document to PNG image using HTMLDocument.RenderTo and save the image file.

public class Program
{
    public static void Main()
    {
        try
        {
            string htmlContent = "<html><body><h1>Hello, Aspose.HTML!</h1></body></html>";
            string baseUri = "about:blank";
            var htmlDocument = new Aspose.Html.HTMLDocument(htmlContent, baseUri);
            string outputPath = "output.png";
            var imgOptions = new Aspose.Html.Rendering.Image.ImageRenderingOptions();
            var imgDevice = new Aspose.Html.Rendering.Image.ImageDevice(imgOptions, outputPath);
            htmlDocument.RenderTo(imgDevice);
            System.Console.WriteLine("Image saved to " + outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}