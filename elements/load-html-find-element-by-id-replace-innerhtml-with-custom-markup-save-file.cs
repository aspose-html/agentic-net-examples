// Load HTML, find element by ID, replace its InnerHTML with custom markup, and save the file.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content with an element that has an ID
            string htmlContent = "<html><body><div id='myDiv'>Original content</div></body></html>";

            // Load the HTML from the string (two‑argument constructor)
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Find the element by its ID
            var element = document.GetElementById("myDiv") as Aspose.Html.HTMLElement;

            if (element != null)
            {
                // Replace its inner HTML with custom markup
                element.InnerHTML = "<p>New <strong>markup</strong> inserted.</p>";
            }

            // Save the modified document to a file
            string outputPath = "output.html";
            document.Save(outputPath);

            Console.WriteLine($"Modified HTML saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}