// Count elements with src attribute using a NodeIterator and save total to src_element_count.txt.

using System;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Sample HTML content with some elements having src attributes
            string htmlContent = @"
                <html>
                    <head><title>Sample</title></head>
                    <body>
                        <img src='image1.png' />
                        <script src='script.js'></script>
                        <a href='link.html'>Link</a>
                        <img />
                        <div src='divsrc'></div>
                    </body>
                </html>";

            // Load HTML document from string
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Create a NodeIterator to traverse all element nodes
            var iterator = document.CreateNodeIterator(
                document,
                Aspose.Html.Dom.Traversal.Filters.NodeFilter.SHOW_ELEMENT,
                null);

            int srcCount = 0;
            Aspose.Html.Dom.Node node;
            while ((node = iterator.NextNode()) != null)
            {
                var element = node as Aspose.Html.Dom.Element;
                if (element != null)
                {
                    string src = element.GetAttribute("src");
                    if (!string.IsNullOrEmpty(src))
                    {
                        srcCount++;
                    }
                }
            }
            iterator.Detach();

            // Save the count to a text file
            System.IO.File.WriteAllText("src_element_count.txt", srcCount.ToString());

            System.Console.WriteLine("Elements with src attribute counted: " + srcCount);
        }
        catch (Exception ex)
        {
            System.Console.Error.WriteLine("Error: " + ex.Message);
        }
    }
}