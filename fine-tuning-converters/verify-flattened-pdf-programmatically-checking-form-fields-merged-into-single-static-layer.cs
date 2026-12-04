// Verify flattened PDF by programmatically checking that form fields are merged into a single static layer.

using System;
using System.IO;
using System.Text;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML with a form field
            string htmlContent = "<!DOCTYPE html><html><body><form><input type='text' name='myfield' value='test'></form></body></html>";

            // Load HTML from string (use two‑argument constructor)
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Configure PDF save options to flatten form fields
            var pdfOptions = new Aspose.Html.Saving.PdfSaveOptions();
            pdfOptions.FormFieldBehaviour = Aspose.Html.Rendering.Pdf.FormFieldBehaviour.Flattened;

            // Output PDF path
            string outputPdfPath = "flattened.pdf";

            // Convert HTML to PDF with flattened form fields
            Aspose.Html.Converters.Converter.ConvertHTML(document, pdfOptions, outputPdfPath);

            // Verify that the PDF does not contain an AcroForm dictionary (indicative of interactive fields)
            byte[] pdfBytes = File.ReadAllBytes(outputPdfPath);
            string pdfText = Encoding.ASCII.GetString(pdfBytes);
            bool containsAcroForm = pdfText.Contains("/AcroForm");

            if (containsAcroForm)
            {
                Console.WriteLine("Verification failed: PDF still contains form fields (not flattened).");
            }
            else
            {
                Console.WriteLine("Verification succeeded: PDF is flattened, no interactive form fields detected.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}