// Use LastChild of a list to append a new list item and save the updated document.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string outputPath = "output.html";

            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument())
            {
                Aspose.Html.HTMLElement body = document.Body;
                Aspose.Html.HTMLElement ul = (Aspose.Html.HTMLElement)document.CreateElement("ul");
                body.AppendChild(ul);

                string[] items = new[] { "Item 1", "Item 2" };
                foreach (string itemText in items)
                {
                    Aspose.Html.HTMLElement li = (Aspose.Html.HTMLElement)document.CreateElement("li");
                    Aspose.Html.Dom.Text textNode = document.CreateTextNode(itemText);
                    li.AppendChild(textNode);
                    ul.AppendChild(li);
                }

                // Retrieve the last child of the list (demonstration of LastChild usage)
                Aspose.Html.Dom.Node lastChild = ul.LastChild;

                // Append a new list item using the list reference
                Aspose.Html.HTMLElement newLi = (Aspose.Html.HTMLElement)document.CreateElement("li");
                Aspose.Html.Dom.Text newTextNode = document.CreateTextNode("Item 3");
                newLi.AppendChild(newTextNode);
                ul.AppendChild(newLi);

                document.Save(outputPath);
            }

            System.Console.WriteLine("HTML document saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}