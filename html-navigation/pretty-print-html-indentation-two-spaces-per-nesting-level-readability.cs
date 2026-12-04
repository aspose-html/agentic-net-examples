// Pretty‑print the HTML with indentation of two spaces per nesting level for readability.

using System;
using System.Text;
using Aspose.Html;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content
            string htmlContent = "<html><body><h1>Hello</h1><p>World</p></body></html>";

            // Load HTML from string using two‑argument constructor
            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank"))
            {
                // Get the raw outer HTML
                string rawHtml = document.DocumentElement.OuterHTML;

                // Pretty‑print with 2‑space indentation
                string prettyHtml = PrettyPrint(rawHtml);

                Console.WriteLine(prettyHtml);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }

    static string PrettyPrint(string html)
    {
        var sb = new StringBuilder();
        int indent = 0;
        int i = 0;
        while (i < html.Length)
        {
            if (html[i] == '<')
            {
                // Determine end of tag
                int tagEnd = html.IndexOf('>', i);
                if (tagEnd == -1) tagEnd = html.Length - 1;
                string tag = html.Substring(i, tagEnd - i + 1);
                bool isClosing = tag.StartsWith("</");
                bool isSelfClosing = tag.EndsWith("/>") || tag.StartsWith("<!"); // comment or self‑closing

                if (isClosing)
                    indent = Math.Max(indent - 1, 0);

                sb.AppendLine();
                sb.Append(new string(' ', indent * 2));
                sb.Append(tag.Trim());

                if (!isClosing && !isSelfClosing)
                    indent++;

                i = tagEnd + 1;
            }
            else
            {
                // Text node
                int textEnd = html.IndexOf('<', i);
                if (textEnd == -1) textEnd = html.Length;
                string text = html.Substring(i, textEnd - i);
                if (!string.IsNullOrWhiteSpace(text))
                {
                    sb.AppendLine();
                    sb.Append(new string(' ', indent * 2));
                    sb.Append(text.Trim());
                }
                i = textEnd;
            }
        }
        return sb.ToString().Trim();
    }
}