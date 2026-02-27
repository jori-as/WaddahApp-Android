using System;
using System.Threading.Tasks;
using UnityEngine;
using Firebase;
using Firebase.Auth;

public class FirebaseAuthManager : MonoBehaviour
{
    private FirebaseAuth auth;

    private async void Awake()
    {
        var status = await FirebaseApp.CheckAndFixDependenciesAsync();

        if (status == DependencyStatus.Available)
        {
            auth = FirebaseAuth.DefaultInstance;
            Debug.Log("Firebase Auth ready ✅");
        }
        else
        {
            Debug.LogError("Firebase NOT ready: " + status);
        }
    }

    public async Task<(bool ok, string msg)> SignUp(string name, string email, string password)
    {
        if (auth == null)
            return (false, "Firebase not initialized");

        try
        {
            var result = await auth.CreateUserWithEmailAndPasswordAsync(email, password);

            var profile = new UserProfile { DisplayName = name };
            await result.User.UpdateUserProfileAsync(profile);

            await result.User.SendEmailVerificationAsync();

            return (true, "تم إنشاء الحساب بنجاح");
        }
        catch (Exception e)
        {
            Debug.LogError(e);
            return (false, "فشل إنشاء الحساب");
        }
    }
}
