// Load HTML from a stream via Navigate(Stream, string) and write the count of elements matching a CSS selector to a text file.

using System;
using System.IO;
using System.Text;
using System.Threading;
using Aspose.Html;
using Aspose.Html.Dom;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Prepare sample HTML content
            string htmlContent = "<html><body><div class='item'>One</div><div class='item'>Two</div></body></html>";
            byte[] htmlBytes = Encoding.UTF8.GetBytes(htmlContent);
            using (MemoryStream htmlStream = new MemoryStream(htmlBytes))
            {
                // Create an empty HTML document and navigate using the stream
                using (HTMLDocument document = new HTMLDocument())
                {
                    document.Navigate(htmlStream, "about:blank", CancellationToken.None);

                    // Select elements matching the CSS selector
                    Aspose.Html.Collections.NodeList matchingElements = document.QuerySelectorAll(".item");
                    int count = matchingElements.Length;

                    // Prepare output directory and file
                    string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
                    Directory.CreateDirectory(outputDir);
                    string outputPath = Path.Combine(outputDir, "count.txt");

                    // Write the count to the text file
                    File.WriteAllText(outputPath, count.ToString());
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}