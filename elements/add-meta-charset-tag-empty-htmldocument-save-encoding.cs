// Add a meta charset tag to an empty HTMLDocument and save as encoding.html.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string htmlContent = "<!DOCTYPE html><html></html>";
            string baseUri = "about:blank";

            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, baseUri);

            Aspose.Html.HTMLHeadElement head = document.QuerySelector("head") as Aspose.Html.HTMLHeadElement;
            if (head == null)
            {
                head = document.CreateElement("head") as Aspose.Html.HTMLHeadElement;
                document.DocumentElement.AppendChild(head);
            }

            Aspose.Html.HTMLMetaElement meta = document.CreateElement("meta") as Aspose.Html.HTMLMetaElement;
            meta.SetAttribute("charset", "utf-8");
            head.AppendChild(meta);

            string outputPath = "encoding.html";
            document.Save(outputPath);

            System.Console.WriteLine("HTML saved to " + outputPath);
            System.Console.WriteLine(document.DocumentElement.OuterHTML);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}