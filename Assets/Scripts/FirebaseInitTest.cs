using UnityEngine;
using Firebase;
using Firebase.Extensions;

public class FirebaseInitTest : MonoBehaviour
{
    void Start()
    {
        FirebaseApp.CheckAndFixDependenciesAsync().ContinueWithOnMainThread(task =>
        {
            var status = task.Result;
            if (status == DependencyStatus.Available)
                Debug.Log("Firebase Ready ✅");
            else
                Debug.LogError("Firebase NOT ready: " + status);
        });
    }
}