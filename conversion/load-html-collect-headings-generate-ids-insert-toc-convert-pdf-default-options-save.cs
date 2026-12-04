// Load HTML, collect headings, generate IDs, insert TOC, then convert to PDF with default options, save.

using System;
using System.IO;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Sample HTML content
            string htmlContent = "<html><head><title>Sample Document</title></head><body><h1>Introduction</h1><p>Welcome to the sample document.</p><h2>Section One</h2><p>Details of section one.</p><h2>Section Two</h2><p>Details of section two.</p></body></html>";

            // Load HTML from string (base URI is not needed for this example)
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Create TOC container
            Aspose.Html.Dom.Element tocDiv = document.CreateElement("div");
            tocDiv.SetAttribute("id", "toc");
            Aspose.Html.Dom.Element tocList = document.CreateElement("ul");

            // Heading tags to process
            string[] headingTags = new string[] { "h1", "h2", "h3", "h4", "h5", "h6" };

            foreach (string tag in headingTags)
            {
                Aspose.Html.Collections.HTMLCollection headings = document.GetElementsByTagName(tag);
                for (int i = 0; i < headings.Length; i++)
                {
                    Aspose.Html.Dom.Element heading = headings[i] as Aspose.Html.Dom.Element;
                    if (heading == null)
                        continue;

                    // Ensure the heading has an ID
                    string id = heading.GetAttribute("id");
                    if (string.IsNullOrEmpty(id))
                    {
                        id = $"{tag}_{i}";
                        heading.SetAttribute("id", id);
                    }

                    // Create list item with link to the heading
                    Aspose.Html.Dom.Element li = document.CreateElement("li");
                    Aspose.Html.Dom.Element a = document.CreateElement("a");
                    a.SetAttribute("href", $"#{id}");
                    a.TextContent = heading.TextContent;

                    li.AppendChild(a);
                    tocList.AppendChild(li);
                }
            }

            // Assemble TOC and insert at the beginning of the body
            tocDiv.AppendChild(tocList);
            Aspose.Html.Dom.Node firstBodyChild = document.Body.FirstChild;
            if (firstBodyChild != null)
                document.Body.InsertBefore(tocDiv, firstBodyChild);
            else
                document.Body.AppendChild(tocDiv);

            // Convert the modified HTML document to PDF
            string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "output.pdf");
            Aspose.Html.Saving.PdfSaveOptions pdfOptions = new Aspose.Html.Saving.PdfSaveOptions();
            Aspose.Html.Converters.Converter.ConvertHTML(document, pdfOptions, outputPath);

            Console.WriteLine($"PDF successfully saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred:");
            Console.WriteLine(ex.Message);
        }
    }
}