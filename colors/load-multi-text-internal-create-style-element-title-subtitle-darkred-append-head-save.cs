// Load multi_text_internal.html, create style element with .title, .subtitle { color: DarkRed; }, append to head, save multi_text_internal.html.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "multi_text_internal.html";

            // Load the HTML document from the file
            var document = new Aspose.Html.HTMLDocument(inputPath);

            // Get the <head> element
            var headNode = System.Linq.Enumerable.First(document.GetElementsByTagName("head"));
            var head = headNode as Aspose.Html.HTMLElement;
            if (head == null)
            {
                Console.WriteLine("Head element not found.");
                return;
            }

            // Create a <style> element with the desired CSS
            var style = document.CreateElement("style");
            style.TextContent = ".title, .subtitle { color: DarkRed; }";

            // Append the style element to the head
            head.AppendChild(style);

            // Save the modified document back to the same file
            document.Save(inputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}