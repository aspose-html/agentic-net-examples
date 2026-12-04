// Create MHTML from supplied local HTML with ResourceHandlingOptions.PageUrlRestriction set to RootAndSubFolders and MaxHandlingDepth set to 3.

class Program
{
    static void Main()
    {
        try
        {
            string sourcePath = "sample.html";
            string outputPath = "result.mhtml";

            if (!System.IO.File.Exists(sourcePath))
            {
                System.IO.File.WriteAllText(sourcePath, "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello World</h1></body></html>");
            }

            Aspose.Html.Saving.MHTMLSaveOptions options = new Aspose.Html.Saving.MHTMLSaveOptions();
            options.ResourceHandlingOptions.PageUrlRestriction = Aspose.Html.Saving.UrlRestriction.RootAndSubFolders;
            options.ResourceHandlingOptions.MaxHandlingDepth = 3;

            Aspose.Html.Converters.Converter.ConvertHTML(sourcePath, options, outputPath);

            System.Console.WriteLine("MHTML file created at: " + outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}