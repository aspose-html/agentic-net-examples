// Generate an ordered list element, populate items from a local array, and save the HTML.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Create a new HTML document
            Aspose.Html.HTMLDocument doc = new Aspose.Html.HTMLDocument();

            // Get the body element
            var body = doc.Body;

            // Create an ordered list (<ol>)
            var ol = (Aspose.Html.HTMLElement)doc.CreateElement("ol");
            body.AppendChild(ol);

            // Sample items array
            string[] items = new string[] { "First", "Second", "Third" };

            // Populate list items
            for (int i = 0; i < items.Length; i++)
            {
                var li = (Aspose.Html.HTMLElement)doc.CreateElement("li");
                li.AppendChild(doc.CreateTextNode(items[i]));
                ol.AppendChild(li);
            }

            // Save the document
            string outputPath = "output.html";
            doc.Save(outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}