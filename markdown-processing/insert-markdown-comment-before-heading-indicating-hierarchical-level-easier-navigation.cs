// Insert a Markdown comment before each heading indicating its hierarchical level for easier navigation.

// # Program Class
using System;
using System.IO;

class Program
{
    // # Main Method
    static void Main()
    {
        try
        {
            // # Input and Output Paths
            string inputPath = "sample.html";
            string outputPath = "output.html";

            // # Create Sample Input File if Missing
            if (!File.Exists(inputPath))
            {
                File.WriteAllText(inputPath,
                    "<!DOCTYPE html><html><head><!-- head comment --><title>Test</title></head><body><!-- body comment --><p>Hello World</p></body></html>");
            }

            // # Load HTML Document
            var document = new Aspose.Html.HTMLDocument(inputPath);

            // # Remove HTML Comments Recursively
            RemoveComments(document.DocumentElement);

            // # Save Modified Document
            document.Save(outputPath);
            Console.WriteLine($"Comments removed and saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }

    // # Recursive Comment Removal Method
    static void RemoveComments(Aspose.Html.Dom.Node node)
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