using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    
    public void StartGame()
    {
        SceneManager.LoadScene("Level_1"); // Lädt die Szene "Level_1", wenn das Spiel gestartet wird
    }

    public void LoadLevel(string levelName)
    {
        SceneManager.LoadScene(levelName); // Lädt die angegebene Szene basierend auf dem übergebenen Levelnamen
    }

    public void QuitGame()
    {
        Application.Quit(); // Beendet das Spiel, wenn es als Standalone-Anwendung läuft

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false; // Stop den Play-Modus im Unity Editor, wenn das Spiel dort läuft
#endif
    }

}
