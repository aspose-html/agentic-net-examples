// Load page.html, insert a comment 'Start of section' after the first h2, and save comment_positioned.html.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "page.html";
            string outputPath = "comment_positioned.html";

            // Create a minimal sample file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<html><body><h2>Title</h2><p>Sample paragraph.</p></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document
            var document = new Aspose.Html.HTMLDocument(inputPath);

            // Find the first <h2> element
            var h2Collection = document.GetElementsByTagName("h2");
            if (h2Collection.Length > 0)
            {
                var h2 = h2Collection[0];
                // Create the comment node
                var commentNode = document.CreateComment("Start of section");
                // Insert the comment after the <h2>
                var parent = h2.ParentNode;
                parent.InsertBefore(commentNode, h2.NextSibling);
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