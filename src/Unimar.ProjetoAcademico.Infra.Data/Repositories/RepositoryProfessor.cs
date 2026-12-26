using Unimar.ProjetoAcademico.Domain.Entities;
using Unimar.ProjetoAcademico.Domain.Interfaces.Repositories;
using Unimar.ProjetoAcademico.Infra.Data.Context;
using Unimar.ProjetoAcademico.Infra.Data.Repositories.Base;

namespace Unimar.ProjetoAcademico.Infra.Data.Repositories
{
    public class RepositoryProfessor(ProjetoAcademicoContext context) : RepositoryBase<ProjetoAcademicoContext, Professor, Guid>(context), IRepositoryProfessor;
}
