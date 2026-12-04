// Load a local HTML document, create a DocumentFragment, add a table and a caption, append to a section, and write the section's HTML to a file.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Dom;
using Aspose.Html.Collections;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output paths
            string inputPath = "input.html";
            string outputPath = "section.html";

            // Ensure a minimal input HTML file exists
            if (!File.Exists(inputPath))
            {
                string minimalHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><section></section></body></html>";
                File.WriteAllText(inputPath, minimalHtml);
            }

            // Load the local HTML document
            HTMLDocument doc = new HTMLDocument(inputPath);

            // Create a DocumentFragment
            DocumentFragment fragment = (DocumentFragment)doc.CreateDocumentFragment();

            // Create a table element
            HTMLTableElement table = (HTMLTableElement)doc.CreateElement("table");

            // Create and add a caption to the table
            HTMLElement caption = (HTMLElement)doc.CreateElement("caption");
            caption.AppendChild(doc.CreateTextNode("Sample Table"));
            table.AppendChild(caption);

            // Add a simple row with a cell
            HTMLTableRowElement row = (HTMLTableRowElement)table.InsertRow(0);
            HTMLTableCellElement cell = (HTMLTableCellElement)row.InsertCell(0);
            cell.TextContent = "Cell 1";

            // Append the table to the fragment
            fragment.AppendChild(table);

            // Locate or create a <section> element in the document
            HTMLCollection sections = doc.GetElementsByTagName("section");
            HTMLElement section;
            if (sections.Length > 0)
            {
                section = (HTMLElement)sections[0];
            }
            else
            {
                section = (HTMLElement)doc.CreateElement("section");
                doc.Body.AppendChild(section);
            }

            // Append the fragment to the section
            section.AppendChild(fragment);

            // Write the section's inner HTML to a file
            string sectionHtml = ((HTMLElement)section).InnerHTML;
            File.WriteAllText(outputPath, sectionHtml);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}