// Load a local HTML document, replace a paragraph with a newly created blockquote via ReplaceChild, and save the parent element's inner HTML.

namespace Example
{
    class Program
    {
        static void Main()
        {
            try
            {
                // Prepare a minimal sample HTML file
                string inputPath = "sample.html";
                if (!System.IO.File.Exists(inputPath))
                {
                    string sampleHtml = "<html><body><p>Original paragraph.</p></body></html>";
                    System.IO.File.WriteAllText(inputPath, sampleHtml);
                }

                // Load the local HTML document
                var document = new Aspose.Html.HTMLDocument(inputPath);

                // Locate the first <p> element
                var paragraphs = document.Body.GetElementsByTagName("p");
                if (paragraphs.Length == 0)
                {
                    System.Console.WriteLine("No paragraph element found.");
                    return;
                }
                var paragraph = (Aspose.Html.HTMLElement)paragraphs[0];

                // Create a new <blockquote> element with text
                var blockquote = (Aspose.Html.HTMLElement)document.CreateElement("blockquote");
                var textNode = document.CreateTextNode("This is a blockquote.");
                blockquote.AppendChild(textNode);

                // Replace the paragraph with the blockquote
                var parent = paragraph.ParentNode;
                parent.ReplaceChild(blockquote, paragraph);

                // Retrieve the parent element's inner HTML
                var parentElement = (Aspose.Html.HTMLElement)parent;
                string innerHtml = parentElement.InnerHTML;

                // Save the inner HTML to an output file
                string outputPath = "output.html";
                System.IO.File.WriteAllText(outputPath, innerHtml);

                System.Console.WriteLine("Paragraph replaced. Parent inner HTML saved to " + outputPath);
            }
            catch (System.Exception ex)
            {
                System.Console.WriteLine("Error: " + ex.Message);
            }
        }
    }
}