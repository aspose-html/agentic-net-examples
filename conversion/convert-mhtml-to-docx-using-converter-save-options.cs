// Convert an MHTML file to DOCX using Converter.ConvertMHTML with DocSaveOptions.

namespace Example
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                string sourcePath = "input.mht";
                string outputPath = "output.docx";

                using (System.IO.Stream stream = System.IO.File.OpenRead(sourcePath))
                {
                    Aspose.Html.Saving.DocSaveOptions saveOptions = new Aspose.Html.Saving.DocSaveOptions();
                    Aspose.Html.Converters.Converter.ConvertMHTML(stream, saveOptions, outputPath);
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