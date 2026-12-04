// Extract anchor text and href attributes from links inside table cells, writing each pair to a TXT report.

using System;
using System.Collections.Generic;
using System.IO;
using Aspose.Html;
using Aspose.Html.Collections;
using Aspose.Html.Dom;
using Aspose.Html;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Sample HTML content with a table containing links
            string htmlContent = @"
                <html>
                    <body>
                        <table>
                            <tr>
                                <td><a href=""https://example.com/page1"">Page 1</a></td>
                                <td><a href=""https://example.com/page2"">Page 2</a></td>
                            </tr>
                            <tr>
                                <td><a href=""https://example.com/page3"">Page 3</a></td>
                                <td>No link here</td>
                            </tr>
                        </table>
                    </body>
                </html>";

            // Load HTML from string (inline content)
            using (HTMLDocument document = new HTMLDocument(htmlContent, "about:blank"))
            {
                // Collection to hold report lines
                List<string> reportLines = new List<string>();

                // Get all table elements
                HTMLCollection tables = document.GetElementsByTagName("table");
                for (int t = 0; t < tables.Length; t++)
                {
                    HTMLElement htmlTable = tables[t] as HTMLElement;
                    if (htmlTable != null)
                    {
                        // Get all anchor elements within the current table
                        HTMLCollection links = htmlTable.GetElementsByTagName("a");
                        for (int i = 0; i < links.Length; i++)
                        {
                            Element link = links[i];
                            string href = link.GetAttribute("href");
                            string text = link.TextContent != null ? link.TextContent.Trim() : string.Empty;

                            if (!string.IsNullOrEmpty(href))
                            {
                                // Add a line with text and href to the report
                                reportLines.Add($"{text}\t{href}");
                            }
                        }
                    }
                }

                // Write the report to a text file
                string outputPath = "report.txt";
                File.WriteAllLines(outputPath, reportLines);
                Console.WriteLine($"Report generated: {Path.GetFullPath(outputPath)}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}