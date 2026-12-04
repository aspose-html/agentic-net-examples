// Set the disabled attribute on form inputs conditionally based on values in the XML data.

using System;
using System.IO;
using System.Xml;
using Aspose.Html;
using Aspose.Html.Collections;
using Aspose.Html.Dom;

class Program
{
    static void Main()
    {
        try
        {
            // Sample XML data
            string xmlContent = @"<root>
    <field name='username' disabled='true' />
    <field name='email' disabled='false' />
</root>";
            // Load XML into XmlDocument
            XmlDocument xmlDoc = new XmlDocument();
            xmlDoc.LoadXml(xmlContent);

            // Sample HTML content
            string htmlContent = @"<html>
<body>
    <form>
        <input type='text' name='username' />
        <input type='email' name='email' />
    </form>
</body>
</html>";

            // Create HTML document from inline content
            HTMLDocument htmlDoc = new HTMLDocument(htmlContent, "about:blank");

            // Select all input elements
            Aspose.Html.Collections.NodeList inputs = htmlDoc.QuerySelectorAll("input");

            for (int i = 0; i < inputs.Length; i++)
            {
                Element inputElement = (Element)inputs[i];
                string name = inputElement.GetAttribute("name");
                if (string.IsNullOrEmpty(name))
                    continue;

                // Find corresponding field in XML
                XmlNode fieldNode = xmlDoc.SelectSingleNode($"/root/field[@name='{name}']");
                if (fieldNode != null && fieldNode.Attributes != null)
                {
                    string disabledAttr = fieldNode.Attributes["disabled"]?.Value;
                    if (string.Equals(disabledAttr, "true", StringComparison.OrdinalIgnoreCase))
                    {
                        // Set disabled attribute
                        inputElement.SetAttribute("disabled", "disabled");
                    }
                    else
                    {
                        // Ensure disabled attribute is removed
                        inputElement.RemoveAttribute("disabled");
                    }
                }
                else
                {
                    // No matching XML entry; remove disabled attribute
                    inputElement.RemoveAttribute("disabled");
                }
            }

            // Save modified HTML to file
            string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "output.html");
            htmlDoc.Save(outputPath);
            Console.WriteLine($"Modified HTML saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}