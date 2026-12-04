// Attach an OnReadyStateChange handler, invoke Navigate, wait for ReadyState complete, and save to readystate.svg.

using System;
using System.IO;
using System.Threading;
using Aspose.Html;

class Program
{
    static void Main()
    {
        try
        {
            string url = "https://example.com";
            string outputPath = "readystate.svg";

            using (AutoResetEvent resetEvent = new AutoResetEvent(false))
            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument())
            {
                string htmlResult = string.Empty;
                document.OnReadyStateChange += (sender, e) =>
                {
                    if (document.ReadyState == "complete")
                    {
                        htmlResult = document.DocumentElement != null ? document.DocumentElement.OuterHTML : string.Empty;
                        resetEvent.Set();
                    }
                };
                document.Navigate(url);
                resetEvent.WaitOne();

                File.WriteAllText(outputPath, htmlResult);
                Console.WriteLine($"Document saved to '{outputPath}'.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}