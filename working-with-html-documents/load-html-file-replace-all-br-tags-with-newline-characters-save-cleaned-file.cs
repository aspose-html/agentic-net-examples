// Load an HTML file, replace all <br> tags with newline characters, and save the cleaned file.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Dom;
using Aspose.Html.Collections;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Define input and output file paths
            string inputPath = "input.html";
            string outputPath = "output.html";

            // Create a minimal sample HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<html><body>Hello<br>World<br/>!</body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document from file
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Get all <br> elements
            HTMLCollection brCollection = document.GetElementsByTagName("br");

            // Replace each <br> with a newline text node (iterate backwards to avoid index issues)
            for (int i = brCollection.Length - 1; i >= 0; i--)
            {
                Node brNode = brCollection[i];
                // Create a text node containing a newline character
                Node newlineNode = document.CreateTextNode("\n");
                // Replace the <br> element with the newline text node
                brNode.ParentNode.ReplaceChild(newlineNode, brNode);
            }

            // Save the cleaned HTML document
            document.Save(outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}