// Save downloaded icons to a dedicated icons directory using a custom naming convention.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string iconsDir = "icons";
            Directory.CreateDirectory(iconsDir);

            // Load HTML from a URL
            string url = "https://example.com";
            var document = new Aspose.Html.HTMLDocument(url);

            // Save resources using custom handler
            var handler = new IconResourceHandler(iconsDir);
            document.Save(handler);

            Console.WriteLine($"Icons saved to '{iconsDir}' directory.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}

// Custom resource handler to rename image resources
class IconResourceHandler : Aspose.Html.Saving.ResourceHandlers.ResourceHandler
{
    private readonly string _folder;
    private int _counter = 0;

    public IconResourceHandler(string folder)
    {
        _folder = folder;
    }

    public override void HandleResource(Aspose.Html.Saving.Resource resource, Aspose.Html.Saving.ResourceHandlingContext context)
    {
        if (resource.MimeType.Type == "image")
        {
            _counter++;
            string extension = resource.MimeType.SubType;
            string fileName = $"icon_{_counter}.{extension}";
            string fullPath = Path.Combine(_folder, fileName);
            resource.OutputUrl = new Aspose.Html.Url(fullPath);
        }
    }
}