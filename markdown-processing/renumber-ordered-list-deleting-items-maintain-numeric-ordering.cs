// Renumber an ordered list after deleting items to maintain proper numeric ordering.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string html = "<html><body><ol id='mylist'><li>Item 1</li><li>Item 2</li><li>Item 3</li><li>Item 4</li></ol></body></html>";
            var document = new Aspose.Html.HTMLDocument(html, "about:blank");

            var ol = (Aspose.Html.HTMLElement)document.GetElementById("mylist");
            var items = ol.GetElementsByTagName("li"); // HTMLCollection

            // Delete second and third items (original indices 1 and 2)
            if (items.Length > 1)
            {
                var nodeToRemove = (Aspose.Html.Dom.Node)items[1];
                ol.RemoveChild(nodeToRemove);
            }
            if (items.Length > 1)
            {
                var nodeToRemove = (Aspose.Html.Dom.Node)items[1];
                ol.RemoveChild(nodeToRemove);
            }

            // Renumber remaining items
            for (int i = 0; i < items.Length; i++)
            {
                var li = (Aspose.Html.HTMLElement)items[i];
                li.SetAttribute("value", (i + 1).ToString());
            }

            string outputPath = "renumbered.html";
            document.Save(outputPath);
            Console.WriteLine($"Renumbered HTML saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}