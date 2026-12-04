// Validate that the GIF file header conforms to the GIF89a specification after conversion.

using System;
using System.IO;
using System.Text;
using Aspose.Html;
using Aspose.Html.Saving;
using Aspose.Html.Rendering.Image;
using Aspose.Html.Converters;

class Program
{
    static void Main()
    {
        try
        {
            // Define file paths
            string htmlPath = "sample.html";
            string outputPath = "output.gif";

            // Create a minimal HTML file with a canvas drawing
            string htmlContent = "<!DOCTYPE html><html><body>" +
                                 "<canvas id='c' width='100' height='100'></canvas>" +
                                 "<script>" +
                                 "var canvas = document.getElementById('c');" +
                                 "var ctx = canvas.getContext('2d');" +
                                 "ctx.fillStyle = 'red';" +
                                 "ctx.fillRect(10, 10, 80, 80);" +
                                 "</script>" +
                                 "</body></html>";
            File.WriteAllText(htmlPath, htmlContent);

            // Load the HTML document
            HTMLDocument document = new HTMLDocument(htmlPath);

            // Set up GIF conversion options
            ImageSaveOptions options = new ImageSaveOptions(ImageFormat.Gif);

            // Convert HTML to GIF
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);

            // Validate GIF header (should be "GIF89a")
            using (FileStream stream = File.OpenRead(outputPath))
            {
                byte[] header = new byte[6];
                int bytesRead = stream.Read(header, 0, header.Length);
                if (bytesRead < header.Length)
                {
                    Console.WriteLine("Failed to read GIF header.");
                    return;
                }

                string headerString = Encoding.ASCII.GetString(header);
                if (headerString == "GIF89a")
                {
                    Console.WriteLine("GIF header is valid (GIF89a).");
                }
                else
                {
                    Console.WriteLine($"Invalid GIF header: \"{headerString}\"");
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}