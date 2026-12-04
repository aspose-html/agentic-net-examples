// Replace all <b> tags with <strong> tags to improve semantic markup throughout the document.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content with <b> tags
            string htmlContent = "<html><body><p>This is <b>bold</b> and <b>strong</b> text.</p></body></html>";

            // Load the HTML document from the string (base URI is a placeholder)
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Get all <b> elements
            Aspose.Html.Collections.HTMLCollection bElements = document.GetElementsByTagName("b");

            // Replace each <b> with <strong>
            for (int i = bElements.Length - 1; i >= 0; i--)
            {
                var bElement = (Aspose.Html.HTMLElement)bElements[i];
                var strongElement = (Aspose.Html.HTMLElement)document.CreateElement("strong");
                strongElement.InnerHTML = bElement.InnerHTML;
                var parent = bElement.ParentNode;
                parent.ReplaceChild(strongElement, bElement);
            }

            // Save the modified document
            string outputPath = "output.html";
            document.Save(outputPath);

            Console.WriteLine($"Document saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}