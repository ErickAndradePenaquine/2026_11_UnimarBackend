using System;
using System.Collections.Generic;
using System.Text;
using Unimar.ProjetoAcademico.Domain.Entities;

namespace Unimar.ProjetoAcademico.Domain.Interfaces.Repositories
{
    public interface IRepositoryDisciplinaFb
    {
        #region Operações de persistência
        Task<DisciplinaFb?> GetByIdAsync(string id);
        Task<IList<DisciplinaFb>> ListAsync();
        Task<string> AddAsync(DisciplinaFb disciplina);
        Task UpdateAsync(string id, DisciplinaFb disciplina);
        Task DeleteAsync(string id);
        #endregion

        #region Filtros e Ordenação
        Task<IList<DisciplinaFb>> ListByNomeAsync(string nome);
        #endregion
    }
}
