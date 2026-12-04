// Detect and extract all comment nodes that contain TODO markers for development tracking.

using System;
using System.Collections.Generic;
using System.IO;
using Aspose.Html;
using Aspose.Html.Dom;

class Program
{
    static void Main()
    {
        try
        {
            // Input and output paths
            string inputPath = "sample.html";
            string outputPath = "output.html";

            // Create a minimal sample HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleContent = "<html><!-- TODO: fix header --><body><!-- Note: not a todo --><!-- TODO: add footer --><p>Hello</p></body></html>";
                File.WriteAllText(inputPath, sampleContent);
            }

            // Load the HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Collect TODO comments
            List<string> todoComments = new List<string>();
            CollectTodoComments(document.DocumentElement, todoComments);

            // Output the extracted TODO comments
            Console.WriteLine("Extracted TODO comments:");
            foreach (string comment in todoComments)
            {
                Console.WriteLine("- " + comment);
            }

            // Optionally save the (unchanged) document
            document.Save(outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }

    static void CollectTodoComments(Node node, List<string> todos)
    {
        Node child = node.FirstChild;
        while (child != null)
        {
            Node next = child.NextSibling;

            if (child.NodeName == "#comment")
            {
                string commentText = child.NodeValue;
                if (!string.IsNullOrEmpty(commentText) && commentText.Contains("TODO"))
                {
                    todos.Add(commentText.Trim());
                }
            }
            else
            {
                CollectTodoComments(child, todos);
            }

            child = next;
        }
    }
}