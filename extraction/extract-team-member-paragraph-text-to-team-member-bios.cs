// Extract text from ".team-member p" elements using document.QuerySelectorAll('.team-member p') and save to team_member_bios.txt.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content with .team-member p elements
            string htmlContent = "<html><body>" +
                                 "<div class='team-member'><p>John Doe is a software engineer.</p></div>" +
                                 "<div class='team-member'><p>Jane Smith works as a product manager.</p></div>" +
                                 "</body></html>";

            // Load HTML document from string
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Select all <p> elements inside elements with class 'team-member'
            Aspose.Html.Collections.NodeList nodeList = document.QuerySelectorAll(".team-member p");

            // Collect text contents
            var lines = new System.Collections.Generic.List<string>();
            for (int i = 0; i < nodeList.Length; i++)
            {
                Aspose.Html.Dom.Node node = nodeList[i];
                lines.Add(node.TextContent);
            }

            // Save extracted texts to a file
            System.IO.File.WriteAllLines("team_member_bios.txt", lines);

            System.Console.WriteLine("Extraction completed. Output saved to team_member_bios.txt");
        }
        catch (Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}