using System;
using System.Collections.Generic;
using System.Text;
using System.IO;
using DeepL;
using System.Windows.Forms;
using System.Threading.Tasks;
using ExtensionMethods;

namespace UATranslator
{
    class Worker : IDisposable
    {
        private Database database;
        private Translator translator;
        private string targetLanguageCode;

        public Worker(string targetLanguage)
        {
            database = new Database(targetLanguage);
            translator = new Translator();
            targetLanguageCode = GetLanguageCode(targetLanguage);
        }

        public void Dispose()
        {
            database?.Dispose();
            database = null;
        }

        private static string GetLanguageCode(string targetLanguage)
        {
            return targetLanguage switch
            {
                "cs" => LanguageCode.Czech,
                "sk" => LanguageCode.Slovak,
                "ru" => LanguageCode.Russian,
                "ro" => LanguageCode.Romanian,
                "hu" => LanguageCode.Hungarian,
                "bg" => LanguageCode.Bulgarian,
                "pl" => LanguageCode.Polish,
                "sl" => LanguageCode.Slovenian,
                "de" => LanguageCode.German,
                "it" => LanguageCode.Italian,
                "sp" => LanguageCode.Spanish,
                "nl" => LanguageCode.Dutch,
                "gr" => LanguageCode.Greek,
                "fr" => LanguageCode.French,
                "en" => LanguageCode.EnglishBritish, // or EnglishAmerican
                "lt" => LanguageCode.Lithuanian,
                "lv" => LanguageCode.Latvian,
                "et" => LanguageCode.Estonian,
                _ => LanguageCode.Czech,
            };
        }

        public async Task<bool> Work(string inputFile, Form1 form)
        {
            try
            {
                FileInfo fileInfo = new FileInfo(inputFile);
                var translations = new Dictionary<string, string>();
                var toTranslate = new List<string>();

                var sentencesToTranslate = Excel.GetUniqueSentences(fileInfo);
                var sentencesToTranslateCount = sentencesToTranslate.Count;

                var index = 1;

                foreach (var sentence in sentencesToTranslate)
                {
                    var databaseTranslation = database.GetTranslation(sentence);

                    if (databaseTranslation != null)
                    {
                        translations[sentence] = databaseTranslation;

                        form.UpdateStatus(index, sentencesToTranslateCount);
                        index++;

                        continue;
                    }


                    toTranslate.Add(sentence);
                }

                translations = await TranslateMissingSentences(toTranslate, translations, index, form, sentencesToTranslateCount);

                Excel.Translate(fileInfo, translations);

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                MessageBox.Show(ex.StackTrace);

                return false;
            }
        }

        private async Task<Dictionary<string, string>> TranslateMissingSentences(
            List<string> toTranslate,
            Dictionary<string, string> translations,
            int status,
            Form1 form,
            int sentencesToTranslateCount
        )
        {
            List<List<string>> chunksToTranslate = toTranslate.SplitList(30);

            foreach (var chunk in chunksToTranslate)
            {
                var result = await translator.TranslateMultiple(chunk, targetLanguageCode);
                var index = 0;

                foreach (var translation in result)
                {
                    translations[chunk[index]] = translation.Text;
                    database.SetTranslation(chunk[index], translation.Text);
                    form.UpdateStatus(status, sentencesToTranslateCount);

                    status++;
                    index++;
                }
            }

            form.UpdateUsage();

            return translations;
        }
    }
}
