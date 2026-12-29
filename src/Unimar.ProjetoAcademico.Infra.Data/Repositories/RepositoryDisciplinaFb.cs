using Google.Cloud.Firestore;
using Unimar.ProjetoAcademico.Domain.Entities;
using Unimar.ProjetoAcademico.Domain.Interfaces.Repositories;

namespace Unimar.ProjetoAcademico.Infra.Data.Repositories;

public class RepositoryDisciplinaFb(FirestoreDb firestoreDb) : IRepositoryDisciplinaFb
{
    private const string Colecao = "Disciplinas";

    private static DisciplinaFb Map(DocumentSnapshot documento) => new()
    {
        Id = documento.Id,
        Nome = documento.GetValue<string>("nome"),
        Codigo = documento.GetValue<string>("codigo"),
        CargaHoraria = documento.GetValue<int>("cargaHoraria"),
        Ementa = documento.GetValue<string>("ementa"),
        Semestre = documento.GetValue<int>("semestre"),
        DataCadastro = documento.TryGetValue<Timestamp>("dataCadastro", out var dataCadastro)
            ? dataCadastro.ToDateTime()
            : null
    };

    public async Task<DisciplinaFb?> GetByIdAsync(string id)
    {
        var documento = await firestoreDb.Collection(Colecao).Document(id).GetSnapshotAsync();

        return documento.Exists ? Map(documento) : null;
    }

    public async Task<IList<DisciplinaFb>> ListAsync()
    {
        var consulta = await firestoreDb.Collection(Colecao).GetSnapshotAsync();

        return consulta.Documents.Select(Map).ToList();
    }

    public async Task<string> AddAsync(DisciplinaFb disciplina)
    {
        var documento = new
        {
            nome = disciplina.Nome,
            codigo = disciplina.Codigo,
            cargaHoraria = disciplina.CargaHoraria,
            ementa = disciplina.Ementa,
            semestre = disciplina.Semestre,
            dataCadastro = Timestamp.FromDateTime(DateTime.UtcNow)
        };

        var referencia = await firestoreDb.Collection(Colecao).AddAsync(documento);

        return referencia.Id;
    }

    public async Task UpdateAsync(string id, DisciplinaFb disciplina)
    {
        var campos = new Dictionary<string, object>
        {
            ["nome"] = disciplina.Nome,
            ["codigo"] = disciplina.Codigo,
            ["cargaHoraria"] = disciplina.CargaHoraria,
            ["ementa"] = disciplina.Ementa,
            ["semestre"] = disciplina.Semestre
        };

        await firestoreDb.Collection(Colecao).Document(id).UpdateAsync(campos);
    }

    public async Task DeleteAsync(string id)
    {
        await firestoreDb.Collection(Colecao).Document(id).DeleteAsync();
    }

    public async Task<IList<DisciplinaFb>> ListByNomeAsync(string nome)
    {
        var query = firestoreDb.Collection(Colecao)
            .WhereGreaterThanOrEqualTo("nome", nome)
            .WhereLessThanOrEqualTo("nome", nome + "\uf8ff");

        var snap = await query.GetSnapshotAsync();

        return snap.Documents.Select(Map).ToList();
    }
}
