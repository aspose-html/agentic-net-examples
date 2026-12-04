// Load source.html, select all #myId elements with QuerySelectorAll("#myId"), cast each match to HTMLElement and set Style.BackgroundColor to orange, and save to style_myId_orange.html.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "source.html";
            string outputPath = "style_myId_orange.html";

            if (!System.IO.File.Exists(inputPath))
            {
                string sampleHtml = "<html><body><div id=\"myId\">Sample</div></body></html>";
                System.IO.File.WriteAllText(inputPath, sampleHtml);
            }

            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);
            Aspose.Html.Collections.NodeList elements = document.QuerySelectorAll("#myId");

            foreach (Aspose.Html.HTMLElement element in elements)
            {
                element.Style.BackgroundColor = "orange";
            }

            document.Save(outputPath);
            Console.WriteLine("Document saved to " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}