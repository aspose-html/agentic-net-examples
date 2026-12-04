// After injecting CSS, inspect the generated HTML head to confirm the style element appears before existing links.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML with an existing <link> element
            string htmlContent = "<!DOCTYPE html><html><head><link rel=\"stylesheet\" href=\"style.css\"></head><body><p>Hello World</p></body></html>";
            string baseUri = "about:blank";

            // Load HTML document from inline content
            var document = new Aspose.Html.HTMLDocument(htmlContent, baseUri);

            // Create a <style> element with CSS
            var styleElement = (Aspose.Html.Dom.Element)document.CreateElement("style");
            styleElement.TextContent = "body { background-color: rgb(229, 243, 253); }";

            // Locate the <head> element
            var head = (Aspose.Html.Dom.Element)document.GetElementsByTagName("head")[0];

            // Locate the first existing <link> element inside <head>
            var firstLink = (Aspose.Html.Dom.Element)head.GetElementsByTagName("link")[0];

            // Insert the <style> element before the first <link>
            head.InsertBefore(styleElement, firstLink);

            // Verify that the <style> element is now the first child of <head>
            var firstChild = head.FirstChild as Aspose.Html.Dom.Element;
            bool isStyleFirst = firstChild == styleElement;
            Console.WriteLine(isStyleFirst
                ? "Style element successfully inserted before existing links."
                : "Style element insertion failed.");

            // Save the modified document
            string outputPath = "output.html";
            document.Save(outputPath);
            Console.WriteLine($"Modified HTML saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}