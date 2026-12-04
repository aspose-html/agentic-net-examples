// Set a non-recursive custom font folder, load an HTML file, and convert it to PNG.

namespace Example
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                // Define paths
                string htmlPath = "sample.html";
                string outputPath = "output.png";
                string fontFolder = "custom_fonts";

                // Ensure sample HTML file exists
                if (!System.IO.File.Exists(htmlPath))
                {
                    System.IO.File.WriteAllText(htmlPath, "<!DOCTYPE html><html><head><style>@font-face{font-family:'CustomFont';src:url('custom_fonts/CustomFont.ttf');}</style></head><body><p style='font-family:CustomFont;'>Hello, world!</p></body></html>");
                }

                // Ensure font folder exists (could be empty)
                if (!System.IO.Directory.Exists(fontFolder))
                {
                    System.IO.Directory.CreateDirectory(fontFolder);
                }

                // Configure custom font folder (non-recursive)
                Aspose.Html.Configuration configuration = new Aspose.Html.Configuration();
                Aspose.Html.Services.IUserAgentService userAgentService = (Aspose.Html.Services.IUserAgentService)configuration.GetService(typeof(Aspose.Html.Services.IUserAgentService));
                userAgentService.FontsSettings.SetFontsLookupFolder(fontFolder, false);

                // Load HTML document with configuration
                Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlPath, configuration);

                // Set image save options for PNG
                Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Png);

                // Convert HTML to PNG
                Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);
            }
            catch (System.Exception ex)
            {
                System.Console.WriteLine(ex.Message);
            }
        }
    }
}