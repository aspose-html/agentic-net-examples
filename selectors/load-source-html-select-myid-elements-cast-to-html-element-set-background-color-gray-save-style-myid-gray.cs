// Load source.html, select all #myId elements with QuerySelectorAll("#myId"), cast each match to HTMLElement and set Style.BackgroundColor to gray, and save to style_myId_gray.html.

public class Program
{
    public static void Main()
    {
        try
        {
            string inputPath = "source.html";
            string outputPath = "style_myId_gray.html";

            if (!System.IO.File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><div id=\"myId\">Hello</div><p id=\"myId\">Paragraph</p></body></html>";
                System.IO.File.WriteAllText(inputPath, sampleHtml);
            }

            var document = new Aspose.Html.HTMLDocument(inputPath);

            Aspose.Html.Collections.NodeList nodeList = document.QuerySelectorAll("#myId");

            foreach (Aspose.Html.Dom.Node node in nodeList)
            {
                var element = node as Aspose.Html.HTMLElement;
                if (element != null)
                {
                    element.Style.BackgroundColor = "gray";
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