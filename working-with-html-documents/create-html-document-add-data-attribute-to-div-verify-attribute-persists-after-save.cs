// Create an HTML document, add a data‑attribute to a div, and verify attribute persists after save.

class Program
{
    static void Main()
    {
        try
        {
            string outputPath = "output.html";

            Aspose.Html.HTMLDocument doc = new Aspose.Html.HTMLDocument();
            Aspose.Html.HTMLElement div = (Aspose.Html.HTMLElement)doc.CreateElement("div");
            div.SetAttribute("data-test", "value");
            doc.Body.AppendChild(div);
            doc.Save(outputPath);

            Aspose.Html.HTMLDocument loadedDoc = new Aspose.Html.HTMLDocument(outputPath);
            Aspose.Html.Collections.HTMLCollection divs = loadedDoc.GetElementsByTagName("div");
            bool attributeFound = false;
            for (int i = 0; i < divs.Length; i++)
            {
                Aspose.Html.Dom.Element el = (Aspose.Html.Dom.Element)divs[i];
                if (el.GetAttribute("data-test") == "value")
                {
                    attributeFound = true;
                    break;
                }
            }

            System.Console.WriteLine(attributeFound ? "Attribute persisted after save." : "Attribute not found after save.");
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}