// Generate an email-compatible HTML template with inline styles, populate from XML, and save email body HTML.

using System;
using System.IO;
using System.Xml;
using Aspose.Html;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare output directory
            string outputDir = "Output";
            System.IO.Directory.CreateDirectory(outputDir);
            string outputPath = System.IO.Path.Combine(outputDir, "email.html");

            // Sample XML content
            string xmlContent = @"<Email><Title>Welcome to Our Service</Title><Body>Thank you for joining us. We hope you enjoy our platform.</Body></Email>";
            XmlDocument xmlDoc = new XmlDocument();
            xmlDoc.LoadXml(xmlContent);
            XmlNode titleNode = xmlDoc.SelectSingleNode("/Email/Title");
            XmlNode bodyNode = xmlDoc.SelectSingleNode("/Email/Body");
            string titleText = titleNode != null ? titleNode.InnerText : "No Title";
            string bodyText = bodyNode != null ? bodyNode.InnerText : "No Body";

            // Email-compatible HTML template with placeholders
            string htmlTemplate = @"<html><body><h1></h1><p></p></body></html>";

            // Load HTML into Aspose.Html.HTMLDocument (inline content)
            HTMLDocument document = new HTMLDocument(htmlTemplate, "about:blank");

            // Set title
            var h1Collection = document.GetElementsByTagName("h1");
            if (h1Collection.Length > 0)
            {
                HTMLElement h1 = (HTMLElement)h1Collection[0];
                h1.TextContent = titleText;
                h1.SetAttribute("style", "color:#333333;font-size:24px;margin:0;padding:0;");
            }

            // Set body paragraph
            var pCollection = document.GetElementsByTagName("p");
            if (pCollection.Length > 0)
            {
                HTMLElement p = (HTMLElement)pCollection[0];
                p.TextContent = bodyText;
                p.SetAttribute("style", "color:#555555;font-size:16px;line-height:1.5;margin:0;padding:0;");
            }

            // Save the final email HTML
            document.Save(outputPath);
            Console.WriteLine("Email HTML saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}