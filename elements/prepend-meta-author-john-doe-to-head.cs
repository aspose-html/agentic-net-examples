// Open page.html, prepend a meta author tag with content 'John Doe' to head, and save meta_author.html.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "page.html";
            string outputPath = "meta_author.html";

            if (!System.IO.File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><p>Hello</p></body></html>";
                System.IO.File.WriteAllText(inputPath, sampleHtml);
            }

            var document = new Aspose.Html.HTMLDocument(inputPath);

            var headCollection = document.GetElementsByTagName("head");
            if (headCollection.Length > 0)
            {
                var head = (Aspose.Html.HTMLElement)headCollection[0];
                var meta = (Aspose.Html.HTMLElement)document.CreateElement("meta");
                meta.SetAttribute("name", "author");
                meta.SetAttribute("content", "John Doe");

                var firstChild = head.FirstChild;
                if (firstChild != null)
                {
                    head.InsertBefore(meta, firstChild);
                }
                else
                {
                    head.AppendChild(meta);
                }
            }

            document.Save(outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}