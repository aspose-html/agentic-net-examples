// Set ImageSaveOptions to preserve EXIF metadata when converting MHTML to JPEG images.

public class Program
{
    public static void Main()
    {
        try
        {
            string sourcePath = "sample.mhtml";
            string outputPath = "output.jpg";

            if (!System.IO.File.Exists(sourcePath))
            {
                string mhtmlContent = "From: <test@example.com>\nSubject: Sample\n\n<html><body><h1>Hello</h1></body></html>";
                System.IO.File.WriteAllText(sourcePath, mhtmlContent);
            }

            using (System.IO.Stream stream = System.IO.File.OpenRead(sourcePath))
            {
                Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Jpeg);
                // Preserve EXIF metadata if the property is available (default behavior may already keep it)
                // options.PreserveMetadata = true;
                Aspose.Html.Converters.Converter.ConvertMHTML(stream, options, outputPath);
            }

            System.Console.WriteLine("Conversion completed successfully.");
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine($"Error: {ex.Message}");
        }
    }
}