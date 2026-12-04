// Load source.html, select all #myId elements with QuerySelectorAll("#myId"), cast each match to HTMLElement and set Style.BackgroundColor to red, and save to style_myId_red.html.

using System;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "source.html";
            string outputPath = "style_myId_red.html";

            if (!System.IO.File.Exists(inputPath))
            {
                System.IO.File.WriteAllText(inputPath, "<html><body><div id=\"myId\">Sample</div></body></html>");
            }

            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);
            Aspose.Html.Collections.NodeList elements = document.QuerySelectorAll("#myId");

            foreach (Aspose.Html.HTMLElement element in elements)
            {
                element.Style.BackgroundColor = "red";
            }

            document.Save(outputPath);
            Console.WriteLine("Processing completed. Output saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}