// Instantiate HTMLDocument from a Stream, call Navigate(stream, baseUri) to replace content, and save as final.html.

using System;
using System.IO;
using System.Text;
using Aspose.Html;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare output directory
            string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
            Directory.CreateDirectory(outputDir);
            string outputPath = Path.Combine(outputDir, "final.html");

            // Initial HTML content
            string initialHtml = "<html><body>Old Content</body></html>";
            byte[] initialBytes = Encoding.UTF8.GetBytes(initialHtml);
            using (MemoryStream initialStream = new MemoryStream(initialBytes))
            {
                // Create document from initial stream
                using (HTMLDocument document = new HTMLDocument(initialStream, "about:blank"))
                {
                    // New HTML content to replace the existing one
                    string newHtml = "<html><body>Replaced Content</body></html>";
                    byte[] newBytes = Encoding.UTF8.GetBytes(newHtml);
                    using (MemoryStream newStream = new MemoryStream(newBytes))
                    {
                        newStream.Seek(0, SeekOrigin.Begin);
                        // Replace document content
                        document.Navigate(newStream, "about:blank");
                    }

                    // Save the updated document
                    document.Save(outputPath);
                }
            }

            Console.WriteLine("Document saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}