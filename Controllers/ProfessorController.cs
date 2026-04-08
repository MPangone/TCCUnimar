using Microsoft.AspNetCore.Mvc;
using Google.Cloud.Firestore;
using ApiFirebase.Models;
using ApiFirebase.Config;

namespace ApiFirebase.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProfessorController : ControllerBase
    {
        private readonly FirestoreDb _db;

        public ProfessorController(FirebaseConfig Config)
        {
            _db = Config.GetDb();
        }

        private CollectionReference Collection => _db.Collection("professores");

        // CREATE
        [HttpPost]
        public async Task<IActionResult> Create(Professor professor)
        {
            professor.DataCadastro = Timestamp.GetCurrentTimestamp();
            var doc = await Collection.AddAsync(professor);
            return Ok(doc.Id);
        }

        // GET ALL
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var snapshot = await Collection.GetSnapshotAsync();
            var lista = snapshot.Documents.Select(d => d.ConvertTo<Professor>());
            return Ok(lista);
        }

        // GET BY ID
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(string id)
        {
            var doc = await Collection.Document(id).GetSnapshotAsync();
            if (!doc.Exists) return NotFound();
            return Ok(doc.ConvertTo<Professor>());
        }

        // UPDATE
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(string id, Professor professor)
        {
            await Collection.Document(id).SetAsync(professor, SetOptions.MergeAll);
            return Ok();
        }

        // DELETE
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            await Collection.Document(id).DeleteAsync();
            return Ok();
        }

        // QUERY: ativos
        [HttpGet("ativos")]
        public async Task<IActionResult> GetAtivos()
        {
            var query = Collection.WhereEqualTo("Ativo", true);
            var snap = await query.GetSnapshotAsync();
            return Ok(snap.Documents.Select(d => d.ConvertTo<Professor>()));
        }

        // QUERY: disciplina
        [HttpGet("disciplina")]
        public async Task<IActionResult> GetByDisciplina(string disciplina)
        {
            var query = Collection.WhereEqualTo("Disciplina", disciplina);
            var snap = await query.GetSnapshotAsync();
            return Ok(snap.Documents.Select(d => d.ConvertTo<Professor>()));
        }

        // QUERY: ordenado
        [HttpGet("ordenado")]
        public async Task<IActionResult> Ordenado()
        {
            var query = Collection.OrderBy("Nome");
            var snap = await query.GetSnapshotAsync();
            return Ok(snap.Documents.Select(d => d.ConvertTo<Professor>()));
        }

        // QUERY: limit
        [HttpGet("limit")]
        public async Task<IActionResult> Limit(int qtd = 5)
        {
            var query = Collection.Limit(qtd);
            var snap = await query.GetSnapshotAsync();
            return Ok(snap.Documents.Select(d => d.ConvertTo<Professor>()));
        }

        // QUERY COMBINADA
        [HttpGet("search")]
        public async Task<IActionResult> Search(string disciplina, bool ativo)
        {
            var query = Collection
                .WhereEqualTo("Disciplina", disciplina)
                .WhereEqualTo("Ativo", ativo)
                .OrderBy("Nome");

            var snap = await query.GetSnapshotAsync();
            return Ok(snap.Documents.Select(d => d.ConvertTo<Professor>()));
        }
    }
}