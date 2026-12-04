// Load HTML, create an ordered list, add three list items with text nodes, append to body, save.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string outputPath = "output.html";

            var document = new Aspose.Html.HTMLDocument();
            Aspose.Html.HTMLElement body = document.Body;

            var orderedList = (Aspose.Html.HTMLElement)document.CreateElement("ol");
            body.AppendChild(orderedList);

            for (int i = 1; i <= 3; i++)
            {
                var listItem = (Aspose.Html.HTMLElement)document.CreateElement("li");
                var textNode = document.CreateTextNode($"Item {i}");
                listItem.AppendChild(textNode);
                orderedList.AppendChild(listItem);
            }

            document.Save(outputPath);
            Console.WriteLine($"HTML saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}