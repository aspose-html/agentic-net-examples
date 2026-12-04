// Load page.html, add a meta charset 'UTF-8' to head, and save charset_added.html.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string sourcePath = "page.html";
            string outputPath = "charset_added.html";

            if (!System.IO.File.Exists(sourcePath))
            {
                string sampleHtml = "<html><head></head><body><p>Hello</p></body></html>";
                System.IO.File.WriteAllText(sourcePath, sampleHtml);
            }

            string htmlContent = System.IO.File.ReadAllText(sourcePath, System.Text.Encoding.GetEncoding("utf-8"));
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            var head = document.QuerySelector("head") as Aspose.Html.Dom.Element;
            if (head == null)
            {
                head = document.CreateElement("head") as Aspose.Html.Dom.Element;
                document.DocumentElement.InsertBefore(head, document.Body);
            }

            var meta = document.CreateElement("meta") as Aspose.Html.Dom.Element;
            meta.SetAttribute("charset", "UTF-8");
            head.AppendChild(meta);

            document.Save(outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}