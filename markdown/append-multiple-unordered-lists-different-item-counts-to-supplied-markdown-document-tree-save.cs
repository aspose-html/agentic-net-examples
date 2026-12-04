// For a supplied Markdown document, append multiple unordered lists with different item counts to a tree and save.

using System;
using System.IO;
using System.Text;
using Aspose.Html.Converters;

class Program
{
    static void Main()
    {
        try
        {
            // Sample markdown content
            string markdown = "# Sample Document\nThis is a sample markdown document.";

            // Convert markdown to HTMLDocument
            using (var mdStream = new MemoryStream(Encoding.UTF8.GetBytes(markdown)))
            {
                Aspose.Html.HTMLDocument doc = Aspose.Html.Converters.Converter.ConvertMarkdown(mdStream, "about:blank");

                // Get the body element
                Aspose.Html.HTMLElement body = doc.Body;

                // First unordered list with 3 items
                Aspose.Html.HTMLElement ul1 = (Aspose.Html.HTMLElement)doc.CreateElement("ul");
                for (int i = 1; i <= 3; i++)
                {
                    Aspose.Html.HTMLElement li = (Aspose.Html.HTMLElement)doc.CreateElement("li");
                    Aspose.Html.HTMLAnchorElement a = (Aspose.Html.HTMLAnchorElement)doc.CreateElement("a");
                    a.SetAttribute("href", $"https://example.com/item{i}");
                    a.AppendChild(doc.CreateTextNode($"Item {i}"));
                    li.AppendChild(a);
                    ul1.AppendChild(li);
                }

                // Insert the first list at the beginning of the body
                var firstChild = body.FirstChild;
                if (firstChild != null)
                    body.InsertBefore(ul1, firstChild);
                else
                    body.AppendChild(ul1);

                // Second unordered list with 5 items
                Aspose.Html.HTMLElement ul2 = (Aspose.Html.HTMLElement)doc.CreateElement("ul");
                for (int i = 1; i <= 5; i++)
                {
                    Aspose.Html.HTMLElement li = (Aspose.Html.HTMLElement)doc.CreateElement("li");
                    Aspose.Html.HTMLAnchorElement a = (Aspose.Html.HTMLAnchorElement)doc.CreateElement("a");
                    a.SetAttribute("href", $"https://example.com/second{i}");
                    a.AppendChild(doc.CreateTextNode($"Second Item {i}"));
                    li.AppendChild(a);
                    ul2.AppendChild(li);
                }

                // Append the second list after existing content
                body.AppendChild(ul2);

                // Save the modified document
                string outputPath = "output.html";
                doc.Save(outputPath);
                Console.WriteLine($"Document saved to: {outputPath}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}