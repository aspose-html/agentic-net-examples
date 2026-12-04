// Create a text node with Unicode characters, append to a div, and save the document as UTF-8 HTML.

class Program
{
    static void Main()
    {
        try
        {
            // Create a new HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument();

            // Create a <div> element
            Aspose.Html.Dom.Element div = document.CreateElement("div");

            // Create a text node with Unicode characters
            Aspose.Html.Dom.Text textNode = document.CreateTextNode("Unicode test: 測試, 😊, Привет");

            // Append the text node to the <div>
            div.AppendChild(textNode);

            // Append the <div> to the document body
            document.Body.AppendChild(div);

            // Save the document as UTF-8 HTML
            string outputPath = "output.html";
            document.Save(outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}