// Select all img elements with QuerySelectorAll, set width attribute to 300, and save the file.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Collections;
using Aspose.Html.Dom;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Define input and output paths
            string htmlPath = "sample.html";
            string outputPath = "output.html";

            // Create a minimal sample HTML file if it does not exist
            if (!File.Exists(htmlPath))
            {
                string sampleContent = @"<!DOCTYPE html>
<html>
<head><title>Sample</title></head>
<body>
    <h1>Images</h1>
    <img src='image1.png' />
    <img src='image2.jpg' />
</body>
</html>";
                File.WriteAllText(htmlPath, sampleContent);
            }

            // Load the HTML document
            HTMLDocument document = new HTMLDocument(htmlPath);

            // Select all <img> elements
            Aspose.Html.Collections.NodeList imgNodes = document.QuerySelectorAll("img");

            // Set width attribute to 300 for each image
            for (int i = 0; i < imgNodes.Length; i++)
            {
                Node node = imgNodes[i];
                if (node is Element element)
                {
                    element.SetAttribute("width", "300");
                }
            }

            // Save the modified document
            document.Save(outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}