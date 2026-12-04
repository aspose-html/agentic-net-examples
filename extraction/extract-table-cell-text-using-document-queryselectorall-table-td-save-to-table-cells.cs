// Extract table cell text from "table td" using document.QuerySelectorAll('table td') and save to table_cells.txt.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string htmlContent = "<html><body><table><tr><td>Cell1</td><td>Cell2</td></tr><tr><td>Cell3</td></tr></table></body></html>";
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            var cells = document.QuerySelectorAll("table td");

            using (var writer = new StreamWriter("table_cells.txt"))
            {
                foreach (var node in cells)
                {
                    var element = node as Aspose.Html.HTMLElement;
                    if (element != null)
                    {
                        string text = element.TextContent?.Trim();
                        writer.WriteLine(text);
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}