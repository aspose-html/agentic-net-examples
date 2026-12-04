// Load an HTML file, evaluate XPathResultType.Any expression "//form//input[@type='checkbox']" XPath, collect name attributes, and save.

using System;
using System.Collections.Generic;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "input.html";
            string outputPath = "output.html";

            // Create a minimal HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><body><form>" +
                                    "<input type='checkbox' name='option1' />" +
                                    "<input type='checkbox' name='option2' />" +
                                    "<input type='text' name='text1' />" +
                                    "</form></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document
            var document = new Aspose.Html.HTMLDocument(inputPath);

            // Evaluate XPath to find all checkbox inputs
            Aspose.Html.Dom.XPath.IXPathResult xpathResult = document.Evaluate(
                "//form//input[@type='checkbox']",
                document,
                null,
                Aspose.Html.Dom.XPath.XPathResultType.Any,
                null);

            var names = new List<string>();
            Aspose.Html.Dom.Node node = xpathResult.IterateNext();
            while (node != null)
            {
                var inputElement = node as Aspose.Html.HTMLInputElement;
                if (inputElement != null)
                {
                    string nameAttr = inputElement.GetAttribute("name");
                    if (!string.IsNullOrEmpty(nameAttr))
                    {
                        names.Add(nameAttr);
                    }
                }
                node = xpathResult.IterateNext();
            }

            // Output collected name attributes
            Console.WriteLine("Collected checkbox name attributes:");
            foreach (var name in names)
            {
                Console.WriteLine(name);
            }

            // Save the (unchanged) document
            document.Save(outputPath);
            Console.WriteLine($"Document saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}