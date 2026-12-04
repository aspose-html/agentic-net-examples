// Replace all occurrences of non‑breaking space characters with regular spaces for text normalization.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML containing non‑breaking space characters (U+00A0) and &nbsp; entity
            string htmlContent = "<html><body>Sample&nbsp;text with non‑breaking space.</body></html>";

            // Replace Unicode non‑breaking space characters with regular spaces
            string normalized = htmlContent.Replace('\u00A0', ' ');
            // Replace HTML non‑breaking space entity with regular spaces
            normalized = normalized.Replace("&nbsp;", " ");

            // Load the normalized HTML into a document
            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(normalized, "about:blank"))
            {
                string outputPath = "normalized_output.html";
                document.Save(outputPath);
                Console.WriteLine("Normalized HTML saved to: " + outputPath);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine("An error occurred: " + ex.Message);
        }
    }
}