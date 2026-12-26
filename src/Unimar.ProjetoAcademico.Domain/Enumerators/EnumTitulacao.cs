using System.ComponentModel;

namespace Unimar.ProjetoAcademico.Domain.Enumerators
{
    public enum EnumTitulacao
    {
        [Description("Especialista")]
        Especialista = 1,

        [Description("Mestre")]
        Mestre,

        [Description("Doutor")]
        Doutor
    }
}
