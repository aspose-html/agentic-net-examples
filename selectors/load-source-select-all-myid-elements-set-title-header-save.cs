// Load source.html, select all #myId elements with QuerySelectorAll("#myId"), foreach element set attribute title to "Header", and save to title_myId_header.html.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "source.html";
            string outputPath = "title_myId_header.html";

            if (!System.IO.File.Exists(inputPath))
            {
                string sampleHtml = "<html><body><div id=\"myId\">Sample</div></body></html>";
                System.IO.File.WriteAllText(inputPath, sampleHtml);
            }

            var document = new Aspose.Html.HTMLDocument(inputPath);
            var nodes = document.QuerySelectorAll("#myId");
            for (int i = 0; i < nodes.Length; i++)
            {
                var element = nodes[i] as Aspose.Html.Dom.Element;
                if (element != null)
                {
                    element.SetAttribute("title", "Header");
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