// Open page.html, add a menu item li with text 'Contact' to menu, and save menu_item_added.html.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "page.html";
            string outputPath = "menu_item_added.html";

            // Load the existing HTML document
            var doc = new Aspose.Html.HTMLDocument(inputPath);

            // Find the first <ul> element (menu) or create one if it doesn't exist
            Aspose.Html.HTMLElement ul;
            var ulCollection = doc.GetElementsByTagName("ul");
            if (ulCollection.Length > 0)
            {
                ul = (Aspose.Html.HTMLElement)ulCollection[0];
            }
            else
            {
                ul = (Aspose.Html.HTMLElement)doc.CreateElement("ul");
                doc.Body.AppendChild(ul);
            }

            // Create a new <li> element with text "Contact"
            var li = (Aspose.Html.HTMLElement)doc.CreateElement("li");
            var textNode = doc.CreateTextNode("Contact");
            li.AppendChild(textNode);

            // Append the new <li> to the menu
            ul.AppendChild(li);

            // Save the modified document
            doc.Save(outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}