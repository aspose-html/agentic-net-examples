// Gather class attribute values using TreeWalker with a class filter and save to classes.txt.

using System;
using System.Collections.Generic;
using System.IO;
using Aspose.Html;
using Aspose.Html.Dom;
using Aspose.Html.Dom.Traversal;
using Aspose.Html.Dom.Traversal.Filters;

public class ClassAttributeFilter : NodeFilter
{
    public override short AcceptNode(Node node)
    {
        if (node.NodeType == Node.ELEMENT_NODE)
        {
            HTMLElement element = (HTMLElement)node;
            string classAttr = element.GetAttribute("class");
            if (!string.IsNullOrEmpty(classAttr))
            {
                return NodeFilter.FILTER_ACCEPT;
            }
        }
        return NodeFilter.FILTER_SKIP;
    }
}

public class Program
{
    public static void Main()
    {
        try
        {
            string htmlContent = "<html><body><div class=\"header main\">Header</div><p>No class</p><span class=\"highlight\">Text</span></body></html>";
            HTMLDocument document = new HTMLDocument(htmlContent, "about:blank");

            ClassAttributeFilter filter = new ClassAttributeFilter();
            long whatToShow = NodeFilter.SHOW_ELEMENT;
            ITreeWalker walker = document.CreateTreeWalker(document, whatToShow, filter);

            List<string> classValues = new List<string>();
            while (walker.NextNode() != null)
            {
                HTMLElement element = (HTMLElement)walker.CurrentNode;
                string classAttr = element.GetAttribute("class");
                if (!string.IsNullOrEmpty(classAttr))
                {
                    classValues.Add(classAttr);
                }
            }

            string outputPath = "classes.txt";
            File.WriteAllLines(outputPath, classValues);
            Console.WriteLine("Class attribute values saved to " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}