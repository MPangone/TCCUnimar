using Google.Cloud.Firestore;

namespace ApiFirebase.Config
{
    public class FirebaseConfig
    {
        private readonly FirestoreDb _db;

        public FirebaseConfig(IConfiguration config)
        {
            Environment.SetEnvironmentVariable("GOOGLE_APPLICATION_CREDENTIALS", "firebase.json");
            _db = FirestoreDb.Create(config["Firebase:ProjectId"]);
        }

        public FirestoreDb GetDb() => _db;
    }
}