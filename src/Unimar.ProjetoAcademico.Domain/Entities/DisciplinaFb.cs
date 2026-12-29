using System;
using System.Collections.Generic;
using System.Text;
using Unimar.ProjetoAcademico.Domain.Entities.Base;

namespace Unimar.ProjetoAcademico.Domain.Entities
{
    public class DisciplinaFb : EntityBase<string>
    {
        public string Nome { get; set; } = string.Empty;
        public string Codigo { get; set; } = string.Empty;
        public int CargaHoraria { get; set; }
        public string Ementa { get; set; } = string.Empty;
        public int Semestre { get; set; }
    }
}
