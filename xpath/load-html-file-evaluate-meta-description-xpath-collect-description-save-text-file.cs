// Load an HTML file, evaluate "//meta[@name='description']/@content" XPath, collect description, and save to a text file.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.html";
            string outputPath = "description.txt";

            if (!System.IO.File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><meta name=\"description\" content=\"Sample description text.\"></head><body><p>Hello</p></body></html>";
                System.IO.File.WriteAllText(inputPath, sampleHtml);
            }

            using (var document = new Aspose.Html.HTMLDocument(inputPath))
            {
                Aspose.Html.Dom.XPath.IXPathResult result = document.Evaluate(
                    "//meta[@name='description']/@content",
                    document,
                    null,
                    Aspose.Html.Dom.XPath.XPathResultType.String,
                    null);

                string description = result.StringValue ?? string.Empty;
                System.IO.File.WriteAllText(outputPath, description);
            }
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}