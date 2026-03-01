using Firebase.Auth;
using Firebase.Extensions;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class AuthUIManager : MonoBehaviour
{
    // =========================
    // Panels
    // =========================
    [Header("Panels")]
    public GameObject signUpPanel;
    public GameObject loginPanel;
    public GameObject resetPanel; // inside login

    // =========================
    // Sign Up UI
    // =========================
    [Header("Sign Up - Inputs")]
    public TMP_InputField su_nameField;
    public TMP_InputField su_emailField;
    public TMP_InputField su_passwordField;
    public TMP_InputField su_confirmPasswordField;

    [Header("Sign Up - Button")]
    public Button su_signUpButton;

    [Header("Sign Up - Inline Errors")]
    public TextMeshProUGUI su_nameErrorText;
    public TextMeshProUGUI su_emailErrorText;
    public TextMeshProUGUI su_passwordErrorText;
    public TextMeshProUGUI su_confirmPasswordErrorText;

    // =========================
    // Login UI
    // =========================
    [Header("Login - Inputs")]
    public TMP_InputField li_emailField;
    public TMP_InputField li_passwordField;

    [Header("Login - Button")]
    public Button li_loginButton;

    [Header("Login - Inline Errors")]
    public TextMeshProUGUI li_emailErrorText;
    public TextMeshProUGUI li_passwordErrorText;

    // =========================
    // Reset UI
    // =========================
    [Header("Reset - Inputs")]
    public TMP_InputField re_emailField;

    [Header("Reset - Button")]
    public Button re_sendButton;

    [Header("Reset - Inline Errors")]
    public TextMeshProUGUI re_emailErrorText;

    // =========================
    // Navigation Buttons
    // =========================
    [Header("Navigation Buttons")]
    public Button toLoginButton;          
    public Button toSignUpButton;         
    public Button toResetButton;          
    public Button resetBackToLoginButton; 

    // =========================
    // Popup + Loading
    // =========================
    [Header("Popup (general messages)")]
    public GameObject popupPanel;
    public TextMeshProUGUI popupText;
    public Button popupOkButton;

    [Header("Popup (ONLY for existing account - optional)")]
    public GameObject alreadyExistsPopupPanel;
    public TextMeshProUGUI alreadyExistsPopupText;
    public Button alreadyExistsPopupOkButton;

    [Header("Optional")]
    public GameObject loadingPanel;

    private FirebaseAuth auth;

    void Start()
    {
  
        auth = FirebaseAuth.DefaultInstance;

        // --- Sign up listeners ---
        if (su_signUpButton != null) su_signUpButton.onClick.AddListener(OnSignUpClicked);
        if (su_nameField != null) su_nameField.onValueChanged.AddListener(_ => ValidateSignUpLive());
        if (su_emailField != null) su_emailField.onValueChanged.AddListener(_ => ValidateSignUpLive());
        if (su_passwordField != null) su_passwordField.onValueChanged.AddListener(_ => ValidateSignUpLive());
        if (su_confirmPasswordField != null) su_confirmPasswordField.onValueChanged.AddListener(_ => ValidateSignUpLive());

        // --- Login listeners ---
        if (li_loginButton != null) li_loginButton.onClick.AddListener(OnLoginClicked);
        if (li_emailField != null) li_emailField.onValueChanged.AddListener(_ => ValidateLoginLive());
        if (li_passwordField != null) li_passwordField.onValueChanged.AddListener(_ => ValidateLoginLive());

        // --- Reset listeners ---
        if (re_sendButton != null) re_sendButton.onClick.AddListener(OnResetClicked);
        if (re_emailField != null) re_emailField.onValueChanged.AddListener(_ => ValidateResetLive());

        // --- Navigation listeners ---
        if (toLoginButton != null) toLoginButton.onClick.AddListener(ShowLogin);
        if (toSignUpButton != null) toSignUpButton.onClick.AddListener(ShowSignUp);
        if (toResetButton != null) toResetButton.onClick.AddListener(OpenReset);
        if (resetBackToLoginButton != null) resetBackToLoginButton.onClick.AddListener(ShowLogin);

        // --- Popup listeners ---
        if (popupOkButton != null) popupOkButton.onClick.AddListener(HidePopup);
        if (alreadyExistsPopupOkButton != null) alreadyExistsPopupOkButton.onClick.AddListener(HideAlreadyExistsPopup);

        HidePopup();
        HideAlreadyExistsPopup();

        // Default
        ShowLogin();
    }

    // =========================
    // Navigation (Reset is subpanel)
    // =========================
    void ShowLogin()
    {
        if (loginPanel != null) loginPanel.SetActive(true);
        if (signUpPanel != null) signUpPanel.SetActive(false);
        if (resetPanel != null) resetPanel.SetActive(false);

        HidePopup();
        HideAlreadyExistsPopup();

        ValidateLoginLive();
        ValidateResetLive();
    }

    void ShowSignUp()
    {
        if (loginPanel != null) loginPanel.SetActive(false);
        if (signUpPanel != null) signUpPanel.SetActive(true);

        HidePopup();
        HideAlreadyExistsPopup();

        ValidateSignUpLive();
    }

    void OpenReset()
    {
        if (loginPanel != null) loginPanel.SetActive(true);
        if (resetPanel != null) resetPanel.SetActive(true);

        HidePopup();
        HideAlreadyExistsPopup();

        ValidateResetLive();
    }

    // =========================
    // Validation - Sign Up
    // =========================
    void ValidateSignUpLive()
    {
        SetInlineError(su_nameErrorText, "");
        SetInlineError(su_emailErrorText, "");
        SetInlineError(su_passwordErrorText, "");
        SetInlineError(su_confirmPasswordErrorText, "");

        if (su_signUpButton == null ||
            su_nameField == null || su_emailField == null || su_passwordField == null || su_confirmPasswordField == null)
            return;

        string name = su_nameField.text.Trim();
        string email = su_emailField.text.Trim();
        string password = su_passwordField.text;
        string confirm = su_confirmPasswordField.text;

        bool nameOk = !string.IsNullOrEmpty(name);
        bool emailOk = !string.IsNullOrEmpty(email) && IsValidEmail(email);
        bool passwordOk = password.Length >= 8 && HasNumber(password);
        bool confirmOk = password == confirm && !string.IsNullOrEmpty(confirm);

        if (!nameOk && su_nameField.text.Length > 0)
            SetInlineError(su_nameErrorText, "الرجاء إدخال الاسم");

        if (su_emailField.text.Length > 0 && !emailOk)
            SetInlineError(su_emailErrorText, "البريد الإلكتروني غير صحيح");

        if (su_passwordField.text.Length > 0 && !passwordOk)
            SetInlineError(su_passwordErrorText, "كلمة المرور يجب أن تكون 8 أحرف على الأقل وتحتوي على رقم");

        if (su_confirmPasswordField.text.Length > 0 && !confirmOk)
            SetInlineError(su_confirmPasswordErrorText, "كلمة المرور غير متطابقة");

        su_signUpButton.interactable = nameOk && emailOk && passwordOk && confirmOk;
    }

    // =========================
    // Validation - Login
    // =========================
    void ValidateLoginLive()
    {
        SetInlineError(li_emailErrorText, "");
        SetInlineError(li_passwordErrorText, "");

        if (li_loginButton == null || li_emailField == null || li_passwordField == null)
            return;

        string email = li_emailField.text.Trim();
        string pass = li_passwordField.text;

        bool emailOk = !string.IsNullOrEmpty(email) && IsValidEmail(email);
        bool passOk = !string.IsNullOrEmpty(pass);

        if (li_emailField.text.Length > 0 && !emailOk)
            SetInlineError(li_emailErrorText, "البريد الإلكتروني غير صحيح");

        if (li_passwordField.text.Length > 0 && !passOk)
            SetInlineError(li_passwordErrorText, "الرجاء إدخال كلمة المرور");

        li_loginButton.interactable = emailOk && passOk;
    }

    // =========================
    // Validation - Reset
    // =========================
    void ValidateResetLive()
    {
        SetInlineError(re_emailErrorText, "");

        if (re_sendButton == null || re_emailField == null)
            return;

        string email = re_emailField.text.Trim();
        bool emailOk = !string.IsNullOrEmpty(email) && IsValidEmail(email);

        if (re_emailField.text.Length > 0 && !emailOk)
            SetInlineError(re_emailErrorText, "البريد الإلكتروني غير صحيح");

        re_sendButton.interactable = emailOk;
    }

    // =========================
    // Actions - Sign Up
    // =========================
    void OnSignUpClicked()
    {
        HidePopup();
        HideAlreadyExistsPopup();

        ValidateSignUpLive();
        if (su_signUpButton == null || !su_signUpButton.interactable) return;

        string name = su_nameField.text.Trim();
        string email = su_emailField.text.Trim();
        string password = su_passwordField.text;

        SetLoading(true);
        su_signUpButton.interactable = false;

        auth.CreateUserWithEmailAndPasswordAsync(email, password).ContinueWithOnMainThread(task =>
        {
            SetLoading(false);

            if (task.IsCanceled)
            {
                ShowPopup("تم إلغاء العملية");
                ValidateSignUpLive();
                return;
            }

            if (task.IsFaulted)
            {
                HandleFirebaseError(task.Exception);
                ValidateSignUpLive();
                return;
            }

            FirebaseUser newUser = task.Result.User;
            UpdateUserProfile(newUser, name);
        });
    }

    void UpdateUserProfile(FirebaseUser user, string displayName)
    {
        UserProfile profile = new UserProfile { DisplayName = displayName };

        user.UpdateUserProfileAsync(profile).ContinueWithOnMainThread(_ =>
        {
            ShowPopup("تم إنشاء الحساب بنجاح");
            ClearSignUpFields();
            ValidateSignUpLive();

            // Optional: go to login after signup
            ShowLogin();
        });
    }

    void ClearSignUpFields()
    {
        if (su_nameField != null) su_nameField.text = "";
        if (su_emailField != null) su_emailField.text = "";
        if (su_passwordField != null) su_passwordField.text = "";
        if (su_confirmPasswordField != null) su_confirmPasswordField.text = "";
    }

    // =========================
    // Actions - Login
    // =========================
    void OnLoginClicked()
    {
        HidePopup();
        HideAlreadyExistsPopup();

        ValidateLoginLive();
        if (li_loginButton == null || !li_loginButton.interactable) return;

        string email = li_emailField.text.Trim();
        string pass = li_passwordField.text;

        SetLoading(true);
        li_loginButton.interactable = false;

        auth.SignInWithEmailAndPasswordAsync(email, pass).ContinueWithOnMainThread(task =>
        {
            SetLoading(false);

            if (task.IsCanceled)
            {
                ShowPopup("تم إلغاء العملية");
                ValidateLoginLive();
                return;
            }

            if (task.IsFaulted)
            {
                HandleFirebaseError(task.Exception);
                ValidateLoginLive();
                return;
            }

            ShowPopup("تم تسجيل الدخول بنجاح");
            ValidateLoginLive();

            // SceneManager.LoadScene("Home");
        });
    }

    // =========================
    // Actions - Reset Password (works + feedback)
    // =========================
    public void OnResetClicked()
    {

        HidePopup();
        HideAlreadyExistsPopup();

        Debug.Log("Reset button clicked ✅");

        ValidateResetLive();
        if (re_sendButton == null || !re_sendButton.interactable) return;

        string email = re_emailField.text.Trim();

        SetLoading(true);
        re_sendButton.interactable = false;

        auth.SendPasswordResetEmailAsync(email).ContinueWithOnMainThread(task =>
        {
            SetLoading(false);
            re_sendButton.interactable = true;

            if (task.IsCanceled)
            {
                ShowPopup("تم إلغاء العملية");
                ValidateResetLive();
                return;
            }

            if (task.IsFaulted)
            {
                HandleResetError(task.Exception);
                ValidateResetLive();
                return;
            }

            Debug.Log($"Reset email sent ✅ to: {email}");
            ShowPopup($"تم إرسال رابط إعادة تعيين كلمة المرور إلى:\n{email}\n\nتحقق من البريد (Inbox/Spam).");

            if (re_emailField != null) re_emailField.text = "";
            ValidateResetLive();

            // Optional: close reset subpanel after sending
            ShowLogin();
        });
    }

    void HandleResetError(System.AggregateException exception)
    {
        foreach (var e in exception.InnerExceptions)
        {
            if (e is Firebase.FirebaseException firebaseEx)
            {
                AuthError errorCode = (AuthError)firebaseEx.ErrorCode;

                switch (errorCode)
                {
                    case AuthError.InvalidEmail:
                        ShowPopup("البريد الإلكتروني غير صحيح");
                        return;

                    case AuthError.UserNotFound:
                        // If you prefer privacy:
                        // ShowPopup("إذا كان البريد مسجلاً لدينا، سيتم إرسال رابط إعادة التعيين.");
                        ShowPopup("لا يوجد حساب بهذا البريد الإلكتروني");
                        return;

                    case AuthError.NetworkRequestFailed:
                        ShowPopup("فشل الاتصال بالإنترنت");
                        return;

                    case AuthError.TooManyRequests:
                        ShowPopup("محاولات كثيرة، حاول لاحقًا");
                        return;

                    default:
                        ShowPopup("فشل إرسال رابط إعادة التعيين");
                        Debug.LogError($"Reset error: {errorCode}");
                        return;
                }
            }
        }

        ShowPopup("حدث خطأ غير متوقع");
    }

    // =========================
    // Firebase Errors (general)
    // =========================
    void HandleFirebaseError(System.AggregateException exception)
    {
        foreach (var e in exception.InnerExceptions)
        {
            if (e is Firebase.FirebaseException firebaseEx)
            {
                AuthError errorCode = (AuthError)firebaseEx.ErrorCode;

                if (errorCode == AuthError.EmailAlreadyInUse)
                {
                    ShowAlreadyExistsPopup("البريد الإلكتروني مستخدم بالفعل");
                    return;
                }

                ShowPopup(GetArabicErrorMessage(errorCode));
                Debug.Log($"Firebase Auth error: {errorCode}");
                return;
            }
        }

        ShowPopup("حدث خطأ غير متوقع");
    }

    string GetArabicErrorMessage(AuthError errorCode)
    {
        switch (errorCode)
        {
            case AuthError.InvalidEmail:
                return "البريد الإلكتروني غير صحيح";
            case AuthError.NetworkRequestFailed:
                return "فشل الاتصال بالإنترنت";
            case AuthError.TooManyRequests:
                return "محاولات كثيرة، حاول لاحقًا";

            case AuthError.WeakPassword:
                return "كلمة المرور ضعيفة جداً";

            case AuthError.UserNotFound:
                return "لا يوجد حساب بهذا البريد الإلكتروني";
            case AuthError.WrongPassword:
                return "كلمة المرور غير صحيحة";
            case AuthError.InvalidCredential:
                return "بيانات الدخول غير صحيحة";

            default:
                return "حدث خطأ أثناء العملية";
        }
    }

    // =========================
    // Helpers
    // =========================
    void SetInlineError(TextMeshProUGUI t, string msg)
    {
        if (t == null) return;
        t.text = msg;
        t.gameObject.SetActive(!string.IsNullOrEmpty(msg));
    }

    void SetLoading(bool isLoading)
    {
        if (loadingPanel != null) loadingPanel.SetActive(isLoading);
    }

    void ShowPopup(string message)
    {
        if (popupPanel == null) return;
        popupPanel.SetActive(true);
        popupPanel.transform.SetAsLastSibling();
        if (popupText != null) popupText.text = message;
    }

    void HidePopup()
    {
        if (popupPanel != null) popupPanel.SetActive(false);
    }

    void ShowAlreadyExistsPopup(string message)
    {
        if (alreadyExistsPopupPanel == null) return;
        alreadyExistsPopupPanel.SetActive(true);
        alreadyExistsPopupPanel.transform.SetAsLastSibling();
        if (alreadyExistsPopupText != null) alreadyExistsPopupText.text = message;
    }

    void HideAlreadyExistsPopup()
    {
        if (alreadyExistsPopupPanel != null)
            alreadyExistsPopupPanel.SetActive(false);
    }

    bool HasNumber(string s)
    {
        foreach (char c in s)
            if (char.IsDigit(c)) return true;
        return false;
    }

    bool IsValidEmail(string email)
    {
        try
        {
            var addr = new System.Net.Mail.MailAddress(email);
            return addr.Address == email;
        }
        catch { return false; }
    }
}