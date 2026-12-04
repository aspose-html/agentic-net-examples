// Disable input value serialization when saving HTML to PDF to exclude form data from the output.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Collections;
using Aspose.Html.Saving;
using Aspose.Html.Converters;

class Program
{
    static void Main()
    {
        try
        {
            // Define file paths
            string htmlPath = "sample.html";
            string pdfPath = "output.pdf";

            // Sample HTML content with a form input
            string htmlContent = "<!DOCTYPE html><html><body><form><input type='text' name='sample' value='Initial'></form></body></html>";

            // Load HTML document from inline content
            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank"))
            {
                // Optionally modify the input value (this will not be serialized later)
                HTMLCollection inputs = document.GetElementsByTagName("input");
                if (inputs.Length > 0)
                {
                    Aspose.Html.HTMLInputElement input = (Aspose.Html.HTMLInputElement)inputs[0];
                    input.Value = "UserEnteredValue";
                }

                // Save HTML without serializing input values
                Aspose.Html.Saving.HTMLSaveOptions htmlOptions = new Aspose.Html.Saving.HTMLSaveOptions();
                htmlOptions.SerializeInputValue = false;
                document.Save(htmlPath, htmlOptions);
            }

            // Convert the saved HTML (without input values) to PDF
            Aspose.Html.Saving.PdfSaveOptions pdfOptions = new Aspose.Html.Saving.PdfSaveOptions();
            // Flatten form fields to render them as static content
            pdfOptions.FormFieldBehaviour = Aspose.Html.Rendering.Pdf.FormFieldBehaviour.Flattened;

            Aspose.Html.Converters.Converter.ConvertHTML(htmlPath, pdfOptions, pdfPath);

            Console.WriteLine("PDF generated successfully at: " + Path.GetFullPath(pdfPath));
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}