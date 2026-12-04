// Append a new list item to an existing unordered list and save as listUpdated.html.

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string htmlContent = "<html><body><ul><li>Item 1</li><li>Item 2</li></ul></body></html>";
            var doc = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");
            var ulCollection = doc.GetElementsByTagName("ul");
            if (ulCollection.Length > 0)
            {
                var ul = (Aspose.Html.HTMLElement)ulCollection[0];
                var li = (Aspose.Html.HTMLElement)doc.CreateElement("li");
                li.AppendChild(doc.CreateTextNode("New Item"));
                ul.AppendChild(li);
            }
            doc.Save("listUpdated.html");
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}