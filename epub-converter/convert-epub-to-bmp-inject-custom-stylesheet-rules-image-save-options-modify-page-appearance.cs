// Convert EPUB to BMP and inject custom stylesheet rules through ImageSaveOptions to modify page appearance.

public class Program
{
    public static void Main()
    {
        try
        {
            // Input EPUB file and output BMP file paths
            string inputPath = "sample.epub";
            string outputPath = "output.bmp";

            // Create a minimal sample EPUB file if it does not exist
            if (!System.IO.File.Exists(inputPath))
            {
                System.IO.File.WriteAllBytes(inputPath, new byte[0]);
            }

            // Open the EPUB file as a stream
            using (System.IO.Stream stream = System.IO.File.OpenRead(inputPath))
            {
                // Configure image save options for BMP output
                Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Bmp);
                options.UseAntialiasing = true;
                options.HorizontalResolution = 400;
                options.VerticalResolution = 400;
                options.BackgroundColor = System.Drawing.Color.AliceBlue;
                options.Css.MediaType = Aspose.Html.Rendering.MediaType.Print;

                // Create configuration and inject a custom stylesheet
                Aspose.Html.Configuration configuration = new Aspose.Html.Configuration();
                Aspose.Html.Services.IUserAgentService userAgent = (Aspose.Html.Services.IUserAgentService)configuration.GetService(typeof(Aspose.Html.Services.IUserAgentService));
                userAgent.UserStyleSheet = "body { background-color: lightgray; }";

                // Perform the conversion from EPUB to BMP
                Aspose.Html.Converters.Converter.ConvertEPUB(stream, configuration, options, outputPath);
            }

            System.Console.WriteLine("EPUB successfully converted to BMP.");
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Conversion failed: " + ex.Message);
        }
    }
}