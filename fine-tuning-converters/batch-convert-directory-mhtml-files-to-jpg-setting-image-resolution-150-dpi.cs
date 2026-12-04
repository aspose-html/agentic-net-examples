// Batch convert a directory of MHTML files to JPG, setting each image resolution to 150 DPI.

public class Program
{
    public static void Main(string[] args)
    {
        try
        {
            string inputDir = "InputMhtml";
            string outputDir = "OutputJpg";
            System.IO.Directory.CreateDirectory(inputDir);
            System.IO.Directory.CreateDirectory(outputDir);
            foreach (string filePath in System.IO.Directory.GetFiles(inputDir, "*.mhtml"))
            {
                try
                {
                    using (System.IO.Stream stream = System.IO.File.OpenRead(filePath))
                    {
                        var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Jpeg);
                        options.HorizontalResolution = 150;
                        options.VerticalResolution = 150;
                        options.BackgroundColor = System.Drawing.Color.Beige;
                        options.PageSetup.AnyPage = new Aspose.Html.Drawing.Page()
                        {
                            Size = new Aspose.Html.Drawing.Size(
                                Aspose.Html.Drawing.Length.FromPixels(800),
                                Aspose.Html.Drawing.Length.FromPixels(600))
                        };
                        string outputFileName = System.IO.Path.GetFileNameWithoutExtension(filePath) + ".jpg";
                        string outputPath = System.IO.Path.Combine(outputDir, outputFileName);
                        Aspose.Html.Converters.Converter.ConvertMHTML(stream, options, outputPath);
                        System.Console.WriteLine($"Converted '{filePath}' to '{outputPath}'.");
                    }
                }
                catch (System.Exception ex)
                {
                    System.Console.WriteLine($"Error converting '{filePath}': {ex.Message}");
                }
            }
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine($"Fatal error: {ex.Message}");
        }
    }
}