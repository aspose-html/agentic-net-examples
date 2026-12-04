// Convert EPUB to DOCX with custom PageSetup using Length.FromInches for width and default height, saving to WidthOnly.docx.

namespace Example
{
    class Program
    {
        static void Main()
        {
            try
            {
                string sourcePath = "sample.epub";
                string outputPath = "WidthOnly.docx";

                // Create a minimal EPUB file if it does not exist
                if (!System.IO.File.Exists(sourcePath))
                {
                    System.IO.File.WriteAllBytes(sourcePath, new byte[0]);
                }

                using (System.IO.FileStream stream = System.IO.File.OpenRead(sourcePath))
                {
                    Aspose.Html.Saving.DocSaveOptions options = new Aspose.Html.Saving.DocSaveOptions();
                    options.PageSetup.AnyPage = new Aspose.Html.Drawing.Page(
                        new Aspose.Html.Drawing.Size(
                            Aspose.Html.Drawing.Length.FromInches(6),
                            Aspose.Html.Drawing.Length.FromInches(0)));

                    Aspose.Html.Converters.Converter.ConvertEPUB(stream, options, outputPath);
                }

                System.Console.WriteLine("Conversion completed successfully.");
            }
            catch (System.Exception ex)
            {
                System.Console.WriteLine("Error: " + ex.Message);
            }
        }
    }
}