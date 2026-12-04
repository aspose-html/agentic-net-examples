// Select all div elements with class 'container', add data-loaded attribute, and save the modified page.

using System;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Sample HTML content
            string htmlContent = "<html><body>" +
                                 "<div class='container'>First</div>" +
                                 "<div class='other'>Second</div>" +
                                 "<div class='container'>Third</div>" +
                                 "</body></html>";

            // Load HTML from string
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Select all div elements with class 'container'
            var nodeList = document.QuerySelectorAll(".container");
            foreach (Aspose.Html.Dom.Node node in nodeList)
            {
                var element = node as Aspose.Html.Dom.Element;
                if (element != null)
                {
                    element.SetAttribute("data-loaded", "true");
                }
            }

            // Save the modified document
            string outputPath = "modified.html";
            document.Save(outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}