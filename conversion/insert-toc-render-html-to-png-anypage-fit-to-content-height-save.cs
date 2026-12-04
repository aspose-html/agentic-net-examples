// Insert TOC, then render HTML to PNG with AnyPage size and FitToContentHeight, save.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML with headings and a simple TOC
            string html = @"
                <html>
                <body>
                    <h1>Document Title</h1>
                    <div id='toc'>
                        <ul>
                            <li><a href='#section1'>Section 1</a></li>
                            <li><a href='#section2'>Section 2</a></li>
                        </ul>
                    </div>
                    <h2 id='section1'>Section 1</h2>
                    <p>Content of section 1.</p>
                    <h2 id='section2'>Section 2</h2>
                    <p>Content of section 2.</p>
                </body>
                </html>";

            // Load HTML from string
            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(html, "about:blank"))
            {
                // Configure image rendering options
                var options = new Aspose.Html.Rendering.Image.ImageRenderingOptions(Aspose.Html.Rendering.Image.ImageFormat.Png)
                {
                    PageSetup = {
                        PageLayoutOptions = Aspose.Html.Rendering.PageLayoutOptions.FitToWidestContentWidth |
                                            Aspose.Html.Rendering.PageLayoutOptions.FitToContentHeight,
                        AnyPage = new Aspose.Html.Drawing.Page(new Aspose.Html.Drawing.Size(800, 600))
                    }
                };

                string outputPath = "output.png";

                // Render to PNG
                using (Aspose.Html.Rendering.Image.ImageDevice device = new Aspose.Html.Rendering.Image.ImageDevice(options, outputPath))
                {
                    document.RenderTo(device);
                }
            }

            Console.WriteLine("HTML rendered to PNG successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}