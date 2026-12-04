// Convert HTML with updated href fragments to PDF using Converter.ConvertHTML and PdfSaveOptions, saving as updated_fragments.pdf.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML with a fragment link
            string htmlContent = "<html><body><a href=\"#section1\">Go to Section 1</a></body></html>";

            // Load HTML into a document (base URI is required for relative URLs)
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Update href fragments to absolute URLs
            Aspose.Html.Collections.HTMLCollection links = document.GetElementsByTagName("a");
            for (int i = 0; i < links.Length; i++)
            {
                Aspose.Html.HTMLElement link = (Aspose.Html.HTMLElement)links[i];
                string href = link.GetAttribute("href");
                if (!string.IsNullOrEmpty(href) && href.StartsWith("#"))
                {
                    // Example: prepend a base URL to the fragment
                    string updatedHref = "https://example.com" + href;
                    link.SetAttribute("href", updatedHref);
                }
            }

            // Set PDF save options
            Aspose.Html.Saving.PdfSaveOptions pdfOptions = new Aspose.Html.Saving.PdfSaveOptions();

            // Convert the updated HTML document to PDF
            string outputPath = "updated_fragments.pdf";
            Aspose.Html.Converters.Converter.ConvertHTML(document, pdfOptions, outputPath);

            System.Console.WriteLine("PDF successfully created at: " + outputPath);
        }
        catch (Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}