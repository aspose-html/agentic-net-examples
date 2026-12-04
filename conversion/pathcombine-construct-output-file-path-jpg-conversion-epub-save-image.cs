// Use Path.Combine to construct the output file path for JPG conversion of an EPUB, then save the image.

class Program
{
    static void Main()
    {
        try
        {
            string baseDir = System.AppDomain.CurrentDomain.BaseDirectory;
            string dataDir = System.IO.Path.Combine(baseDir, "Data");
            string outputDir = System.IO.Path.Combine(baseDir, "Output");
            System.IO.Directory.CreateDirectory(dataDir);
            System.IO.Directory.CreateDirectory(outputDir);

            string epubPath = System.IO.Path.Combine(dataDir, "sample.epub");
            if (!System.IO.File.Exists(epubPath))
            {
                // Create an empty placeholder EPUB file (conversion will fail gracefully if unsupported)
                System.IO.File.WriteAllBytes(epubPath, new byte[0]);
            }

            using (System.IO.FileStream stream = System.IO.File.OpenRead(epubPath))
            {
                Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Jpeg);
                string outputPath = System.IO.Path.Combine(outputDir, "output.jpg");
                Aspose.Html.Converters.Converter.ConvertEPUB(stream, options, outputPath);
                System.Console.WriteLine("EPUB converted to JPEG: " + outputPath);
            }
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}