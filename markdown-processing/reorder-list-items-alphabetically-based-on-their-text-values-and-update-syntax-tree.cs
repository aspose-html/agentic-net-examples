// Reorder list items alphabetically based on their text values and update the syntax tree.

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output file paths
            string inputPath = "input.html";
            string outputPath = "output.html";

            // Create a minimal sample HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = @"<!DOCTYPE html>
<html>
<head><title>Sample List</title></head>
<body>
    <ul id=""mylist"">
        <li>Banana</li>
        <li>Apple</li>
        <li>Cherry</li>
        <li>Date</li>
    </ul>
</body>
</html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Get the list element by its id
            Aspose.Html.HTMLElement listElement = (Aspose.Html.HTMLElement)document.GetElementById("mylist");
            if (listElement == null)
            {
                Console.WriteLine("List element with id 'mylist' not found.");
                return;
            }

            // Retrieve all <li> elements within the list
            Aspose.Html.Collections.HTMLCollection liCollection = listElement.GetElementsByTagName("li");
            List<Aspose.Html.HTMLElement> items = new List<Aspose.Html.HTMLElement>();
            for (int i = 0; i < liCollection.Length; i++)
            {
                items.Add((Aspose.Html.HTMLElement)liCollection[i]);
            }

            // Sort the items alphabetically based on their text content
            items.Sort((a, b) => string.Compare(a.TextContent, b.TextContent, StringComparison.Ordinal));

            // Reorder the list in the DOM
            foreach (var li in items)
            {
                listElement.AppendChild(li); // Moves the node to the end in sorted order
            }

            // Save the modified document
            document.Save(outputPath);
            Console.WriteLine($"List items reordered and saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}