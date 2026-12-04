// Create a NodeFilter for elements with role="navigation", traverse with TreeWalker, and save ids to navigation_ids.txt.

using System;
using System.Collections.Generic;
using System.IO;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string html = "<!DOCTYPE html><html><body>" +
                          "<div id=\"nav1\" role=\"navigation\">Nav 1</div>" +
                          "<section id=\"content\">Content</section>" +
                          "<nav id=\"nav2\" role=\"navigation\">Nav 2</nav>" +
                          "<footer id=\"footer\" role=\"contentinfo\">Footer</footer>" +
                          "</body></html>";

            using (var document = new Aspose.Html.HTMLDocument(html, "about:blank"))
            {
                var filter = new NavigationRoleFilter();

                var walker = document.CreateTreeWalker(
                    document.Body,
                    Aspose.Html.Dom.Traversal.Filters.NodeFilter.SHOW_ELEMENT,
                    filter);

                var ids = new List<string>();

                while (walker.NextNode() != null)
                {
                    var current = walker.CurrentNode;
                    if (current.NodeType == Aspose.Html.Dom.Node.ELEMENT_NODE)
                    {
                        var element = (Aspose.Html.Dom.Element)current;
                        string id = element.GetAttribute("id");
                        if (!string.IsNullOrEmpty(id))
                        {
                            ids.Add(id);
                        }
                    }
                }

                File.WriteAllLines("navigation_ids.txt", ids);
            }

            Console.WriteLine("Navigation element IDs have been saved to navigation_ids.txt");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}

class NavigationRoleFilter : Aspose.Html.Dom.Traversal.INodeFilter
{
    public short AcceptNode(Aspose.Html.Dom.Node n)
    {
        if (n.NodeType == Aspose.Html.Dom.Node.ELEMENT_NODE)
        {
            var element = (Aspose.Html.Dom.Element)n;
            string role = element.GetAttribute("role");
            if (role == "navigation")
            {
                return Aspose.Html.Dom.Traversal.Filters.NodeFilter.FILTER_ACCEPT;
            }
        }
        return Aspose.Html.Dom.Traversal.Filters.NodeFilter.FILTER_SKIP;
    }
}