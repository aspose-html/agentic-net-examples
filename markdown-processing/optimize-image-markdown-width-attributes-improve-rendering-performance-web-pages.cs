// Optimize image markdown by adding width attributes to improve rendering performance on web pages.

using System;
using System.IO;
using System.Text;
using System.Drawing;
using Aspose.Html;
using Aspose.Html.Converters;
using Aspose.Html.Saving;
using Aspose.Html.Dom;
using Aspose.Html.Collections;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare sample markdown with an image reference
            string markdownContent = "![Sample Image](sample.png)";

            // Create a sample image file (400x300 PNG)
            string imagePath = "sample.png";
            using (Bitmap bmp = new Bitmap(400, 300))
            {
                using (Graphics g = Graphics.FromImage(bmp))
                {
                    g.Clear(Color.LightGray);
                }
                bmp.Save(imagePath, System.Drawing.Imaging.ImageFormat.Png);
            }

            // Convert markdown string to HTMLDocument using a memory stream
            using (MemoryStream mdStream = new MemoryStream(Encoding.UTF8.GetBytes(markdownContent)))
            {
                HTMLDocument htmlDoc = Aspose.Html.Converters.Converter.ConvertMarkdown(mdStream, "about:blank");

                // Iterate over all <img> elements and add width attribute based on actual image size
                HTMLCollection images = htmlDoc.Images;
                for (int i = 0; i < images.Length; i++)
                {
                    HTMLImageElement img = (HTMLImageElement)images[i];
                    string src = img.GetAttribute("src");
                    if (!string.IsNullOrEmpty(src))
                    {
                        // Resolve relative path against the markdown base (current directory)
                        string resolvedPath = Path.Combine(Directory.GetCurrentDirectory(), src);
                        if (File.Exists(resolvedPath))
                        {
                            using (Image loadedImg = Image.FromFile(resolvedPath))
                            {
                                int width = loadedImg.Width;
                                img.SetAttribute("width", width.ToString());
                            }
                        }
                    }
                }

                // Convert the modified HTMLDocument back to markdown and save to file
                string outputMarkdownPath = "output.md";
                MarkdownSaveOptions mdOptions = new MarkdownSaveOptions();
                Aspose.Html.Converters.Converter.ConvertHTML(htmlDoc, mdOptions, outputMarkdownPath);

                Console.WriteLine("Markdown conversion completed. Output saved to: " + outputMarkdownPath);
            }

            // Clean up sample image file (optional)
            // File.Delete(imagePath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}