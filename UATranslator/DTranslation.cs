using SQLite;
using System;
using System.Collections.Generic;
using System.Text;

namespace UATranslator
{
    [Table("Translation")]
    class DTranslation
    {
        [PrimaryKey, AutoIncrement]
        [Column("id")]
        public int Id { get; set; }

        [Column("original")]
        public string Original { get; set; }

        [Column("translation")]
        public string Translation { get; set; }
    }
}
