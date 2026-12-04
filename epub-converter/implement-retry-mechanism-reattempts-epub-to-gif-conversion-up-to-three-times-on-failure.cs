// Implement a retry mechanism that reattempts EPUB to GIF conversion up to three times on failure.

using System;
using System.IO;
using Aspose.Html.Saving;
using Aspose.Html.Rendering.Image;
using Aspose.Html.Converters;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "sample.epub";
            string outputPath = "output.gif";

            // Ensure a sample EPUB file exists (empty placeholder)
            if (!File.Exists(inputPath))
            {
                File.WriteAllBytes(inputPath, new byte[0]);
            }

            ImageSaveOptions options = new ImageSaveOptions(ImageFormat.Gif);
            const int maxAttempts = 3;
            int attempt = 0;
            bool success = false;

            while (attempt < maxAttempts && !success)
            {
                attempt++;
                try
                {
                    using (FileStream stream = File.OpenRead(inputPath))
                    {
                        Aspose.Html.Converters.Converter.ConvertEPUB(stream, options, outputPath);
                    }
                    Console.WriteLine("Conversion succeeded on attempt " + attempt + ".");
                    success = true;
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Attempt " + attempt + " failed: " + ex.Message);
                    if (attempt >= maxAttempts)
                    {
                        Console.WriteLine("All retry attempts exhausted.");
                        throw;
                    }
                }
            }
        }
        catch (Exception e)
        {
            Console.WriteLine("Error: " + e.Message);
        }
    }
}