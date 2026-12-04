// Develop a PowerShell script that calls the .NET assembly to batch convert MHTML files to DOCX.

using System;
using System.IO;
using System.Collections.Generic;
using System.Reflection;

namespace BatchConverter
{
    class Program
    {
        static void Main()
        {
            try
            {
                // Ensure sample input file exists (minimal placeholder)
                string sampleInputPath = "sample.mhtml";
                if (!File.Exists(sampleInputPath))
                {
                    File.WriteAllText(sampleInputPath, "From: <test@example.com>\nSubject: Test\n\n<html><body>Sample</body></html>");
                }

                // Demonstration conversion of a single file
                string sampleOutputPath = "sample.docx";
                using (FileStream inputStream = File.OpenRead(sampleInputPath))
                {
                    byte[] docxBytes = ConvertMhtmlToDocxBytes(inputStream);
                    File.WriteAllBytes(sampleOutputPath, docxBytes);
                }

                // Generate PowerShell script for batch conversion
                string assemblyPath = Assembly.GetExecutingAssembly().Location;
                string inputFolder = "InputMhtml";
                string outputFolder = "OutputDocx";

                Directory.CreateDirectory(inputFolder);
                Directory.CreateDirectory(outputFolder);

                string psScript = $@"
# PowerShell script to batch convert MHTML files to DOCX using the .NET assembly
$assemblyPath = '{assemblyPath.Replace("\\", "\\\\")}'
Add-Type -Path $assemblyPath

$inputFolder = '{Path.GetFullPath(inputFolder).Replace("\\", "\\\\")}'
$outputFolder = '{Path.GetFullPath(outputFolder).Replace("\\", "\\\\")}'

Get-ChildItem -Path $inputFolder -Filter *.mhtml | ForEach-Object {{
    $inputFile = $_.FullName
    $outputFile = [System.IO.Path]::Combine($outputFolder, [System.IO.Path]::GetFileNameWithoutExtension($_.Name) + '.docx')
    $stream = [System.IO.File]::OpenRead($inputFile)
    $bytes = [BatchConverter.Program]::ConvertMhtmlToDocxBytes($stream)
    $stream.Close()
    [System.IO.File]::WriteAllBytes($outputFile, $bytes)
}}
";
                File.WriteAllText("BatchConvertMhtmlToDocx.ps1", psScript);
                Console.WriteLine("PowerShell script 'BatchConvertMhtmlToDocx.ps1' generated successfully.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }

        public static byte[] ConvertMhtmlToDocxBytes(Stream inputStream)
        {
            // Create temporary DOCX file path
            string tempDocxPath = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString() + ".docx");

            // Set up save options
            Aspose.Html.Saving.DocSaveOptions options = new Aspose.Html.Saving.DocSaveOptions();

            // Perform conversion
            Aspose.Html.Converters.Converter.ConvertMHTML(inputStream, options, tempDocxPath);

            // Read resulting DOCX bytes
            byte[] result = File.ReadAllBytes(tempDocxPath);

            // Optionally delete the temporary file
            try { File.Delete(tempDocxPath); } catch { }

            return result;
        }
    }
}