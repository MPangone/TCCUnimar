using Google.Cloud.Firestore;

namespace ApiFirebase.Models
{
    [FirestoreData]
    public class Professor
    {
        [FirestoreDocumentId]
        public string Id { get; set; }

        [FirestoreProperty]
        public string Nome { get; set; }

        [FirestoreProperty]
        public string Disciplina { get; set; }

        [FirestoreProperty]
        public string Email { get; set; }

        [FirestoreProperty]
        public bool Ativo { get; set; }

        [FirestoreProperty]
        public Timestamp DataCadastro { get; set; }
    }
}