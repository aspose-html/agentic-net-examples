// Remove all empty paragraph tags that contain only whitespace characters in the document.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content with empty paragraphs
            string htmlContent = @"
                <html>
                    <body>
                        <p>First paragraph.</p>
                        <p>   </p>
                        <p>
                        </p>
                        <p>Second paragraph.</p>
                        <p>\t\n</p>
                    </body>
                </html>";

            // Load document from string (inline HTML)
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Get all paragraph elements
            Aspose.Html.Collections.HTMLCollection paragraphs = document.GetElementsByTagName("p");

            // Iterate backwards and remove empty paragraphs (whitespace only)
            for (int i = paragraphs.Length - 1; i >= 0; i--)
            {
                Aspose.Html.Dom.Element paragraph = (Aspose.Html.Dom.Element)paragraphs[i];
                if (paragraph.TextContent.Trim().Length == 0 && paragraph.ParentNode != null)
                {
                    paragraph.ParentNode.RemoveChild(paragraph);
                }
            }

            // Save the modified document
            string outputPath = "output.html";
            document.Save(outputPath);

            Console.WriteLine($"Modified HTML saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}