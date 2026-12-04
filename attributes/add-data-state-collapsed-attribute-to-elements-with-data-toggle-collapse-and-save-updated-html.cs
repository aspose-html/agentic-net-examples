// Add data-state="collapsed" attribute to elements with data-toggle='collapse' and save updated HTML.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string htmlTemplate = "<!DOCTYPE html><html><body><div data-toggle='collapse'>Content</div><p>No toggle</p></body></html>";
            string outputPath = "output.html";

            var document = new Aspose.Html.HTMLDocument(htmlTemplate, "about:blank");

            var elements = document.QuerySelectorAll("[data-toggle='collapse']");
            for (int i = 0; i < elements.Length; i++)
            {
                var element = (Aspose.Html.Dom.Element)elements[i];
                element.SetAttribute("data-state", "collapsed");
            }

            document.Save(outputPath);
            Console.WriteLine($"Updated HTML saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}