// Load div_remove_inline_bg.html, remove inline background-color from <div>, add internal CSS div { background-color: hsl(120,100%,50%); }, save div_remove_inline_bg.html.

using System;
using System.IO;
using Aspose.Html.Collections;
using Aspose.Html.Dom;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output file paths
            string inputPath = "div_remove_inline_bg.html";

            // Create a minimal sample file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><div style=\"background-color: red;\">Test</div></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document from file
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Remove inline background-color from all <div> elements
            Aspose.Html.Collections.HTMLCollection divCollection = document.GetElementsByTagName("div");
            for (int i = 0; i < divCollection.Length; i++)
            {
                Aspose.Html.HTMLElement div = (Aspose.Html.HTMLElement)divCollection[i];
                div.Style.RemoveProperty("background-color");
            }

            // Add internal CSS rule to set background-color using HSL
            Aspose.Html.Collections.HTMLCollection headCollection = document.GetElementsByTagName("head");
            if (headCollection.Length > 0)
            {
                Aspose.Html.HTMLElement head = (Aspose.Html.HTMLElement)headCollection[0];
                Aspose.Html.HTMLElement styleElement = (Aspose.Html.HTMLElement)document.CreateElement("style");
                styleElement.TextContent = "div { background-color: hsl(120,100%,50%); }";
                head.AppendChild(styleElement);
            }

            // Save the modified document back to the same file
            document.Save(inputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}