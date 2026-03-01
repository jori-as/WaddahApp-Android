using UnityEngine;
using TMPro;
using Firebase;
using Firebase.Extensions;
using Firebase.Auth;

public class FirebaseInit : MonoBehaviour
{
    public TMP_InputField emailInput;
    public TMP_InputField passwordInput;

    private FirebaseAuth auth;

    void Start()
    {
        Debug.Log("AuthUIManager Start ran ✅");
        FirebaseApp.CheckAndFixDependenciesAsync().ContinueWithOnMainThread(task =>
        {
            var dependencyStatus = task.Result;
            if (dependencyStatus == DependencyStatus.Available)
            {
                auth = FirebaseAuth.DefaultInstance;
                Debug.Log("Firebase Ready ✅");
            }
            else
            {
                Debug.LogError("Could not resolve Firebase dependencies: " + dependencyStatus);
            }
        });
    }

    // تسجيل الدخول
    public void OnLoginButtonClick()
    {
        string email = emailInput.text;
        string password = passwordInput.text;

        auth.SignInWithEmailAndPasswordAsync(email, password)
            .ContinueWithOnMainThread(task =>
            {
                if (task.IsCanceled)
                {
                    Debug.LogError("Login canceled.");
                    return;
                }

                if (task.IsFaulted)
                {
                    Debug.LogError("Login failed: " + task.Exception);
                    return;
                }

                Debug.Log("Login success ✅");
            });
    }

    // إعادة تعيين كلمة المرور
    public void OnResetPasswordClick()
    {
        Debug.Log("RESET CLICKED ✅");

        string email = emailInput.text;

        if (string.IsNullOrEmpty(email))
        {
            Debug.LogError("Please enter your email first.");
            return;
        }

        auth.SendPasswordResetEmailAsync(email)
            .ContinueWithOnMainThread(task =>
            {
                if (task.IsCanceled)
                {
                    Debug.LogError("Reset password canceled.");
                    return;
                }

                if (task.IsFaulted)
                {
                    Debug.LogError("Reset password failed: " + task.Exception);
                    return;
                }

                Debug.Log("Reset email sent successfully ✅");
            });
    }
}