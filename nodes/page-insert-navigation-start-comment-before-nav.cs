// Open page.html, insert a comment 'Navigation start' before nav element, and save nav_comment.html.

using System;
using System.IO;
using Aspose.Html;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "page.html";
            string outputPath = "nav_comment.html";

            // Create a minimal sample file if it does not exist
            if (!File.Exists(inputPath))
            {
                File.WriteAllText(inputPath,
@"<!DOCTYPE html>
<html>
<head><title>Sample</title></head>
<body>
<nav>
    <ul><li>Home</li></ul>
</nav>
<p>Content here.</p>
</body>
</html>");
            }

            // Load the HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Find the first <nav> element
            Aspose.Html.Dom.Node navNode = document.QuerySelector("nav");
            if (navNode != null && navNode.ParentNode != null)
            {
                // Create comment node
                Aspose.Html.Dom.Comment commentNode = document.CreateComment("\nNavigation start\n");

                // Insert comment before the <nav> element
                navNode.ParentNode.InsertBefore(commentNode, navNode);
            }

            // Save the modified document
            document.Save(outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}