// Load supplied local HTML, extract its inline svg elements to uniquely named local SVG files, and save a local HTML index referencing the saved SVG files.

class Program
{
    static void Main()
    {
        try
        {
            string htmlPath = "input.html";
            if (!System.IO.File.Exists(htmlPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><body><h1>Sample</h1><svg width=\"100\" height=\"100\"><circle cx=\"50\" cy=\"50\" r=\"40\" stroke=\"green\" stroke-width=\"4\" fill=\"yellow\" /></svg></body></html>";
                System.IO.File.WriteAllText(htmlPath, sampleHtml);
            }

            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlPath);
            Aspose.Html.Collections.HTMLCollection svgs = document.GetElementsByTagName("svg");
            for (int i = 0; i < svgs.Length; i++)
            {
                Aspose.Html.HTMLElement svgElement = (Aspose.Html.HTMLElement)svgs[i];
                string markup = svgElement.OuterHTML;
                string fileName = $"svg_{i}.svg";
                Aspose.Html.Dom.Svg.SVGDocument svgDoc = new Aspose.Html.Dom.Svg.SVGDocument(markup, "about:blank");
                svgDoc.Save(fileName);
                Aspose.Html.Dom.Element imgElement = document.CreateElement("img");
                imgElement.SetAttribute("src", fileName);
                svgElement.ParentNode.ReplaceChild(imgElement, svgElement);
            }

            string indexPath = "index.html";
            document.Save(indexPath);
            System.Console.WriteLine($"Extracted {svgs.Length} SVG(s) and saved index to {indexPath}");
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}