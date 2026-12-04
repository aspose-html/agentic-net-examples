// Insert a back-to-top <a href="#top"> link before footer content and save HTML.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content
            string htmlContent = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1 id=\"top\">Header</h1><p>Content</p><footer><p>Footer text</p></footer></body></html>";
            // Create HTML document from string
            var doc = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");
            // Locate the footer element
            var footer = doc.QuerySelector("footer") as Aspose.Html.HTMLElement;
            if (footer == null)
                throw new InvalidOperationException("Footer element not found.");

            // Create the back-to-top anchor element
            var backToTop = (Aspose.Html.HTMLAnchorElement)doc.CreateElement("a");
            backToTop.SetAttribute("href", "#top");
            backToTop.AppendChild(doc.CreateTextNode("Back to top"));

            // Insert the anchor before the first child of the footer
            var firstChild = footer.FirstChild;
            if (firstChild != null)
                footer.InsertBefore(backToTop, firstChild);
            else
                footer.AppendChild(backToTop);

            // Save the modified HTML to a file
            string outputPath = "output.html";
            doc.Save(outputPath);
            Console.WriteLine($"HTML saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}