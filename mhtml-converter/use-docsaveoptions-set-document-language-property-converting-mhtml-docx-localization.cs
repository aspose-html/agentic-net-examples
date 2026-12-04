// Use DocSaveOptions to set document language property when converting MHTML to DOCX for localization.

using System;
using System.IO;
using Aspose.Html.Saving;
using Aspose.Html.Converters;

class Program
{
    static void Main()
    {
        try
        {
            string sourcePath = "sample.mht";
            string outputPath = "output.docx";

            using (Stream stream = File.OpenRead(sourcePath))
            {
                DocSaveOptions options = new DocSaveOptions();
                // The DocSaveOptions class does not expose a DocumentLanguage property in this API version.
                // If such a property becomes available, it can be set here for localization purposes.

                Aspose.Html.Converters.Converter.ConvertMHTML(stream, options, outputPath);
                Console.WriteLine("MHTML successfully converted to DOCX.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}