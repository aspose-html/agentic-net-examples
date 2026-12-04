// Create a document, add a meta refresh tag with 5‑second delay, and test automatic reload.

using System;
using System.Text;
using System.Threading;
using Aspose.Html;

class Program
{
    static void Main()
    {
        try
        {
            // HTML content with a meta refresh tag (5‑second delay)
            string htmlContent = "<!DOCTYPE html><html><head><meta http-equiv=\"refresh\" content=\"5\"></head><body>Meta refresh test</body></html>";

            using (AutoResetEvent resetEvent = new AutoResetEvent(false))
            using (HTMLDocument document = new HTMLDocument(htmlContent, "about:blank"))
            {
                int loadCount = 0;

                document.OnReadyStateChange += (sender, e) =>
                {
                    if (document.ReadyState == "complete")
                    {
                        loadCount++;
                        Console.WriteLine($"Load #{loadCount} completed. BaseURI: {document.BaseURI}");

                        // After the second load (triggered by meta refresh) we can stop waiting
                        if (loadCount >= 2)
                        {
                            resetEvent.Set();
                        }
                    }
                };

                // Wait for the document to load twice (initial load + refresh)
                // Timeout after 20 seconds to avoid indefinite blocking
                if (!resetEvent.WaitOne(TimeSpan.FromSeconds(20)))
                {
                    Console.WriteLine("Timeout waiting for meta refresh reload.");
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}