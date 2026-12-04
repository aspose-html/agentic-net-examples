// Verify that style changes have been applied by inspecting the style attribute of a target element.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string htmlContent = "<html><body><p id='target'>Hello</p></body></html>";
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");
            var element = (Aspose.Html.HTMLElement)document.QuerySelector("#target");
            element.Style.BackgroundColor = "red";

            string styleAttribute = element.GetAttribute("style");
            bool isApplied = styleAttribute != null && styleAttribute.Contains("background-color: red");

            Console.WriteLine("Style attribute: " + styleAttribute);
            Console.WriteLine("Background color applied: " + (isApplied ? "Yes" : "No"));
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}