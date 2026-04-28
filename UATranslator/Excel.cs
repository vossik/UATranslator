using System;
using System.Collections.Generic;
using System.Text;
using System.IO;
using OfficeOpenXml;
using System.Text.RegularExpressions;
using System.Linq;
using System.Windows.Forms;

namespace UATranslator
{
    class Excel
    {
        public static void Translate(FileInfo fileInfo, Dictionary<string, string> translations)
        {
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
            using (ExcelPackage package = new ExcelPackage(fileInfo))
            {
                ExcelWorksheet worksheet = package.Workbook.Worksheets[0];

                var start = worksheet.Dimension.Start;
                var end = worksheet.Dimension.End;

                for (int row = start.Row; row <= end.Row; row++)
                {
                    if (row == start.Row || worksheet.Cells[row, 2].Value == null)
                    {
                        // Skip the first row (column headers)
                        continue;
                    }

                    var original = worksheet.Cells[row, 2].Value.ToString();
                    var sentences = original.Split(".");
                    var translated = new List<string>();
                    var failedToTranslate = new List<string>();

                    foreach (var sentenceTemp in sentences)
                    {
                        var sentence = sentenceTemp.Trim();

                        if (sentence.Length < 5) {
                            // Sentence shorter than 5 chars is junk
                            continue;
                        }

                        if (!sentence.EndsWith('.')) {
                            sentence += ".";
                        }

                        if (!translations.TryGetValue(sentence, out var translation)) {
                            // Translation not found, probably a bug?

                            failedToTranslate.Add(sentence);
                            translated.Add(sentence);

                            continue;
                        }

                        if (translation.Length < 5) {
                            // Likely an empty translation, skip it
                            continue;
                        }

                        if (!translation.EndsWith('.')) {
                            translation += ".";
                        }

                        translated.Add(translation);
                    }

                    worksheet.Cells[row, 3].Value = String.Join(' ', translated.ToArray());
                    worksheet.Cells[row, 4].Value = String.Join(' ', failedToTranslate.ToArray());
                }

                package.Save();
                MessageBox.Show("Hotovo");
            }
        }

        public static List<string> GetUniqueSentences(FileInfo fileInfo)
        {
            List<string> uniqueSentences = new List<string>();

            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
            using (ExcelPackage package = new ExcelPackage(fileInfo))
            {
                ExcelWorksheet worksheet = package.Workbook.Worksheets[0];

                var start = worksheet.Dimension.Start;
                var end = worksheet.Dimension.End;

                for (int row = start.Row; row <= end.Row; row++)
                {
                    if (row == start.Row || worksheet.Cells[row, 2].Value == null)
                    {
                        // Skip the first row (column headers)
                        continue;
                    }

                    worksheet.Cells[row, 2].Value = normalizeCell(worksheet.Cells[row, 2].Value.ToString());

                    var original = worksheet.Cells[row, 2].Value.ToString();
                    var sentences = original.Split(".");

                    foreach (var sentenceTemp in sentences)
                    {
                        var sentence = sentenceTemp.Trim();

                        if (sentence.Length < 5)
                        {
                            // Sentence shorter than 5 chars is junk
                            continue;
                        }

                        if (!sentence.EndsWith('.'))
                        {
                            sentence += ".";
                        }

                        if (uniqueSentences.IndexOf(sentence) > -1)
                        {
                            // Sentence already stored
                            continue;
                        }

                        uniqueSentences.Add(sentence);
                    }
                }

                package.Save();
            }

            return uniqueSentences;
        }

        private static string normalizeCell(string input)
        {
            input = input.Replace(";&;", "and").Replace("&", "and");
            input = input.Replace("2.0", "2").Replace("3.0", "3").Replace("4.0", "4");
            input = input.Replace(";", ".");
            input = Regex.Replace(input, @"\r\n?|\n", ".");

            if (!input.EndsWith('.'))
            {
                input += ".";
            }

            return input;
        }
    }
}
