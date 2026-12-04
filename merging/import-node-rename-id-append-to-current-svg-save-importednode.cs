// Import a node from another SVGDocument, rename its id, append to current SVG, and save to importednode.svg.

public class Program
{
    public static void Main()
    {
        try
        {
            string svgContent1 = "<svg xmlns=\"http://www.w3.org/2000/svg\"><rect id=\"rect1\" width=\"100\" height=\"100\" fill=\"red\"/></svg>";
            string svgContent2 = "<svg xmlns=\"http://www.w3.org/2000/svg\"><circle id=\"circle1\" cx=\"50\" cy=\"50\" r=\"40\" fill=\"blue\"/></svg>";
            string outputPath = "importednode.svg";

            using (Aspose.Html.Dom.Svg.SVGDocument doc1 = new Aspose.Html.Dom.Svg.SVGDocument(svgContent1, "about:blank"))
            {
                using (Aspose.Html.Dom.Svg.SVGDocument doc2 = new Aspose.Html.Dom.Svg.SVGDocument(svgContent2, "about:blank"))
                {
                    Aspose.Html.Dom.Node nodeToImport = doc2.DocumentElement.FirstChild;
                    Aspose.Html.Dom.Node importedNode = doc1.ImportNode(nodeToImport, true);
                    Aspose.Html.Dom.Element importedElement = importedNode as Aspose.Html.Dom.Element;
                    if (importedElement != null)
                    {
                        importedElement.SetAttribute("id", "importedCircle");
                    }
                    doc1.DocumentElement.AppendChild(importedNode);
                }
                doc1.Save(outputPath);
            }

            System.Console.WriteLine("SVG saved to " + outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}