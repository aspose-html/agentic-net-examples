// Insert PDF bookmarks and TOC into document.html, then convert to PDF and save as document_complete.pdf.

using System;
using System.IO;

public class Program
{
    public static void Main()
    {
        try
        {
            string inputPath = "document.html";
            string outputPath = "document_complete.pdf";

            if (!File.Exists(inputPath))
            {
                File.WriteAllText(inputPath,
                    "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Section 1</h1><p>Content.</p><h2>Subsection</h2></body></html>");
            }

            var document = new Aspose.Html.HTMLDocument(inputPath);

            // Create Table of Contents
            var body = document.Body;
            var tocDiv = (Aspose.Html.HTMLElement)document.CreateElement("div");
            tocDiv.SetAttribute("id", "toc");
            var tocHeader = (Aspose.Html.HTMLElement)document.CreateElement("h2");
            tocHeader.TextContent = "Table of Contents";
            tocDiv.AppendChild(tocHeader);
            var ul = (Aspose.Html.HTMLElement)document.CreateElement("ul");
            tocDiv.AppendChild(ul);

            string[] headingTags = { "h1", "h2", "h3", "h4", "h5", "h6" };
            int idCounter = 0;

            foreach (var tag in headingTags)
            {
                var collection = document.GetElementsByTagName(tag);
                for (int i = 0; i < collection.Length; i++)
                {
                    var heading = (Aspose.Html.HTMLElement)collection[i];
                    string id = heading.GetAttribute("id");
                    if (string.IsNullOrEmpty(id))
                    {
                        id = "heading_" + idCounter++;
                        heading.SetAttribute("id", id);
                    }

                    var li = (Aspose.Html.HTMLElement)document.CreateElement("li");
                    var a = (Aspose.Html.HTMLElement)document.CreateElement("a");
                    a.SetAttribute("href", "#" + id);
                    a.TextContent = heading.TextContent;
                    li.AppendChild(a);
                    ul.AppendChild(li);
                }
            }

            // Insert TOC at the beginning of the body
            if (body.FirstChild != null)
            {
                body.InsertBefore(tocDiv, body.FirstChild);
            }
            else
            {
                body.AppendChild(tocDiv);
            }

            var options = new Aspose.Html.Saving.PdfSaveOptions();
            options.JpegQuality = 90;

            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);
            Console.WriteLine("Conversion completed: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}