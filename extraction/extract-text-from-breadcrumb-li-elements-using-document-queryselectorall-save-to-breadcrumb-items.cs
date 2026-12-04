// Extract text from ".breadcrumb li" elements using document.QuerySelectorAll('.breadcrumb li') and save to breadcrumb_items.txt.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.html";
            string outputPath = "breadcrumb_items.txt";

            if (!System.IO.File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><body><ul class=\"breadcrumb\"><li>Home</li><li>Products</li><li>Electronics</li></ul></body></html>";
                System.IO.File.WriteAllText(inputPath, sampleHtml);
            }

            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath))
            {
                var nodes = document.QuerySelectorAll(".breadcrumb li");
                var lines = new System.Collections.Generic.List<string>();

                for (int i = 0; i < nodes.Length; i++)
                {
                    var element = nodes[i] as Aspose.Html.Dom.Element;
                    if (element != null)
                    {
                        lines.Add(element.TextContent);
                    }
                }

                System.IO.File.WriteAllLines(outputPath, lines);
                System.Console.WriteLine("Extracted " + lines.Count + " items to " + outputPath);
            }
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}