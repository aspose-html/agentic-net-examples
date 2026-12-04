// Perform asynchronous HTML document creation from a URL, and write the resulting content to a file.

using System;
using System.IO;
using System.Threading;
using Aspose.Html;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string url = "https://example.com";
            string outputPath = "output.html";

            using (AutoResetEvent resetEvent = new AutoResetEvent(false))
            using (HTMLDocument document = new HTMLDocument())
            {
                string htmlResult = string.Empty;
                document.OnReadyStateChange += (sender, e) =>
                {
                    if (document.ReadyState == "complete")
                    {
                        htmlResult = document.DocumentElement != null ? document.DocumentElement.TextContent : string.Empty;
                        resetEvent.Set();
                    }
                };
                document.Navigate(url);
                resetEvent.WaitOne();

                File.WriteAllText(outputPath, htmlResult);
                Console.WriteLine($"HTML content saved to: {outputPath}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}