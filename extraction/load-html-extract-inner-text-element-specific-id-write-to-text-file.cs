// Load HTML, extract inner text of element with specific ID and write it to a text file.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content with an element that has the target ID
            string html = "<html><body><div id='myElement'>Hello, Aspose!</div></body></html>";

            // Load the HTML from the string (using a dummy base URI)
            var document = new Aspose.Html.HTMLDocument(html, "about:blank");

            // Find the element by its ID
            var element = document.GetElementById("myElement");

            // Extract the inner text (TextContent) of the element
            string extractedText = element != null ? element.TextContent : string.Empty;

            // Write the extracted text to a file
            string outputPath = "extracted.txt";
            System.IO.File.WriteAllText(outputPath, extractedText);

            Console.WriteLine($"Text extracted and saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}