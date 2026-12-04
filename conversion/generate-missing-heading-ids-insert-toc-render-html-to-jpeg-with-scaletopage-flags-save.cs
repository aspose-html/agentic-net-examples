// Generate missing heading IDs, insert TOC, render HTML to JPEG with ScaleToPage flags, save.

using System;
using System.Net;

namespace Example
{
    class Program
    {
        static void Main()
        {
            try
            {
                string html = "<html><body><h1>Title</h1><h2>Section 1</h2><h3>Subsection</h3><p>Sample content.</p></body></html>";

                var document = new Aspose.Html.HTMLDocument(html, "about:blank");

                var headings = document.QuerySelectorAll("h1, h2, h3, h4, h5, h6");
                for (int i = 0; i < headings.Length; i++)
                {
                    var element = headings[i] as Aspose.Html.HTMLElement;
                    if (element != null)
                    {
                        string id = element.GetAttribute("id");
                        if (string.IsNullOrEmpty(id))
                        {
                            string newId = "heading-" + (i + 1);
                            element.SetAttribute("id", newId);
                        }
                    }
                }

                string tocHtml = "<h2>Table of Contents</h2><ul>";
                for (int i = 0; i < headings.Length; i++)
                {
                    var element = headings[i] as Aspose.Html.HTMLElement;
                    if (element != null)
                    {
                        string id = element.GetAttribute("id");
                        string text = element.TextContent;
                        tocHtml += $"<li><a href=\"#{id}\">{WebUtility.HtmlEncode(text)}</a></li>";
                    }
                }
                tocHtml += "</ul>";

                var tocDiv = (Aspose.Html.HTMLElement)document.CreateElement("div");
                tocDiv.SetAttribute("id", "toc");
                tocDiv.InnerHTML = tocHtml;

                var body = document.Body;
                body.InsertBefore(tocDiv, body.FirstChild);

                var renderOptions = new Aspose.Html.Rendering.Image.ImageRenderingOptions(Aspose.Html.Rendering.Image.ImageFormat.Jpeg);
                renderOptions.UseAntialiasing = true;
                renderOptions.HorizontalResolution = 300;
                renderOptions.VerticalResolution = 300;
                renderOptions.PageSetup.AnyPage = new Aspose.Html.Drawing.Page(
                    new Aspose.Html.Drawing.Size(800, 600),
                    new Aspose.Html.Drawing.Margin(0, 0, 0, 0));

                string outputPath = "output.jpg";
                var device = new Aspose.Html.Rendering.Image.ImageDevice(renderOptions, outputPath);
                document.RenderTo(device);

                Console.WriteLine("Conversion completed. Output saved to " + outputPath);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }
    }
}