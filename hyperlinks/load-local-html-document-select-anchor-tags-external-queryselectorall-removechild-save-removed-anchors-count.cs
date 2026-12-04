// Load a local HTML document, select all anchor tags with QuerySelectorAll('a.external'), remove each using RemoveChild, and save the number of removed anchors.

using System;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Define input and output file paths
            string inputPath = "input.html";
            string outputPath = "output.html";

            // Create a minimal sample HTML file if it does not exist
            if (!System.IO.File.Exists(inputPath))
            {
                string sampleHtml = @"
<!DOCTYPE html>
<html>
<head><title>Sample</title></head>
<body>
    <a href=""https://example.com/1"" class=""external"">Link 1</a>
    <a href=""https://example.com/2"">Link 2</a>
    <a href=""https://example.com/3"" class=""external"">Link 3</a>
    <a href=""https://example.com/4"" class=""external"">Link 4</a>
</body>
</html>";
                System.IO.File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Select all anchor tags with class 'external'
            Aspose.Html.Collections.NodeList anchors = document.QuerySelectorAll("a.external");

            int removedCount = 0;

            // Iterate backwards and remove each anchor
            for (int i = anchors.Length - 1; i >= 0; i--)
            {
                Aspose.Html.Dom.Node node = anchors[i];
                if (node != null && node.ParentNode != null)
                {
                    node.ParentNode.RemoveChild(node);
                    removedCount++;
                }
            }

            // Save the modified document
            document.Save(outputPath);

            // Output the number of removed anchors
            System.Console.WriteLine($"Removed anchors: {removedCount}");
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}