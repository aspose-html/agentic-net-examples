// Develop a test that measures CPU usage during bulk conversion of MHTML files to GIF format.

using System;
using System.IO;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;
using Aspose.Html.Saving;
using Aspose.Html.Rendering.Image;

class Program
{
    static void Main()
    {
        try
        {
            // Define folders
            string inputFolder = Path.Combine(Directory.GetCurrentDirectory(), "InputMhtml");
            string outputFolder = Path.Combine(Directory.GetCurrentDirectory(), "OutputGif");
            Directory.CreateDirectory(inputFolder);
            Directory.CreateDirectory(outputFolder);

            // Create a minimal sample MHTML file if none exist
            string sampleMhtmlPath = Path.Combine(inputFolder, "sample.mht");
            if (!File.Exists(sampleMhtmlPath))
            {
                string sampleContent = @"From: <Saved by WebKit>
Subject: Sample MHTML
Date: Thu, 1 Jan 1970 00:00:00 GMT
MIME-Version: 1.0
Content-Type: multipart/related; boundary=""----=_NextPart_000_0000""; type=""text/html""

------=_NextPart_000_0000
Content-Type: text/html; charset=""utf-8""
Content-Transfer-Encoding: quoted-printable

<html><body><h1>Hello, MHTML!</h1></body></html>

------=_NextPart_000_0000--";
                File.WriteAllText(sampleMhtmlPath, sampleContent);
            }

            // Prepare conversion options
            ImageSaveOptions options = new ImageSaveOptions(ImageFormat.Gif);

            // Track processed files
            HashSet<string> processedFiles = new HashSet<string>();

            // Perform bounded polling
            for (int iteration = 0; iteration < 5; iteration++)
            {
                string[] files = Directory.GetFiles(inputFolder, "*.mht");
                foreach (string filePath in files)
                {
                    if (processedFiles.Contains(filePath))
                        continue;

                    string fileNameWithoutExt = Path.GetFileNameWithoutExtension(filePath);
                    string outputPath = Path.Combine(outputFolder, fileNameWithoutExt + ".gif");

                    // Measure CPU time before conversion
                    Process currentProcess = Process.GetCurrentProcess();
                    TimeSpan cpuBefore = currentProcess.TotalProcessorTime;

                    // Convert MHTML to GIF
                    using (FileStream stream = new FileStream(filePath, FileMode.Open, FileAccess.Read))
                    {
                        Aspose.Html.Converters.Converter.ConvertMHTML(stream, options, outputPath);
                    }

                    // Measure CPU time after conversion
                    TimeSpan cpuAfter = currentProcess.TotalProcessorTime;
                    TimeSpan cpuUsed = cpuAfter - cpuBefore;

                    Console.WriteLine("Converted: " + filePath);
                    Console.WriteLine("Output: " + outputPath);
                    Console.WriteLine("CPU time used: " + cpuUsed.TotalMilliseconds + " ms");

                    processedFiles.Add(filePath);
                }

                Thread.Sleep(200);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}