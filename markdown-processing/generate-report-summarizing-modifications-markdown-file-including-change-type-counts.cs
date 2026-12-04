// Generate a report summarizing all modifications made to a Markdown file, including counts of each change type.

using System;
using System.IO;
using System.Xml;

class Program
{
    static void Main()
    {
        try
        {
            // Define file paths
            string sourcePath = "sample.md";
            string outputHtml = "output.html";
            string reportPath = "report.xml";

            // Create a sample Markdown file
            string markdownContent = "# Title\n\nSome introductory text.\n\n## Section 1\n\n- Item 1\n- Item 2\n\n![Sample Image](image.png)\n\n[Example Link](https://example.com)";
            File.WriteAllText(sourcePath, markdownContent);

            // Convert Markdown to HTMLDocument
            Aspose.Html.HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(sourcePath);

            // Save the HTML output
            document.Save(outputHtml);

            // Count various elements in the generated HTML
            int headingCount = 0;
            for (int i = 1; i <= 6; i++)
            {
                string tag = "h" + i;
                headingCount += document.GetElementsByTagName(tag).Length;
            }
            int linkCount = document.GetElementsByTagName("a").Length;
            int imageCount = document.GetElementsByTagName("img").Length;
            int listCount = document.GetElementsByTagName("ul").Length + document.GetElementsByTagName("ol").Length;

            // Build XML report
            XmlDocument xmlDoc = new XmlDocument();
            XmlElement root = xmlDoc.CreateElement("Report");
            xmlDoc.AppendChild(root);

            XmlElement headingsElem = xmlDoc.CreateElement("Headings");
            headingsElem.SetAttribute("count", headingCount.ToString());
            root.AppendChild(headingsElem);

            XmlElement linksElem = xmlDoc.CreateElement("Links");
            linksElem.SetAttribute("count", linkCount.ToString());
            root.AppendChild(linksElem);

            XmlElement imagesElem = xmlDoc.CreateElement("Images");
            imagesElem.SetAttribute("count", imageCount.ToString());
            root.AppendChild(imagesElem);

            XmlElement listsElem = xmlDoc.CreateElement("Lists");
            listsElem.SetAttribute("count", listCount.ToString());
            root.AppendChild(listsElem);

            // Save the report
            xmlDoc.Save(reportPath);

            Console.WriteLine("Conversion and report generation completed successfully.");
            Console.WriteLine($"HTML output: {Path.GetFullPath(outputHtml)}");
            Console.WriteLine($"Report output: {Path.GetFullPath(reportPath)}");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred:");
            Console.WriteLine(ex.Message);
        }
    }
}