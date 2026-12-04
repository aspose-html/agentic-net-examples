// Count elements with role="button" using a NodeFilter and NodeIterator, then write total to button_elements.txt.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string html = "<!DOCTYPE html><html><body>" +
                          "<div role=\"button\">Button 1</div>" +
                          "<span role=\"button\">Button 2</span>" +
                          "<p>No button</p>" +
                          "<a role=\"link\">Link</a>" +
                          "<button role=\"button\">Button 3</button>" +
                          "</body></html>";

            var document = new Aspose.Html.HTMLDocument(html, "about:blank");

            var iterator = document.CreateNodeIterator(
                document,
                Aspose.Html.Dom.Traversal.Filters.NodeFilter.SHOW_ELEMENT,
                new ButtonRoleFilter());

            int count = 0;
            Aspose.Html.Dom.Node node;
            while ((node = iterator.NextNode()) != null)
            {
                count++;
            }

            File.WriteAllText("button_elements.txt", count.ToString());
            Console.WriteLine($"Found {count} elements with role=\"button\".");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}

class ButtonRoleFilter : Aspose.Html.Dom.Traversal.Filters.NodeFilter
{
    public override short AcceptNode(Aspose.Html.Dom.Node n)
    {
        if (n.NodeType == Aspose.Html.Dom.Node.ELEMENT_NODE)
        {
            var element = (Aspose.Html.HTMLElement)n;
            var role = element.GetAttribute("role");
            if (string.Equals(role, "button", StringComparison.OrdinalIgnoreCase))
            {
                return FILTER_ACCEPT;
            }
        }
        return FILTER_SKIP;
    }
}