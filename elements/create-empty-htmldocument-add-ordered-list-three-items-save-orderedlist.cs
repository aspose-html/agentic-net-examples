// Create an empty HTMLDocument, add an ordered list with three items, and save as orderedList.html.

using System;

class Program
{
    static void Main()
    {
        try
        {
            var doc = new Aspose.Html.HTMLDocument();
            var body = doc.Body;

            var ol = (Aspose.Html.HTMLElement)doc.CreateElement("ol");

            var li1 = (Aspose.Html.HTMLElement)doc.CreateElement("li");
            li1.AppendChild(doc.CreateTextNode("Item 1"));
            ol.AppendChild(li1);

            var li2 = (Aspose.Html.HTMLElement)doc.CreateElement("li");
            li2.AppendChild(doc.CreateTextNode("Item 2"));
            ol.AppendChild(li2);

            var li3 = (Aspose.Html.HTMLElement)doc.CreateElement("li");
            li3.AppendChild(doc.CreateTextNode("Item 3"));
            ol.AppendChild(li3);

            body.AppendChild(ol);

            string outputPath = "orderedList.html";
            doc.Save(outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}