// Load source.html, select all #myId elements with QuerySelectorAll("#myId"), foreach element set attribute style to "background-color:orange;", and save to setstyle_myId_orange.html.

using System;
using System.IO;

namespace AsposeHtmlExample
{
    class Program
    {
        static void Main()
        {
            try
            {
                string inputPath = "source.html";
                string outputPath = "setstyle_myId_orange.html";

                if (!File.Exists(inputPath))
                {
                    string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><div id=\"myId\">Test</div></body></html>";
                    File.WriteAllText(inputPath, sampleHtml);
                }

                var document = new Aspose.Html.HTMLDocument(inputPath);
                var elements = document.QuerySelectorAll("#myId");
                foreach (Aspose.Html.HTMLElement element in elements)
                {
                    element.Style.BackgroundColor = "orange";
                }
                document.Save(outputPath);
                Console.WriteLine("Document saved to " + outputPath);
            }
            catch (Exception ex)
            {
                Console.WriteLine("An error occurred: " + ex.Message);
            }
        }
    }
}