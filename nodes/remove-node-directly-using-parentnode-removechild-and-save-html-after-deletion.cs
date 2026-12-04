// Remove a node directly using node.ParentNode.RemoveChild(node)() and save the HTML after deletion.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.html";
            string outputPath = "output.html";

            // Create a minimal sample HTML file if it does not exist
            if (!System.IO.File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Test</title></head><body><div id=\"removeMe\">Delete this div</div><p>Keep this paragraph.</p></body></html>";
                System.IO.File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document
            var document = new Aspose.Html.HTMLDocument(inputPath);

            // Locate the node to remove (by id) and delete it using its parent
            var node = document.GetElementById("removeMe");
            if (node != null && node.ParentNode != null)
            {
                node.ParentNode.RemoveChild(node);
            }

            // Save the modified HTML
            document.Save(outputPath);
            Console.WriteLine($"Modified HTML saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}