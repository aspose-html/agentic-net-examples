// Load an HTML document, replace all anchor href attributes with absolute URLs, and save changes.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "input.html";
            string outputPath = "output.html";

            // Create a minimal sample HTML file if it does not exist
            if (!System.IO.File.Exists(inputPath))
            {
                System.IO.File.WriteAllText(inputPath,
                    "<html><body><a href=\"page.html\">Sample Link</a></body></html>");
            }

            // Load the HTML document
            var document = new Aspose.Html.HTMLDocument(inputPath);

            // Replace all anchor href attributes with absolute URLs
            foreach (Aspose.Html.Dom.Element link in document.Links)
            {
                string href = link.GetAttribute("href");
                if (string.IsNullOrEmpty(href))
                    continue;

                var resolvedUrl = new Aspose.Html.Url(href, document.BaseURI);
                link.SetAttribute("href", resolvedUrl.Href);
            }

            // Save the modified document
            document.Save(outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}