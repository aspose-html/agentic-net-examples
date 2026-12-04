// Implement logging of input EPUB metadata before conversion to assist in troubleshooting output GIF issues.

using System;
using System.IO;
using Aspose.Html.Saving;
using Aspose.Html.Rendering.Image;
using Aspose.Html.Converters;

class Program
{
    static void Main()
    {
        try
        {
            // Define input EPUB and output GIF paths
            string inputPath = "sample.epub";
            string outputPath = "output.gif";

            // Log EPUB file metadata
            FileInfo fileInfo = new FileInfo(inputPath);
            Console.WriteLine("EPUB Metadata:");
            Console.WriteLine($"  Full Path: {fileInfo.FullName}");
            Console.WriteLine($"  Size (bytes): {fileInfo.Length}");
            Console.WriteLine($"  Created: {fileInfo.CreationTime}");
            Console.WriteLine($"  Last Modified: {fileInfo.LastWriteTime}");

            // Open the EPUB file stream
            using (FileStream epubStream = File.OpenRead(inputPath))
            {
                // Configure image save options for GIF
                ImageSaveOptions options = new ImageSaveOptions(ImageFormat.Gif);
                options.UseAntialiasing = true;

                // Convert EPUB to GIF
                Aspose.Html.Converters.Converter.ConvertEPUB(epubStream, options, outputPath);
            }

            Console.WriteLine($"Conversion completed. GIF saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}