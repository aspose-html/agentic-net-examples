// Generate a BMP image from HTML with antialiasing disabled for faster rendering.

namespace Example
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                // Input HTML file path
                string documentPath = "input.html";
                // Output BMP file path
                string savePath = "output.bmp";

                // Create a minimal HTML file if it does not exist
                if (!System.IO.File.Exists(documentPath))
                {
                    string htmlContent = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello, Aspose.HTML!</h1></body></html>";
                    System.IO.File.WriteAllText(documentPath, htmlContent);
                }

                // Load the HTML document
                Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(documentPath);

                // Configure image save options for BMP with antialiasing disabled
                Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Bmp);
                options.UseAntialiasing = false;
                options.HorizontalResolution = 96;
                options.VerticalResolution = 96;
                options.BackgroundColor = System.Drawing.Color.Beige;

                // Convert HTML to BMP image
                Aspose.Html.Converters.Converter.ConvertHTML(document, options, savePath);

                System.Console.WriteLine("Conversion completed. BMP saved to " + savePath);
            }
            catch (System.Exception ex)
            {
                System.Console.WriteLine("Error: " + ex.Message);
            }
        }
    }
}