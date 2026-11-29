using Firebase;
using Firebase.Auth;
using Firebase.Firestore;
using UnityEngine;

namespace Assets.Scripts
{
    public class FirebaseInit:MonoBehaviour
    {
        private FirebaseAuth auth;
        private FirebaseFirestore db;

        void Awake()
        {
            FirebaseApp.CheckAndFixDependenciesAsync().ContinueWith(task =>
            {
                var dependencyStatus = task.Result;
                if (dependencyStatus == DependencyStatus.Available)
                {
                    auth = FirebaseAuth.DefaultInstance;
                    db = FirebaseFirestore.DefaultInstance;
                    Debug.Log("Firebase hazır!");
                }
                else
                {
                    Debug.LogError("Firebase bağımlılıkları eksik: " + dependencyStatus);
                }
            });
        }
    }
}
