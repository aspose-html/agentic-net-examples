// Create a TreeWalker with custom OnlyImageFilter, traverse images, set width attribute to 200, then save.

using System;

class OnlyImageFilter : Aspose.Html.Dom.Traversal.Filters.NodeFilter
{
    public override short AcceptNode(Aspose.Html.Dom.Node n)
    {
        return string.Equals("img", n.LocalName) ? Aspose.Html.Dom.Traversal.Filters.NodeFilter.FILTER_ACCEPT : Aspose.Html.Dom.Traversal.Filters.NodeFilter.FILTER_SKIP;
    }
}

class Program
{
    static void Main()
    {
        try
        {
            string htmlContent = @"<!DOCTYPE html>
<html>
<head><title>Sample</title></head>
<body>
    <p>First image:</p>
    <img src='https://example.com/image1.png' alt='Image 1' />
    <p>Second image:</p>
    <img src='https://example.com/image2.jpg' alt='Image 2' />
    <p>No image here.</p>
</body>
</html>";

            // Load HTML from string with a dummy base URI
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Create a TreeWalker that uses the custom filter to visit only <img> elements
            var iterator = document.CreateTreeWalker(
                document,
                Aspose.Html.Dom.Traversal.Filters.NodeFilter.SHOW_ALL,
                new OnlyImageFilter());

            // Traverse and set width attribute to 200 for each image
            while (iterator.NextNode() != null)
            {
                var image = (Aspose.Html.HTMLImageElement)iterator.CurrentNode;
                image.SetAttribute("width", "200");
            }

            // Save the modified document
            document.Save("output.html");
            Console.WriteLine("Document saved as output.html");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}