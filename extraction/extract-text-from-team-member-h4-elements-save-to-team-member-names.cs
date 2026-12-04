// Extract text from ".team-member h4" elements using document.QuerySelectorAll('.team-member h4') and save to team_member_names.txt.

using System;
using System.IO;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content
            string htmlContent = @"
                <html>
                <body>
                    <div class='team-member'><h4>John Doe</h4></div>
                    <div class='team-member'><h4>Jane Smith</h4></div>
                    <div class='team-member'><h4>Bob Johnson</h4></div>
                </body>
                </html>";

            // Load HTML document from string
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Select all .team-member h4 elements
            Aspose.Html.Collections.NodeList nodeList = document.QuerySelectorAll(".team-member h4");

            var lines = new List<string>();

            for (int i = 0; i < nodeList.Length; i++)
            {
                var element = nodeList[i] as Aspose.Html.HTMLElement;
                if (element != null)
                {
                    string text = element.TextContent?.Trim();
                    if (!string.IsNullOrEmpty(text))
                    {
                        lines.Add(text);
                    }
                }
            }

            // Save extracted names to file
            string outputPath = "team_member_names.txt";
            File.WriteAllLines(outputPath, lines);
            Console.WriteLine($"Extracted {lines.Count} names to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}