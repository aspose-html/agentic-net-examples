// Navigate to new content from a Stream with base URI using Navigate and save as navigated_stream.html.

using System;
using System.IO;
using System.Text;
using System.Threading;

class Program
{
    static void Main()
    {
        try
        {
            string html = "<html><head><base href=\"https://example.com/\"/></head><body><a href=\"page.html\">Link</a></body></html>";
            string baseUrl = "https://example.com/";
            byte[] bytes = Encoding.UTF8.GetBytes(html);
            using (MemoryStream stream = new MemoryStream(bytes))
            {
                using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument("about:blank"))
                {
                    document.Navigate(stream, baseUrl, CancellationToken.None);
                    string outputPath = "navigated_stream.html";
                    document.Save(outputPath);
                    Console.WriteLine($"Document saved to {outputPath}");
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}