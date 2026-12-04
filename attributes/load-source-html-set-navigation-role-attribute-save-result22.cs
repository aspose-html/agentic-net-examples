// Load source.html, set 'role' attribute of element with ID 'navigation' to 'navigation', and save as result22.html.

using System;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string url = "source.html";
            string outputPath = "result22.html";

            // Create a minimal source file if it does not exist
            if (!System.IO.File.Exists(url))
            {
                string minimalHtml = "<!DOCTYPE html><html><body><div id=\"navigation\"></div></body></html>";
                System.IO.File.WriteAllText(url, minimalHtml);
            }

            // Load the HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(url);

            // Find the element with ID 'navigation' and set its 'role' attribute
            Aspose.Html.Dom.Element navigationElement = document.GetElementById("navigation") as Aspose.Html.Dom.Element;
            if (navigationElement != null)
            {
                navigationElement.SetAttribute("role", "navigation");
            }

            // Save the modified document
            document.Save(outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}