using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SceneLoader : MonoBehaviour
{
    public Button backButton;

    void Start()
    {
        // Pastikan backButton di-assign baik melalui inspector atau secara dinamis
        if (backButton != null)
        {
            backButton.onClick.AddListener(LoadMainMenu);
        }
        else
        {
            Debug.LogError("BackButton tidak di-assign di inspector.");
        }
    }

    public void LoadMainMenu()
    {
        SceneManager.LoadScene("mainmenu"); // Pastikan nama scene sesuai dengan nama scene sebenarnya di proyek Anda
    }
}