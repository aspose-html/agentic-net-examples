// Generate a sitemap XML file alongside the HTML output to map converted pages.

using System;
using System.IO;
using System.Xml;
using Aspose.Html.Converters;
using Aspose.Html.Saving;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output paths
            string sourcePath = "input.html";
            string resultPath = "output.pdf";
            string sitemapPath = "sitemap.xml";

            // Create a minimal HTML file if it does not exist
            if (!File.Exists(sourcePath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello, Aspose.HTML!</h1></body></html>";
                File.WriteAllText(sourcePath, sampleHtml);
            }

            // Convert HTML to PDF
            PdfSaveOptions pdfOptions = new PdfSaveOptions();
            Aspose.Html.Converters.Converter.ConvertHTML(sourcePath, pdfOptions, resultPath);

            // Generate a simple sitemap XML file
            XmlDocument sitemapDoc = new XmlDocument();

            // Create XML declaration
            XmlDeclaration xmlDecl = sitemapDoc.CreateXmlDeclaration("1.0", "UTF-8", null);
            sitemapDoc.AppendChild(xmlDecl);

            // Create urlset element with namespace
            XmlElement urlset = sitemapDoc.CreateElement("urlset");
            urlset.SetAttribute("xmlns", "http://www.sitemaps.org/schemas/sitemap/0.9");
            sitemapDoc.AppendChild(urlset);

            // Add a single url entry for the converted PDF
            XmlElement urlElement = sitemapDoc.CreateElement("url");
            XmlElement locElement = sitemapDoc.CreateElement("loc");
            // Use absolute file URI for the location
            string absoluteUri = new Uri(Path.GetFullPath(resultPath)).AbsoluteUri;
            locElement.InnerText = absoluteUri;
            urlElement.AppendChild(locElement);
            urlset.AppendChild(urlElement);

            // Save the sitemap XML
            sitemapDoc.Save(sitemapPath);

            Console.WriteLine("Conversion completed successfully.");
            Console.WriteLine($"PDF saved to: {resultPath}");
            Console.WriteLine($"Sitemap saved to: {sitemapPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred:");
            Console.WriteLine(ex.Message);
        }
    }
}