// Load a local HTML document, create a new meta element with CreateElement('meta'), set its charset attribute, append it to head, and save the head's inner HTML.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.html";
            string outputPath = "head_inner.html";

            if (!System.IO.File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><p>Hello</p></body></html>";
                System.IO.File.WriteAllText(inputPath, sampleHtml);
            }

            using (var document = new Aspose.Html.HTMLDocument(inputPath))
            {
                Aspose.Html.Collections.HTMLCollection headCollection = document.GetElementsByTagName("head");
                if (headCollection.Length > 0)
                {
                    Aspose.Html.HTMLElement head = headCollection[0] as Aspose.Html.HTMLElement;
                    Aspose.Html.Dom.Element metaElement = document.CreateElement("meta");
                    metaElement.SetAttribute("charset", "utf-8");
                    head.AppendChild(metaElement);

                    string headInnerHtml = head.InnerHTML;
                    System.IO.File.WriteAllText(outputPath, headInnerHtml);
                }
            }
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}