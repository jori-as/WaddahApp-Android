using UnityEngine;
using Firebase.Auth;

public class LogoutManager : MonoBehaviour
{
    public GameObject Profile;      
    public GameObject EmptyPanel;   

    public void Logout()
    {
        FirebaseAuth.DefaultInstance.SignOut();
        Debug.Log("User signed out ✅");

        if (Profile != null)
            Profile.SetActive(false);

        if (EmptyPanel != null)
            EmptyPanel.SetActive(true);
    }
}