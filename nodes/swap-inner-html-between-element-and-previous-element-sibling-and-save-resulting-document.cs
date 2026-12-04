// Swap inner HTML between an element and its PreviousElementSibling and save the resulting document.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content
            string htmlContent = "<html><body><div id='first'>First</div><div id='second'>Second</div></body></html>";

            // Load HTML document from string
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Get the target element (the second div)
            Aspose.Html.Dom.Element targetElement = document.GetElementById("second");
            var targetHtmlElement = targetElement as Aspose.Html.HTMLElement;

            // Get its previous element sibling
            Aspose.Html.Dom.Element previousElement = targetElement.PreviousElementSibling;
            var previousHtmlElement = previousElement as Aspose.Html.HTMLElement;

            if (targetHtmlElement != null && previousHtmlElement != null)
            {
                // Swap inner HTML
                string temp = targetHtmlElement.InnerHTML;
                targetHtmlElement.InnerHTML = previousHtmlElement.InnerHTML;
                previousHtmlElement.InnerHTML = temp;
            }

            // Save the modified document
            document.Save("output.html");
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}