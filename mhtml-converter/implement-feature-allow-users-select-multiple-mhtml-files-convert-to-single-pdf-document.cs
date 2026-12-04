// Implement a feature that allows users to select multiple MHTML files and convert them to a single PDF document.

using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        try
        {
            // Paths to source MHTML files
            string[] sourcePaths = new string[] { "input1.mhtml", "input2.mhtml" };
            // Path for the resulting PDF
            string resultPath = "merged.pdf";

            // Load each MHTML file into an HTMLDocument
            List<Aspose.Html.HTMLDocument> documents = new List<Aspose.Html.HTMLDocument>();
            foreach (string path in sourcePaths)
            {
                Aspose.Html.HTMLDocument doc = new Aspose.Html.HTMLDocument(path);
                documents.Add(doc);
            }

            // PDF save options
            Aspose.Html.Saving.PdfSaveOptions options = new Aspose.Html.Saving.PdfSaveOptions();

            // Create a PDF device for output
            Aspose.Html.Rendering.Pdf.PdfDevice device = new Aspose.Html.Rendering.Pdf.PdfDevice(options, resultPath);

            // Render all documents into a single PDF
            Aspose.Html.Rendering.HtmlRenderer renderer = new Aspose.Html.Rendering.HtmlRenderer();
            renderer.Render(device, documents.ToArray());

            // Cleanup
            device.Dispose();
            foreach (Aspose.Html.HTMLDocument doc in documents)
            {
                doc.Dispose();
            }

            Console.WriteLine("MHTML files have been merged into PDF successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}