using Unimar.ProjetoAcademico.Domain.Entities.Base;
using Unimar.ProjetoAcademico.Domain.Enumerators;


namespace Unimar.ProjetoAcademico.Domain.Entities
{
    public class Professor : EntityBase<Guid>
    {
        public string Nome { get; set; } = string.Empty;
        public string Email {  get; set; } = string.Empty;
        public EnumTitulacao Titulacao { get; set; }
        public string AreaAtuacao { get; set; } = string.Empty;
    }
}
