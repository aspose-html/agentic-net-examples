// Merge consecutive list items into a single paragraph to simplify list presentation.

using System;
using System.Text;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML containing a list
            string html = "<html><body><ul><li>Item 1</li><li>Item 2</li><li>Item 3</li></ul></body></html>";
            var document = new Aspose.Html.HTMLDocument(html, "about:blank");

            // Get all <ul> elements
            Aspose.Html.Collections.HTMLCollection lists = document.GetElementsByTagName("ul");
            for (int i = 0; i < lists.Length; i++)
            {
                var list = (Aspose.Html.Dom.Element)lists[i];

                // Collect text from all <li> children
                Aspose.Html.Collections.HTMLCollection items = list.GetElementsByTagName("li");
                var sb = new StringBuilder();
                for (int j = 0; j < items.Length; j++)
                {
                    var li = (Aspose.Html.HTMLElement)items[j];
                    sb.Append(li.TextContent);
                    if (j < items.Length - 1)
                        sb.Append(" ");
                }

                // Create a new <p> element with the merged text
                var paragraph = (Aspose.Html.HTMLElement)document.CreateElement("p");
                paragraph.TextContent = sb.ToString();

                // Replace the original list with the new paragraph
                var parent = list.ParentNode;
                parent.ReplaceChild(paragraph, list);
            }

            // Save the modified document
            string outputPath = "merged.html";
            document.Save(outputPath);
            Console.WriteLine("Merged HTML saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}