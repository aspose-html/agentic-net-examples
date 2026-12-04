// Implement a cancellation token that aborts MHTML to XPS conversion when the user requests termination.

using System;
using System.IO;
using System.Threading;
using Aspose.Html.Saving;
using Aspose.Html.Converters;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare sample HTML content
            string htmlContent = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello, MHTML!</h1></body></html>";
            string mhtmlPath = "sample.mhtml";
            string xpsPath = "output.xps";

            // Create HTMLDocument from inline content
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Save the document as MHTML
            var mhtmlSaveOptions = new Aspose.Html.Saving.MHTMLSaveOptions();
            document.Save(mhtmlPath, mhtmlSaveOptions);
            document.Dispose();

            // Open MHTML file stream
            using (var mhtmlStream = new FileStream(mhtmlPath, FileMode.Open, FileAccess.Read))
            {
                // Prepare XPS save options
                var xpsOptions = new Aspose.Html.Saving.XpsSaveOptions();

                // Set up a cancellation token that cancels after 3 seconds
                using (var cts = new CancellationTokenSource())
                {
                    cts.CancelAfter(TimeSpan.FromSeconds(3));
                    CancellationToken token = cts.Token;

                    // Check for cancellation before starting conversion
                    if (token.IsCancellationRequested)
                    {
                        throw new OperationCanceledException("Conversion was cancelled before it started.", token);
                    }

                    // Perform MHTML to XPS conversion
                    Aspose.Html.Converters.Converter.ConvertMHTML(mhtmlStream, xpsOptions, xpsPath);
                    Console.WriteLine("Conversion completed successfully. XPS saved to: " + xpsPath);
                }
            }
        }
        catch (OperationCanceledException oce)
        {
            Console.WriteLine("Conversion was cancelled: " + oce.Message);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}