using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CatalogC_.Models
{
    public class Nota
    {
        public int Id { get; set; }
        public int StudentId { get; set; }
        public int DisciplinaId { get; set; }
        public int ValoareNota { get; set; }
        public DateTime DataNotarii { get; set; }
        public string StudentNumeComplet { get; set; }
        public string DisciplinaNume { get; set; }
    }
}
