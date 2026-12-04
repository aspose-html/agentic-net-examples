// Count the number of headings at each level and output the statistics as a comment.

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Html;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputFolder = "InputHtml";
            string outputFolder = "OutputHtml";

            if (!Directory.Exists(outputFolder))
                Directory.CreateDirectory(outputFolder);

            foreach (string htmlPath in Directory.GetFiles(inputFolder, "*.html"))
            {
                HTMLDocument document = new HTMLDocument(htmlPath);
                var headings = document.QuerySelectorAll("h1, h2, h3, h4, h5, h6");

                int[] counts = new int[7]; // indices 1-6 for h1-h6

                for (int i = 0; i < headings.Length; i++)
                {
                    HTMLElement element = (HTMLElement)headings[i];
                    string tag = element.TagName.ToLower();
                    int level = int.Parse(tag.Substring(1));
                    if (level >= 1 && level <= 6)
                        counts[level]++;
                }

                List<string> commentLines = new List<string>();
                commentLines.Add("Heading statistics:");
                for (int lvl = 1; lvl <= 6; lvl++)
                {
                    commentLines.Add($"h{lvl}: {counts[lvl]}");
                }
                string commentText = "\n" + string.Join("\n", commentLines) + "\n";

                var commentNode = document.CreateComment(commentText);
                document.InsertBefore(commentNode, document.DocumentElement);

                string outputPath = Path.Combine(outputFolder, Path.GetFileName(htmlPath));
                document.Save(outputPath);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}