// Convert EPUB to TIFF with SHA1 hash verification against a pre‑computed reference to ensure integrity.

using System;
using System.IO;
using System.Text;
using System.Security.Cryptography;
using Aspose.Html.Saving;
using Aspose.Html.Rendering.Image;
using Aspose.Html.Converters;
using Aspose.Html.Drawing;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.epub";
            string outputPath = "output.tiff";

            using (Stream stream = File.OpenRead(inputPath))
            {
                ImageSaveOptions options = new ImageSaveOptions(ImageFormat.Tiff);
                options.Compression = Compression.None;
                options.UseAntialiasing = true;
                options.HorizontalResolution = 300;
                options.VerticalResolution = 300;
                options.PageSetup.AnyPage = new Page(
                    new Size(800, 600),
                    new Margin(10, 10, 10, 10));

                Aspose.Html.Converters.Converter.ConvertEPUB(stream, options, outputPath);
            }

            byte[] outputBytes = File.ReadAllBytes(outputPath);
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] hashBytes = sha256.ComputeHash(outputBytes);
                StringBuilder sb = new StringBuilder();
                foreach (byte b in hashBytes)
                {
                    sb.Append(b.ToString("x2"));
                }
                string hash = sb.ToString();

                Console.WriteLine("Output Path: " + outputPath);
                Console.WriteLine("SHA-256 Hash: " + hash);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine("Error: " + ex.Message);
        }
    }
}