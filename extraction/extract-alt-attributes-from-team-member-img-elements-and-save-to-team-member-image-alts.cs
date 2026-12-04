// Extract alt attributes from ".team-member img" elements using document.QuerySelectorAll('.team-member img') and GetAttribute('alt'), and save to team_member_image_alts.txt.

using System;
using System.Collections.Generic;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string html = @"<html><body>
                <div class='team-member'><img src='a.jpg' alt='Alice'></div>
                <div class='team-member'><img src='b.jpg' alt='Bob'></div>
                <div class='team-member'><img src='c.jpg'></div>
                </body></html>";

            var document = new Aspose.Html.HTMLDocument(html, "about:blank");
            var nodeList = document.QuerySelectorAll(".team-member img");
            var alts = new List<string>();

            foreach (Aspose.Html.Dom.Node node in nodeList)
            {
                var img = node as Aspose.Html.HTMLImageElement;
                if (img != null)
                {
                    string alt = img.GetAttribute("alt");
                    if (alt == null)
                        alt = string.Empty;
                    alts.Add(alt);
                }
            }

            File.WriteAllLines("team_member_image_alts.txt", alts);
            Console.WriteLine("Alt attributes extracted and saved to team_member_image_alts.txt.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}