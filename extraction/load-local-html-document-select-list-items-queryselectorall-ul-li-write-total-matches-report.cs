// Load a local HTML document, select all list items using QuerySelectorAll('ul > li') and write the total number of matches to a report.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.html";
            if (!System.IO.File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><body><ul><li>Item 1</li><li>Item 2</li><li>Item 3</li></ul></body></html>";
                System.IO.File.WriteAllText(inputPath, sampleHtml);
            }

            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);
            var nodeList = document.QuerySelectorAll("ul > li");
            int count = nodeList.Length;

            string reportPath = "report.txt";
            string reportContent = $"Total list items: {count}";
            System.IO.File.WriteAllText(reportPath, reportContent);
            Console.WriteLine("Report written to " + reportPath);
        }
        catch (System.Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}