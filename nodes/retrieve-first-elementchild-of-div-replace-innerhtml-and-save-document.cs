// Retrieve first child of a div using FirstElementChild, replace its InnerHTML, and save the document.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content
            string htmlContent = "<html><body><div id=\"container\"><p>Old content</p></div></body></html>";

            // Load HTML from string (inline content)
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Find the <div> element by its id
            var divElement = (Aspose.Html.Dom.Element)document.GetElementById("container");
            if (divElement == null)
                throw new Exception("Div element not found.");

            // Get the first child element of the div
            var firstChild = divElement.FirstElementChild;
            if (firstChild == null)
                throw new Exception("Div has no child elements.");

            // Replace its inner HTML
            var htmlChild = firstChild as Aspose.Html.HTMLElement;
            if (htmlChild == null)
                throw new Exception("First child is not an HTMLElement.");

            htmlChild.InnerHTML = "<span>New content</span>";

            // Save the modified document
            string outputPath = "output.html";
            document.Save(outputPath);

            Console.WriteLine("Document saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}