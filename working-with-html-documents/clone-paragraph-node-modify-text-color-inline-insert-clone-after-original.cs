// Clone a paragraph node, modify its text color inline, and insert the clone after the original.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content with a paragraph
            string htmlContent = "<html><body><p>Hello World</p></body></html>";
            string baseUri = "about:blank";

            // Load the HTML document from the string content
            var document = new Aspose.Html.HTMLDocument(htmlContent, baseUri);

            // Get the first <p> element
            var paragraphs = document.GetElementsByTagName("p");
            var originalParagraph = (Aspose.Html.HTMLElement)paragraphs[0];

            // Clone the paragraph (deep clone)
            var clonedNode = originalParagraph.CloneNode(true);
            var clonedParagraph = (Aspose.Html.HTMLElement)clonedNode;

            // Modify the cloned paragraph's text color inline
            clonedParagraph.Style.Color = "red";

            // Insert the cloned paragraph after the original
            var parent = originalParagraph.ParentNode as Aspose.Html.Dom.Element;
            parent.InsertBefore(clonedParagraph, originalParagraph.NextSibling);

            // Save the modified document
            string outputPath = "output.html";
            document.Save(outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}