// Load a local HTML document, select all blockquote elements with QuerySelectorAll('blockquote'), count them, and save the count to a summary file.

using System;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "sample.html";
            string outputPath = "summary.txt";

            if (!System.IO.File.Exists(inputPath))
            {
                string sampleHtml = "<html><body>" +
                                    "<blockquote>Quote 1</blockquote>" +
                                    "<p>Some paragraph.</p>" +
                                    "<blockquote>Quote 2</blockquote>" +
                                    "<blockquote>Quote 3</blockquote>" +
                                    "</body></html>";
                System.IO.File.WriteAllText(inputPath, sampleHtml);
            }

            using (var document = new Aspose.Html.HTMLDocument(inputPath))
            {
                var blockquotes = document.QuerySelectorAll("blockquote");
                int count = blockquotes.Length;
                System.IO.File.WriteAllText(outputPath, count.ToString());
            }

            System.Console.WriteLine("Blockquote count saved to: " + outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}