// Set the maxlength attribute of an input field dynamically from XML configuration values.

using System;
using System.IO;
using System.Xml;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content with an input element
            string htmlContent = "<!DOCTYPE html><html><body><input id=\"myInput\" type=\"text\" /></body></html>";
            // Load HTML document from the string
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Sample XML configuration defining maxlength for the input
            string xmlContent = "<config><input id=\"myInput\" maxlength=\"10\" /></config>";
            var xmlDoc = new XmlDocument();
            xmlDoc.LoadXml(xmlContent);

            // Retrieve the maxlength value from the XML configuration
            XmlNode inputNode = xmlDoc.SelectSingleNode("//input[@id='myInput']");
            if (inputNode != null && inputNode.Attributes != null)
            {
                XmlAttribute maxlengthAttr = inputNode.Attributes["maxlength"];
                if (maxlengthAttr != null)
                {
                    string maxlengthValue = maxlengthAttr.Value;

                    // Find the corresponding input element in the HTML document
                    Aspose.Html.Dom.Element inputElement = document.QuerySelector("input#myInput");
                    if (inputElement != null)
                    {
                        // Set the maxlength attribute dynamically
                        inputElement.SetAttribute("maxlength", maxlengthValue);
                    }
                }
            }

            // Save the modified HTML document to a file
            string outputPath = "output.html";
            document.Save(outputPath);
            Console.WriteLine("Modified HTML saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}