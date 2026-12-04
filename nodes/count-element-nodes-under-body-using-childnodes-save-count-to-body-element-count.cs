// Count element nodes under body using ChildNodes and save the count to body_element_count.txt.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Dom;
using Aspose.Html.Collections;

class Program
{
    static void Main()
    {
        try
        {
            string html = "<html><body><div>Div1</div><p>Paragraph</p><span>Span</span>Text node</body></html>";
            using (HTMLDocument document = new HTMLDocument(html, "about:blank"))
            {
                HTMLElement body = document.Body;
                Aspose.Html.Collections.NodeList childNodes = body.ChildNodes;
                int elementCount = 0;
                foreach (Node node in childNodes)
                {
                    if (node.NodeType == Node.ELEMENT_NODE)
                    {
                        elementCount++;
                    }
                }

                string outputPath = "body_element_count.txt";
                File.WriteAllText(outputPath, elementCount.ToString());
                Console.WriteLine($"Element node count under <body>: {elementCount}");
                Console.WriteLine($"Count saved to {outputPath}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}