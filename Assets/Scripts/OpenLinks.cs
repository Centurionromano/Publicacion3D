using UnityEngine;

public class OpenLinks : MonoBehaviour
{
    public void OpenGoogle()
    {
        Application.OpenURL("https://www.google.com");
    }

    public void OpenYouTube()
    {
        Application.OpenURL("https://www.youtube.com");
    }

    public void OpenFacebook()
    {
        Application.OpenURL("https://www.facebook.com");
    }
}
