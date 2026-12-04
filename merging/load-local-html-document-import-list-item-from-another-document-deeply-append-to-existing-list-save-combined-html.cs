// Load a local HTML document, import a list item from another document deeply, append it to an existing list, and save the combined HTML.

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
            // Define file paths
            string sourcePath = "source.html";
            string targetPath = "target.html";
            string outputPath = "combined.html";

            // Create sample source HTML if it does not exist
            if (!File.Exists(sourcePath))
            {
                string sourceHtml = @"<!DOCTYPE html>
<html>
<head><title>Source</title></head>
<body>
<ul>
    <li>Item 1</li>
    <li>Item 2
        <ul>
            <li>Nested Item A</li>
            <li>Nested Item B</li>
            <li>Nested Item C</li>
        </ul>
    </li>
    <li>Item 3</li>
</ul>
</body>
</html>";
                File.WriteAllText(sourcePath, sourceHtml);
            }

            // Create sample target HTML if it does not exist
            if (!File.Exists(targetPath))
            {
                string targetHtml = @"<!DOCTYPE html>
<html>
<head><title>Target</title></head>
<body>
<ul id='targetList'>
    <li>Existing Item X</li>
</ul>
</body>
</html>";
                File.WriteAllText(targetPath, targetHtml);
            }

            // Load the documents
            using (HTMLDocument sourceDoc = new HTMLDocument(sourcePath))
            using (HTMLDocument targetDoc = new HTMLDocument(targetPath))
            {
                // Locate the deep list item to import (e.g., the third nested <li>)
                HTMLCollection sourceListItems = sourceDoc.GetElementsByTagName("li");
                if (sourceListItems.Length < 6)
                {
                    throw new Exception("Source document does not contain enough list items.");
                }
                // The 5th item (index 4) corresponds to "Nested Item C"
                Element itemToImport = (Element)sourceListItems[4];

                // Import the node into the target document (deep import)
                Node importedNode = targetDoc.ImportNode(itemToImport, true);

                // Locate the target list to which the item will be appended
                HTMLCollection targetLists = targetDoc.GetElementsByTagName("ul");
                if (targetLists.Length == 0)
                {
                    throw new Exception("Target document does not contain a <ul> element.");
                }
                Element targetList = (Element)targetLists[0];

                // Append the imported list item
                targetList.AppendChild(importedNode);

                // Save the combined document
                targetDoc.Save(outputPath);
            }

            Console.WriteLine("Combined HTML saved to: " + Path.GetFullPath(outputPath));
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}