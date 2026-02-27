using TMPro;
using UnityEngine;

public class SignUpUI : MonoBehaviour
{
    public TMP_InputField nameInput;
    public TMP_InputField emailInput;
    public TMP_InputField passwordInput;
    public TMP_InputField confirmPasswordInput;
    public TMP_Text statusText;

    public FirebaseAuthManager authManager;

    public async void OnClickSignUp()
    {
        string name = nameInput.text.Trim();
        string email = emailInput.text.Trim();
        string password = passwordInput.text;
        string confirm = confirmPasswordInput.text;

        // Arabic-friendly messages (change wording as you like)
        if (string.IsNullOrWhiteSpace(name) ||
            string.IsNullOrWhiteSpace(email) ||
            string.IsNullOrWhiteSpace(password) ||
            string.IsNullOrWhiteSpace(confirm))
        {
            statusText.text = "يرجى تعبئة جميع الحقول";
            return;
        }

        if (password != confirm)
        {
            statusText.text = "كلمتا المرور غير متطابقتين";
            return;
        }

        if (password.Length < 6)
        {
            statusText.text = "كلمة المرور يجب أن تكون 8 أحرف أو أكثر";
            return;
        }

        statusText.text = "جاري إنشاء الحساب...";

        var (ok, msg) = await authManager.SignUp(name, email, password);
        statusText.text = msg;
    }

    public void OnClickGoToSignIn()
    {
        // teammate will handle later — for now just a log
        Debug.Log("Go to Sign In clicked (scene not implemented yet).");
    }
}
