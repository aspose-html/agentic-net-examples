// Load source.html, select all li:last-child elements with QuerySelectorAll("li:last-child"), cast each match to HTMLElement and set Style.BackgroundColor to purple, and save to style_li_last_child_purple.html.

class Program
{
    static void Main()
    {
        try
        {
            // Ensure input file exists
            string inputPath = "source.html";
            if (!System.IO.File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><body><ul><li>Item 1</li><li>Item 2</li></ul><ul><li>First</li><li>Second</li><li>Third</li></ul></body></html>";
                System.IO.File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Select all li:last-child elements
            Aspose.Html.Collections.NodeList nodeList = document.QuerySelectorAll("li:last-child");

            // Apply purple background to each selected element
            foreach (Aspose.Html.Dom.Node node in nodeList)
            {
                Aspose.Html.HTMLElement element = node as Aspose.Html.HTMLElement;
                if (element != null)
                {
                    element.Style.BackgroundColor = "purple";
                }
            }

            // Save the modified document
            string outputPath = "style_li_last_child_purple.html";
            document.Save(outputPath);

            System.Console.WriteLine("Document saved to " + outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}