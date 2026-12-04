// Convert EPUB to XPS with BackgroundColor teal, Css.MediaType set to Print, and margins of 0.75 inch, saving to BgCssMargins.xps.

using System;

class Program
{
    static void Main()
    {
        try
        {
            using (System.IO.Stream stream = System.IO.File.OpenRead("sample.epub"))
            {
                Aspose.Html.Saving.XpsSaveOptions options = new Aspose.Html.Saving.XpsSaveOptions();
                options.BackgroundColor = System.Drawing.Color.Teal;
                options.Css.MediaType = Aspose.Html.Rendering.MediaType.Print;
                options.PageSetup.AnyPage = new Aspose.Html.Drawing.Page(
                    new Aspose.Html.Drawing.Size(
                        Aspose.Html.Drawing.Length.FromInches(8.5),
                        Aspose.Html.Drawing.Length.FromInches(11)),
                    new Aspose.Html.Drawing.Margin(
                        Aspose.Html.Drawing.Length.FromInches(0.75)));
                Aspose.Html.Converters.Converter.ConvertEPUB(stream, options, "BgCssMargins.xps");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}