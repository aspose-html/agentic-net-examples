// Load page.html, prepend a meta charset 'UTF-8' to head, and save charset_prepend.html.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string sourcePath = "page.html";
            string outputPath = "charset_prepend.html";

            var document = new Aspose.Html.HTMLDocument(sourcePath);

            var head = document.QuerySelector("head") as Aspose.Html.Dom.Element;
            if (head == null)
            {
                head = document.CreateElement("head") as Aspose.Html.Dom.Element;
                document.DocumentElement.InsertBefore(head, document.Body);
            }

            var meta = document.CreateElement("meta") as Aspose.Html.Dom.Element;
            meta.SetAttribute("charset", "UTF-8");

            if (head.FirstChild != null)
                head.InsertBefore(meta, head.FirstChild);
            else
                head.AppendChild(meta);

            document.Save(outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}