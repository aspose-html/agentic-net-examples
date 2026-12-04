// Load an HTML file, evaluate XPathResultType.Any expression "//video/source/@src" XPath, collect video source URLs, and save.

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
                string sampleHtml = "<html><body><video><source src=\"video1.mp4\" type=\"video/mp4\"/><source src=\"video2.webm\" type=\"video/webm\"/></video></body></html>";
                System.IO.File.WriteAllText(inputPath, sampleHtml);
            }

            var doc = new Aspose.Html.HTMLDocument(inputPath);
            var result = doc.Evaluate("//video/source/@src", doc, doc.CreateNSResolver(doc), Aspose.Html.Dom.XPath.XPathResultType.Any, null);
            var node = result.IterateNext();

            var sb = new System.Text.StringBuilder();
            while (node != null)
            {
                string src = node.NodeValue;
                sb.AppendLine(src);
                Console.WriteLine(src);
                node = result.IterateNext();
            }

            string outputPath = "video_sources.txt";
            System.IO.File.WriteAllText(outputPath, sb.ToString());
            Console.WriteLine($"Video source URLs saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}