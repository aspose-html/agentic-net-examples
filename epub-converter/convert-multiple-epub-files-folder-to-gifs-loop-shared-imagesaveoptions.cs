// Convert multiple EPUB files in a folder to GIFs using a loop and shared ImageSaveOptions.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputDir = "InputEpubs";
            string outputDir = "OutputGifs";

            System.IO.Directory.CreateDirectory(inputDir);
            System.IO.Directory.CreateDirectory(outputDir);

            var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Gif);

            foreach (string epubFile in System.IO.Directory.GetFiles(inputDir, "*.epub"))
            {
                using (System.IO.FileStream stream = System.IO.File.OpenRead(epubFile))
                {
                    string outputPath = System.IO.Path.Combine(outputDir, System.IO.Path.GetFileNameWithoutExtension(epubFile) + ".gif");
                    Aspose.Html.Converters.Converter.ConvertEPUB(stream, options, outputPath);
                }
            }

            System.Console.WriteLine("EPUB to GIF conversion completed successfully.");
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}