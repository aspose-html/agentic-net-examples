// Create an HTML document, add a meta refresh tag, and test automatic redirection behavior.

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
            // Prepare sample HTML with meta refresh
            string htmlContent = "<html><head><meta http-equiv=\"refresh\" content=\"0;url=https://example.com\"/></head><body>Redirecting...</body></html>";
            string inputPath = Path.Combine(Path.GetTempPath(), "meta_refresh.html");
            File.WriteAllText(inputPath, htmlContent);

            string url = inputPath;

            using (AutoResetEvent resetEvent = new AutoResetEvent(false))
            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument())
            {
                string finalUrl = string.Empty;
                document.OnReadyStateChange += (sender, e) =>
                {
                    if (document.ReadyState == "complete")
                    {
                        finalUrl = document.BaseURI;
                        resetEvent.Set();
                    }
                };

                document.Navigate(url);
                resetEvent.WaitOne();

                Console.WriteLine("Final URL after meta refresh: " + finalUrl);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}