// Create a TEXT node, insert it before Body first child, and save as inserted_text.html.

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string outputPath = "inserted_text.html";
            Aspose.Html.HTMLDocument doc = new Aspose.Html.HTMLDocument("<html><body></body></html>", "about:blank");
            Aspose.Html.HTMLElement body = doc.Body;
            Aspose.Html.Dom.Text txt = doc.CreateTextNode("Inserted text");
            body.AppendChild(txt);
            doc.Save(outputPath);
            System.Console.WriteLine("Document saved to " + outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}