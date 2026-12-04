// Create a TreeWalker with ShowAll filter, count total tables, and write the number to tables.txt.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Dom.Traversal;
using Aspose.Html.Dom.Traversal.Filters;

class Program
{
    static void Main()
    {
        try
        {
            string htmlContent = "<html><body><table></table><div><table></table></div></body></html>";
            HTMLDocument document = new HTMLDocument(htmlContent, "about:blank");

            ITreeWalker walker = document.CreateTreeWalker(document, NodeFilter.SHOW_ALL, null);
            int tableCount = 0;

            while (walker.NextNode() != null)
            {
                if (walker.CurrentNode is HTMLTableElement)
                {
                    tableCount++;
                }
            }

            File.WriteAllText("tables.txt", tableCount.ToString());
            Console.WriteLine($"Total tables: {tableCount}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}