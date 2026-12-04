// Implement a feature that logs the SHA‑256 hash of the converted file for integrity verification.

using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using Aspose.Html.Saving;
using Aspose.Html.Converters;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Define input and output paths
            string inputPath = "sample.mhtml";
            string outputPath = "output.docx";

            // Ensure a minimal MHTML file exists
            if (!File.Exists(inputPath))
            {
                string minimalMhtml = 
@"From: <Saved by Aspose>
Subject: Sample MHTML
Date: Thu, 1 Jan 1970 00:00:00 +0000
MIME-Version: 1.0
Content-Type: multipart/related; boundary=""----=_NextPart_000_0000""

------=_NextPart_000_0000
Content-Type: text/html; charset=""utf-8""
Content-Transfer-Encoding: quoted-printable

<html><body><h1>Hello MHTML</h1></body></html>
------=_NextPart_000_0000--";
                File.WriteAllText(inputPath, minimalMhtml);
            }

            // Open the source MHTML as a stream
            using (Stream inputStream = File.OpenRead(inputPath))
            {
                // Set up DOCX save options
                DocSaveOptions options = new DocSaveOptions();

                // Perform the conversion
                Aspose.Html.Converters.Converter.ConvertMHTML(inputStream, options, outputPath);
            }

            // Read the converted file bytes
            byte[] outputBytes = File.ReadAllBytes(outputPath);

            // Compute SHA-256 hash
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] hashBytes = sha256.ComputeHash(outputBytes);
                StringBuilder sb = new StringBuilder(hashBytes.Length * 2);
                foreach (byte b in hashBytes)
                {
                    sb.Append(b.ToString("x2"));
                }
                string hashString = sb.ToString();

                // Print results
                Console.WriteLine("Converted file: " + Path.GetFullPath(outputPath));
                Console.WriteLine("SHA-256 hash: " + hashString);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}