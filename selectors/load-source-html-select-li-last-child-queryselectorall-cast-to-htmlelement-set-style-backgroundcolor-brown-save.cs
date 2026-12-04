// Load source.html, select all li:last-child elements with QuerySelectorAll("li:last-child"), cast each match to HTMLElement and set Style.BackgroundColor to brown, and save to style_li_last_child_brown.html.

namespace ConsoleApp
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                string inputPath = "source.html";
                string outputPath = "style_li_last_child_brown.html";

                if (!System.IO.File.Exists(inputPath))
                {
                    string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><ul><li>Item 1</li><li>Item 2</li></ul><ul><li>First</li><li>Second</li><li>Third</li></ul></body></html>";
                    System.IO.File.WriteAllText(inputPath, sampleHtml);
                }

                Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

                Aspose.Html.Collections.NodeList nodeList = document.QuerySelectorAll("li:last-child");

                foreach (Aspose.Html.Dom.Node node in nodeList)
                {
                    Aspose.Html.HTMLElement element = node as Aspose.Html.HTMLElement;
                    if (element != null)
                    {
                        element.Style.BackgroundColor = "brown";
                    }
                }

                document.Save(outputPath);
                System.Console.WriteLine("Document saved to " + outputPath);
            }
            catch (System.Exception ex)
            {
                System.Console.WriteLine("Error: " + ex.Message);
            }
        }
    }
}