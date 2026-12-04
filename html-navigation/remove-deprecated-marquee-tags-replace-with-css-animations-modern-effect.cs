// Remove all deprecated <marquee> tags and replace them with CSS animations for modern effect.

using System;
using Aspose.Html;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML with <marquee> tags
            string htmlContent = @"
<!DOCTYPE html>
<html>
<head>
    <title>Marquee Demo</title>
</head>
<body>
    <marquee>Scrolling Text 1</marquee>
    <p>Some other content.</p>
    <marquee>Scrolling Text 2</marquee>
</body>
</html>";

            // Load HTML from string
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Find all <marquee> elements
            var marqueeNodes = document.QuerySelectorAll("marquee");
            foreach (Aspose.Html.Dom.Node node in marqueeNodes)
            {
                var oldMarquee = (Aspose.Html.HTMLElement)node;

                // Create a replacement <div> with a CSS class
                var replacement = (Aspose.Html.HTMLElement)document.CreateElement("div");
                replacement.ClassName = "marquee-replacement";
                replacement.InnerHTML = oldMarquee.InnerHTML;

                // Replace the <marquee> with the new <div>
                oldMarquee.ParentNode.ReplaceChild(replacement, oldMarquee);
            }

            // Add CSS animation for the replacement class
            var styleElement = document.CreateElement("style");
            styleElement.TextContent = @"
.marquee-replacement {
    display: inline-block;
    white-space: nowrap;
    overflow: hidden;
    animation: marquee 5s linear infinite;
}
@keyframes marquee {
    0% { transform: translateX(100%); }
    100% { transform: translateX(-100%); }
}";
            var head = (Aspose.Html.HTMLElement)document.QuerySelector("head");
            head.AppendChild(styleElement);

            // Save the modified HTML
            string outputPath = "output.html";
            document.Save(outputPath);

            Console.WriteLine($"HTML processed and saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}