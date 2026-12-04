// Load input.html, create internal style element with rule #main { border: solid 2px #00CED1; }, append to head, save styled.html.

using System;
using System.IO;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.html";
            string outputPath = "styled.html";

            // Create a minimal input file if it does not exist
            if (!File.Exists(inputPath))
            {
                string minimalHtml = "<!DOCTYPE html><html><head></head><body><div id=\"main\">Content</div></body></html>";
                File.WriteAllText(inputPath, minimalHtml);
            }

            // Load the HTML document from file
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Ensure there is a <head> element
            Aspose.Html.Dom.Element head = null;
            Aspose.Html.Collections.HTMLCollection heads = document.GetElementsByTagName("head");
            if (heads.Length > 0)
            {
                head = (Aspose.Html.Dom.Element)heads[0];
            }
            else
            {
                head = (Aspose.Html.Dom.Element)document.CreateElement("head");
                Aspose.Html.HTMLElement body = document.Body;
                document.DocumentElement.InsertBefore(head, body);
            }

            // Create a <style> element with the desired CSS rule
            Aspose.Html.Dom.Element style = document.CreateElement("style");
            style.TextContent = "#main { border: solid 2px #00CED1; }";

            // Append the style element to the head
            head.AppendChild(style);

            // Save the modified document
            document.Save(outputPath);

            Console.WriteLine("Styled HTML saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}