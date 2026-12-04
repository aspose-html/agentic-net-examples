// Create a new <a href="#section1"> element, set its text, append to body, and save HTML.

public class Program
{
    public static void Main()
    {
        try
        {
            Aspose.Html.HTMLDocument doc = new Aspose.Html.HTMLDocument();
            Aspose.Html.HTMLElement body = doc.Body;
            Aspose.Html.HTMLAnchorElement a = (Aspose.Html.HTMLAnchorElement)doc.CreateElement("a");
            a.SetAttribute("href", "#section1");
            Aspose.Html.Dom.Text txt = doc.CreateTextNode("Link to Section 1");
            a.AppendChild(txt);
            body.AppendChild(a);
            string outputPath = "output.html";
            doc.Save(outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}