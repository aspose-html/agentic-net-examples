// Load a local HTML document, create a comment node using CreateComment('Generated comment'), append it to the head, and export the comment text to a file.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "input.html";
            string outputPath = "comment.txt";

            // Create a minimal HTML file if it does not exist
            if (!System.IO.File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><p>Sample content</p></body></html>";
                System.IO.File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the local HTML document
            var document = new Aspose.Html.HTMLDocument(inputPath);

            // Retrieve the <head> element
            var heads = document.GetElementsByTagName("head");
            if (heads.Length == 0)
                throw new Exception("Head element not found.");

            var head = (Aspose.Html.HTMLElement)heads[0];

            // Create a comment node
            var comment = document.CreateComment("Generated comment");

            // Append the comment to the head
            head.AppendChild(comment);

            // Export the comment text to a file
            System.IO.File.WriteAllText(outputPath, comment.Data);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}