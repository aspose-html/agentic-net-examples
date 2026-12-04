// Restrict saved resources to a whitelist of domains by configuring RestrictedResourceUrls before saving.

using System;

namespace AsposeHtmlResourceRestrictionExample
{
    class Program
    {
        static void Main()
        {
            try
            {
                // Load an HTML document from a URL
                var document = new Aspose.Html.HTMLDocument("https://example.com");

                // Configure save options with resource restrictions
                var options = new Aspose.Html.Saving.HTMLSaveOptions();
                options.ResourceHandlingOptions.MaxHandlingDepth = 5;
                options.ResourceHandlingOptions.PageUrlRestriction = Aspose.Html.Saving.UrlRestriction.SameHost;
                options.ResourceHandlingOptions.ResourceUrlRestriction = Aspose.Html.Saving.UrlRestriction.SameHost;

                // Save the document to a local file
                document.Save("output.html", options);

                System.Console.WriteLine("HTML saved with resource restrictions applied.");
            }
            catch (Exception ex)
            {
                System.Console.WriteLine("Error: " + ex.Message);
            }
        }
    }
}