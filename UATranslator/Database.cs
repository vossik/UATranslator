using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SQLite;

namespace UATranslator
{
    class Database : IDisposable
    {
        private SQLiteConnection database;

        public Database(string targetLanguage)
        {
            database = new SQLiteConnection($"data/translations_{targetLanguage}.sqlite", SQLiteOpenFlags.Create | SQLiteOpenFlags.FullMutex | SQLiteOpenFlags.ReadWrite);
            database.CreateTable<DTranslation>();
        }

        public string GetTranslation(string toTranslate)
        {
            return database.Table<DTranslation>()
                .FirstOrDefault(translation => translation.Original.Equals(toTranslate))
                ?.Translation;
        }

        public void SetTranslation(string original, string translation)
        {
            var dTranslation = new DTranslation
            {
                Original = original,
                Translation = translation,
            };

            database.Insert(dTranslation);
        }

        public void Dispose()
        {
            database?.Dispose();
            database = null;
        }
    }
}
