// Load a local HTML document, select all list items with QuerySelectorAll('ol > li'), count them, and save the count to a summary file.

public class Program
{
    public static void Main()
    {
        try
        {
            string inputPath = "sample.html";
            string outputPath = "summary.txt";

            if (!System.IO.File.Exists(inputPath))
            {
                string sampleHtml = "<html><body><ol><li>Item 1</li><li>Item 2</li></ol></body></html>";
                System.IO.File.WriteAllText(inputPath, sampleHtml);
            }

            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);
            var nodeList = document.QuerySelectorAll("ol > li");
            int count = nodeList.Length;
            System.IO.File.WriteAllText(outputPath, count.ToString());
            System.Console.WriteLine("List item count saved to " + outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}