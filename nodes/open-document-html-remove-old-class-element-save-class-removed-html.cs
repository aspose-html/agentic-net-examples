// Open document.html, remove element with class 'old' from DOM, and save class_removed.html.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "document.html";
            string outputPath = "class_removed.html";

            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath))
            {
                Aspose.Html.Collections.NodeList nodes = document.QuerySelectorAll(".old");
                for (int i = nodes.Length - 1; i >= 0; i--)
                {
                    Aspose.Html.Dom.Element element = (Aspose.Html.Dom.Element)nodes[i];
                    if (element.ParentNode != null)
                    {
                        element.ParentNode.RemoveChild(element);
                    }
                }

                document.Save(outputPath);
            }
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}