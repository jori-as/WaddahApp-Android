using UnityEngine;
using Firebase;
using Firebase.Extensions;

public class FirebaseSmokeTest : MonoBehaviour
{
    void Start()
    {
        FirebaseApp.CheckAndFixDependenciesAsync().ContinueWithOnMainThread(task =>
        {
            Debug.Log("Firebase DependencyStatus: " + task.Result);
        });
    }
}