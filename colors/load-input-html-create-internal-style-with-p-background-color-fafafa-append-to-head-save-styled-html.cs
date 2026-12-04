// Load input.html, create internal style element with rule p { background-color:#FAFAFA; }, append to head, save styled.html.

using System;
using System.IO;
using Aspose.Html;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "input.html";
            string outputPath = "styled.html";

            // Ensure the input file exists
            if (!File.Exists(inputPath))
            {
                File.WriteAllText(inputPath, "<html><head></head><body><p>Hello World</p></body></html>");
            }

            // Load the HTML document
            HTMLDocument document = new HTMLDocument(inputPath);

            // Get or create the <head> element
            HTMLElement head = document.QuerySelector("head") as HTMLElement;
            if (head == null)
            {
                head = (HTMLElement)document.CreateElement("head");
                document.DocumentElement.InsertBefore(head, document.Body);
            }

            // Create a <style> element with the CSS rule
            HTMLElement style = (HTMLElement)document.CreateElement("style");
            style.TextContent = "p { background-color:#FAFAFA; }";

            // Append the style element to the head
            head.AppendChild(style);

            // Save the modified document
            document.Save(outputPath);

            Console.WriteLine($"Styled HTML saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}