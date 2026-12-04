// Load page.html, set rel='noopener' on all anchor elements, and save links_rel.html.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "page.html";
            string outputPath = "links_rel.html";

            // Create a minimal sample file if it does not exist
            if (!System.IO.File.Exists(inputPath))
            {
                System.IO.File.WriteAllText(inputPath,
                    "<!DOCTYPE html><html><body><a href=\"https://example.com\">Example</a></body></html>");
            }

            // Load the HTML document from file
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Get all anchor elements and set rel='noopener'
            Aspose.Html.Collections.HTMLCollection anchors = document.GetElementsByTagName("a");
            for (int i = 0; i < anchors.Length; i++)
            {
                Aspose.Html.Dom.Element element = anchors[i] as Aspose.Html.Dom.Element;
                if (element != null)
                {
                    element.SetAttribute("rel", "noopener");
                }
            }

            // Save the modified document
            document.Save(outputPath);
            Console.WriteLine("Document saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}