// Use inline expressions to set attribute values dynamically from XML nodes and save resulting HTML file.

class Program
{
    static void Main()
    {
        try
        {
            // Sample XML content
            string xmlContent = "<root><item id='123' name='Sample'></item></root>";
            System.Xml.XmlDocument xmlDoc = new System.Xml.XmlDocument();
            xmlDoc.LoadXml(xmlContent);
            System.Xml.XmlNode itemNode = xmlDoc.SelectSingleNode("//item");
            string idValue = itemNode?.Attributes["id"]?.Value ?? "";
            string nameValue = itemNode?.Attributes["name"]?.Value ?? "";

            // Create an HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument();
            Aspose.Html.HTMLElement body = document.Body;
            Aspose.Html.HTMLParagraphElement paragraph = (Aspose.Html.HTMLParagraphElement)document.CreateElement("p");

            // Set attributes dynamically using values from XML
            paragraph.SetAttribute("data-id", idValue);
            paragraph.SetAttribute("title", $"Item name is {nameValue}");

            // Add text content
            Aspose.Html.Dom.Text textNode = document.CreateTextNode($"Item: {nameValue}");
            paragraph.AppendChild(textNode);
            body.AppendChild(paragraph);

            // Save the resulting HTML file
            string outputPath = "output.html";
            document.Save(outputPath);
            System.Console.WriteLine($"HTML document saved to: {outputPath}");
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine($"Error: {ex.Message}");
        }
    }
}