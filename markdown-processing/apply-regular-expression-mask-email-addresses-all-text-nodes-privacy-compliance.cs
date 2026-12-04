// Apply a regular expression to mask email addresses within all text nodes for privacy compliance.

using System;
using System.Text.RegularExpressions;

class Program
{
    static void Main()
    {
        try
        {
            string html = "<html><body><p>Contact: john.doe@example.com and jane@domain.org.</p></body></html>";
            var document = new Aspose.Html.HTMLDocument(html, "about:blank");
            var emailRegex = new Regex(@"[A-Za-z0-9._%+-]+@[A-Za-z0-9.-]+\.[A-Za-z]{2,}", RegexOptions.Compiled | RegexOptions.IgnoreCase);
            var elements = document.GetElementsByTagName("*");
            for (int i = 0; i < elements.Length; i++)
            {
                var element = elements[i];
                var childNodes = element.ChildNodes;
                for (int j = 0; j < childNodes.Length; j++)
                {
                    var child = childNodes[j];
                    if (child.NodeType == Aspose.Html.Dom.Node.TEXT_NODE)
                    {
                        string original = child.NodeValue;
                        string masked = emailRegex.Replace(original, "[masked email]");
                        child.NodeValue = masked;
                    }
                }
            }
            string outputPath = "masked_output.html";
            document.Save(outputPath);
            Console.WriteLine($"Masked HTML saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}