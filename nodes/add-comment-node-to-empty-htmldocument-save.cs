// Add a comment node to an empty HTMLDocument and save as comment.html.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string outputPath = "comment.html";

            // Create an empty HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument();

            // Create a comment node
            Aspose.Html.Dom.Comment comment = document.CreateComment("This is a comment node added by Aspose.HTML");

            // Append the comment to the document
            document.AppendChild(comment);

            // Save the document
            document.Save(outputPath);

            System.Console.WriteLine($"Document saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            System.Console.WriteLine($"Error: {ex.Message}");
        }
    }
}