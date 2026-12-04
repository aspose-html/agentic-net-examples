// Compare two HTML documents and generate a diff report highlighting added and removed nodes.

using System;
using System.IO;
using System.Text;
using System.Collections.Generic;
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
            string inputPath1 = "input1.html";
            string inputPath2 = "input2.html";
            string outputPath = "diff_report.txt";

            // Create minimal sample HTML files if they do not exist
            if (!File.Exists(inputPath1))
            {
                File.WriteAllText(inputPath1, "<!DOCTYPE html><html><body><p>First document</p><div>Common</div></body></html>");
            }
            if (!File.Exists(inputPath2))
            {
                File.WriteAllText(inputPath2, "<!DOCTYPE html><html><body><p>Second document</p><div>Common</div><span>Added node</span></body></html>");
            }

            // Load the two HTML documents
            HTMLDocument document1 = new HTMLDocument(inputPath1);
            HTMLDocument document2 = new HTMLDocument(inputPath2);

            // Remove comments from both documents
            RemoveComments(document1.DocumentElement);
            RemoveComments(document2.DocumentElement);

            // Get the inner HTML of the <body> element from each document
            HTMLCollection bodies1 = document1.GetElementsByTagName("body");
            HTMLCollection bodies2 = document2.GetElementsByTagName("body");
            if (bodies1.Length == 0 || bodies2.Length == 0)
                throw new Exception("Both documents must contain a <body> element.");

            HTMLElement body1 = (HTMLElement)bodies1[0];
            HTMLElement body2 = (HTMLElement)bodies2[0];

            string html1 = body1.InnerHTML;
            string html2 = body2.InnerHTML;

            // Split the HTML into lines for simple line‑by‑line diff
            string[] lines1 = html1.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
            string[] lines2 = html2.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);

            var set1 = new HashSet<string>(lines1);
            var set2 = new HashSet<string>(lines2);

            var reportBuilder = new StringBuilder();
            reportBuilder.AppendLine("=== Diff Report ===");
            reportBuilder.AppendLine();

            // Detect added lines (present in document2 but not in document1)
            reportBuilder.AppendLine("Added nodes:");
            foreach (var line in set2)
            {
                if (!set1.Contains(line))
                {
                    reportBuilder.AppendLine("[Added] " + line.Trim());
                }
            }
            reportBuilder.AppendLine();

            // Detect removed lines (present in document1 but not in document2)
            reportBuilder.AppendLine("Removed nodes:");
            foreach (var line in set1)
            {
                if (!set2.Contains(line))
                {
                    reportBuilder.AppendLine("[Removed] " + line.Trim());
                }
            }

            // Save the diff report to a file
            File.WriteAllText(outputPath, reportBuilder.ToString(), Encoding.UTF8);
            Console.WriteLine("Diff report generated at: " + Path.GetFullPath(outputPath));
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }

    static void RemoveComments(Node node)
    {
        var child = node.FirstChild;
        while (child != null)
        {
            var next = child.NextSibling;
            if (child.NodeName == "#comment")
            {
                node.RemoveChild(child);
            }
            else
            {
                RemoveComments(child);
            }
            child = next;
        }
    }
}