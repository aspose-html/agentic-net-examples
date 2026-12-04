// Convert supplied local HTML to PDF with bookmarks built from its heading IDs using the documented HTMLTemplateElement navigation metadata recipe.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Saving;
using Aspose.Html.Converters;
using Aspose.Html.Dom;
using Aspose.Html.Collections;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.html";
            string outputPath = "output.pdf";

            if (!File.Exists(inputPath))
            {
                string sampleHtml = @"<!DOCTYPE html>
<html>
<head><title>Sample Document</title></head>
<body>
<h1 id=""intro"">Introduction</h1>
<p>Welcome to the sample document.</p>
<h2 id=""section1"">Section 1</h2>
<p>Details of section 1.</p>
<h2 id=""section2"">Section 2</h2>
<p>Details of section 2.</p>
<h3 id=""subsection"">Subsection</h3>
<p>More details.</p>
</body>
</html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Create a <nav> element to hold bookmarks
            Aspose.Html.HTMLElement navElement = (Aspose.Html.HTMLElement)document.CreateElement("nav");
            navElement.SetAttribute("style", "display:none;"); // hide navigation in the rendered PDF

            // Select all heading elements (h1-h6)
            Aspose.Html.Collections.NodeList headings = document.QuerySelectorAll("h1, h2, h3, h4, h5, h6");

            for (int i = 0; i < headings.Length; i++)
            {
                Node node = headings[i];
                Aspose.Html.HTMLElement heading = node as Aspose.Html.HTMLElement;
                if (heading == null) continue;

                // Ensure the heading has an ID
                string id = heading.GetAttribute("id");
                if (string.IsNullOrEmpty(id))
                {
                    // Generate an ID based on the heading text
                    id = "heading_" + i;
                    heading.SetAttribute("id", id);
                }

                // Create an <a> element linking to the heading
                Aspose.Html.HTMLElement link = (Aspose.Html.HTMLElement)document.CreateElement("a");
                link.SetAttribute("href", "#" + id);
                link.TextContent = heading.TextContent;

                // Append the link to the navigation element
                navElement.AppendChild(link);
            }

            // Insert the navigation element at the beginning of the body
            if (document.Body != null)
            {
                Node firstChild = document.Body.FirstChild;
                if (firstChild != null)
                {
                    document.Body.InsertBefore(navElement, firstChild);
                }
                else
                {
                    document.Body.AppendChild(navElement);
                }
            }

            // Convert the modified HTML document to PDF with bookmarks
            Aspose.Html.Saving.PdfSaveOptions pdfOptions = new Aspose.Html.Saving.PdfSaveOptions();
            Aspose.Html.Converters.Converter.ConvertHTML(document, pdfOptions, outputPath);

            Console.WriteLine("PDF conversion completed successfully. Output file: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}