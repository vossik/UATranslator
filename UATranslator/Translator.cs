using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DeepL;
using UATranslator.Properties;
using DeepL.Model;

namespace UATranslator
{
    class Translator
    {
        private readonly DeepL.Translator translator;

        public Translator()
        {
            translator = new DeepL.Translator(GetKey());
        }

        public async Task<string> Translate(string input, string languageCode = "CS")
        {
            try
            {
                var result = await translator.TranslateTextAsync(input, null, languageCode);
                return result.Text;
            }
            catch (DeepLException exception)
            {
                MessageBox.Show($"An error occurred: {exception.Message} while translating {input}");
                return "";
            }
        }

        public async Task<IEnumerable<DeepL.Model.TextResult>> TranslateMultiple(List<string> input, string languageCode = "CS")
        {
            try
            {
                var result = await translator.TranslateTextAsync(input, null, languageCode);
                return result;
            }
            catch (DeepLException exception)
            {
                MessageBox.Show($"An error occurred: {exception.Message} while translating {input}");
                throw new Exception();
            }
        }

        public static async Task<string> GetUsagePercentage(string authenticationKey)
        {
            var translator = new DeepL.Translator(authenticationKey.Trim());
            var usage = await translator.GetUsageAsync();
            
            if (usage.AnyLimitReached) return "Limit vyčerpán";

            var count = (double)(usage.Character?.Count ?? 0);
            var limit = (double)(usage.Character?.Limit ?? 0);

            var percentage = (count / limit) * 100.0;
            
            return $"Využito {Math.Ceiling(percentage)}% ({Math.Ceiling(count / 1000)}k / {Math.Ceiling(limit / 1000)}k)";
        }

        private static string GetKey()
        {
            return File.ReadAllText(Path.Combine(Environment.CurrentDirectory, @"data", @"api_key.txt")).Trim();
        }
    }
}
