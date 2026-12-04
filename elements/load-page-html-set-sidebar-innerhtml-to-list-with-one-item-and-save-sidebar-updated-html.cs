// Load page.html, set innerHTML of sidebar to a list with one item, and save sidebar_updated.html.

using System;
using System.IO;
using Aspose.Html;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "page.html";
            string outputPath = "sidebar_updated.html";

            // Create a minimal sample input file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><div id=\"sidebar\"></div></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            using (var document = new Aspose.Html.HTMLDocument(inputPath))
            {
                var sidebar = document.GetElementById("sidebar") as Aspose.Html.HTMLElement;
                if (sidebar != null)
                {
                    sidebar.InnerHTML = "<ul><li>Item 1</li></ul>";
                }

                document.Save(outputPath);
            }

            Console.WriteLine("Sidebar updated and saved to " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}