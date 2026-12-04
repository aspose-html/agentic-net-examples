// Load source.html, select all li:last-child elements with QuerySelectorAll("li:last-child"), foreach element set attribute title to "Article", and save to title_li_last_child_article.html.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Load the HTML document from file
            var document = new Aspose.Html.HTMLDocument("source.html");

            // Select all li:last-child elements
            var nodes = document.QuerySelectorAll("li:last-child");

            // Iterate and set title attribute
            for (int i = 0; i < nodes.Length; i++)
            {
                var element = nodes[i] as Aspose.Html.HTMLElement;
                if (element != null)
                {
                    element.SetAttribute("title", "Article");
                }
            }

            // Save the modified document
            document.Save("title_li_last_child_article.html");
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}