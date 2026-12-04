// Create a DIV with innerHTML set to sample text and save as div_content.html.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string outputPath = "div_content.html";

            Aspose.Html.HTMLDocument doc = new Aspose.Html.HTMLDocument();

            Aspose.Html.HTMLElement div = (Aspose.Html.HTMLElement)doc.CreateElement("div");
            div.InnerHTML = "Sample text";

            doc.Body.AppendChild(div);

            doc.Save(outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}