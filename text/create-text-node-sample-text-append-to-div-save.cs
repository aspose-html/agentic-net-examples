// Create a TEXT node with sample text, append to a DIV, and save as text_appended.html.

using System;

public class Program
{
    public static void Main()
    {
        try
        {
            string outputPath = "text_appended.html";

            Aspose.Html.HTMLDocument doc = new Aspose.Html.HTMLDocument();
            Aspose.Html.HTMLElement body = doc.Body;

            Aspose.Html.HTMLElement div = (Aspose.Html.HTMLElement)doc.CreateElement("div");
            Aspose.Html.Dom.Text txt = doc.CreateTextNode("Sample text inside div.");

            div.AppendChild(txt);
            body.AppendChild(div);

            doc.Save(outputPath);

            Console.WriteLine("Document saved to " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}