// Duplicate each link element in Links collection and save as links_duplicated.html.

using System;

namespace Example
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                string htmlContent = "<!DOCTYPE html><html><head><title>Sample</title></head><body><p>Links: <a href=\"https://example.com/1\">One</a> <a href=\"https://example.com/2\">Two</a></p></body></html>";
                using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank"))
                {
                    Aspose.Html.Collections.HTMLCollection links = document.GetElementsByTagName("a");
                    System.Collections.Generic.List<Aspose.Html.Dom.Element> linkList = new System.Collections.Generic.List<Aspose.Html.Dom.Element>();
                    for (int i = 0; i < links.Length; i++)
                    {
                        linkList.Add((Aspose.Html.Dom.Element)links[i]);
                    }
                    foreach (Aspose.Html.Dom.Element link in linkList)
                    {
                        Aspose.Html.Dom.Element clone = (Aspose.Html.Dom.Element)link.CloneNode(true);
                        Aspose.Html.Dom.Node parent = link.ParentNode;
                        if (parent != null)
                        {
                            Aspose.Html.Dom.Node next = link.NextSibling;
                            if (next != null)
                            {
                                parent.InsertBefore(clone, next);
                            }
                            else
                            {
                                parent.AppendChild(clone);
                            }
                        }
                    }
                    string outputPath = "links_duplicated.html";
                    document.Save(outputPath);
                }
            }
            catch (System.Exception ex)
            {
                System.Console.WriteLine(ex.Message);
            }
        }
    }
}