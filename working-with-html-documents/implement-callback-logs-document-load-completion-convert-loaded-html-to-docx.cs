// Implement a callback that logs document load completion, then convert the loaded HTML to DOCX.

using System;
using System.Threading;

class Program
{
    static void Main()
    {
        try
        {
            string url = "https://example.com";
            string outputPath = "output.docx";

            using (AutoResetEvent resetEvent = new AutoResetEvent(false))
            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument())
            {
                document.OnReadyStateChange += (sender, e) =>
                {
                    if (document.ReadyState == "complete")
                    {
                        Console.WriteLine("Document load completed.");
                        resetEvent.Set();
                    }
                };

                document.Navigate(url);
                resetEvent.WaitOne();

                var docOptions = new Aspose.Html.Saving.DocSaveOptions();
                docOptions.DocumentFormat = Aspose.Html.Rendering.Doc.DocumentFormat.DOCX;

                Aspose.Html.Converters.Converter.ConvertHTML(document, docOptions, outputPath);
                Console.WriteLine($"Converted to DOCX: {outputPath}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}