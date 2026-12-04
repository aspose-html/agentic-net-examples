// Detect and remove stray backticks that do not form valid code spans to clean markup.

using System;
using System.Collections.Generic;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML with stray backticks
            string inputHtml = "<html><body><p>This is `code` and stray backtick ` here.</p></body></html>";

            // Load HTML document from string (use two-argument constructor)
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputHtml, "about:blank");

            // Get the markup
            string markup = document.DocumentElement.OuterHTML;

            // Clean stray backticks
            string cleanedMarkup = RemoveStrayBackticks(markup);

            // Create a new document from cleaned markup
            Aspose.Html.HTMLDocument cleanedDocument = new Aspose.Html.HTMLDocument(cleanedMarkup, "about:blank");

            // Save the cleaned document
            string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "cleaned.html");
            cleanedDocument.Save(outputPath);

            Console.WriteLine("Cleaned HTML saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }

    // Removes backticks that are not part of a matching pair
    static string RemoveStrayBackticks(string input)
    {
        List<int> backtickPositions = new List<int>();
        for (int i = 0; i < input.Length; i++)
        {
            if (input[i] == '`')
                backtickPositions.Add(i);
        }

        // Determine which positions are unpaired (if odd count, last one is stray)
        HashSet<int> positionsToRemove = new HashSet<int>();
        if (backtickPositions.Count % 2 != 0)
        {
            // Remove the last unpaired backtick
            positionsToRemove.Add(backtickPositions[backtickPositions.Count - 1]);
        }

        // Build result string
        char[] chars = input.ToCharArray();
        foreach (int pos in positionsToRemove)
        {
            chars[pos] = '\0';
        }

        return new string(chars).Replace("\0", string.Empty);
    }
}