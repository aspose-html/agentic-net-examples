// Load page.html, set role='main' on element id 'main', and save role_assigned.html.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "page.html";
            string outputPath = "role_assigned.html";

            // Create a minimal sample file if it does not exist
            if (!System.IO.File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><body><div id=\"main\">Content</div></body></html>";
                System.IO.File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Find the element with id 'main' and set its role attribute
            Aspose.Html.Dom.Element element = document.QuerySelector("#main");
            if (element != null)
            {
                element.SetAttribute("role", "main");
            }

            // Save the modified document
            document.Save(outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}