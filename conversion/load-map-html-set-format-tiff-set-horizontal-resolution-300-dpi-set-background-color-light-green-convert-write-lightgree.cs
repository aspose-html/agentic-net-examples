// Load map.html using HTMLDocument, set format to TIFF, set HorizontalResolution to 300 DPI, set BackgroundColor to LightGreen, convert and write lightgreen_300.tiff.

public class Program
{
    public static void Main()
    {
        try
        {
            // Ensure the input HTML file exists
            string documentPath = "map.html";
            if (!System.IO.File.Exists(documentPath))
            {
                System.IO.File.WriteAllText(documentPath, "<html><body><h1>Map</h1><p>Sample map content.</p></body></html>");
            }

            // Output file path
            string savePath = "lightgreen_300.tiff";

            // Load the HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(documentPath);

            // Configure image save options for TIFF
            Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Tiff);
            options.Compression = Aspose.Html.Rendering.Image.Compression.None;
            options.BackgroundColor = System.Drawing.Color.LightGreen;
            options.HorizontalResolution = 300;
            options.VerticalResolution = 300;

            // Convert HTML to TIFF
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, savePath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}