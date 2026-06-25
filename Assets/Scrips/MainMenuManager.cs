using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    public GameObject settingsPanel;
    public GameObject howToPanel;

    void Start()
    {
        Time.timeScale = 1f;
        AudioListener.pause = false;
    }
    // START GAME
    public void StartGame()
    {
        Time.timeScale = 1f;
        AudioListener.pause = false;
        PlayerPrefs.DeleteKey("Money");
        PlayerPrefs.DeleteKey("SuaTuoi");
        PlayerPrefs.DeleteKey("TranChauDen");
        PlayerPrefs.DeleteKey("TranChauTrang");
        PlayerPrefs.DeleteKey("NhaDam");
        PlayerPrefs.DeleteKey("StatisticsHistory");
        PlayerPrefs.DeleteKey("CurrentDay");
        PlayerPrefs.DeleteKey("DayTimer");
        PlayerPrefs.DeleteKey("CurrentPrice");
        //PlayerPrefs.DeleteAll();
        PlayerPrefs.SetInt("IsNewGame", 1);
        SceneManager.LoadScene("Game");
    }

    // CONTINUE
    public void ContinueGame()
    {
        Time.timeScale = 1f;
        AudioListener.pause = false;
        PlayerPrefs.SetInt("IsNewGame", 0);
        SceneManager.LoadScene("Game");
    }

    // SETTINGS
    public void OpenSettings()
    {
        settingsPanel.SetActive(true);
    }

    public void CloseSettings()
    {
        settingsPanel.SetActive(false);
    }

    // HOW TO PLAY
    public void OpenHowTo()
    {
        howToPanel.SetActive(true);
    }

    public void CloseHowTo()
    {
        howToPanel.SetActive(false);
    }

    // EXIT
    public void ExitGame()
    {
        Application.Quit();
    }
}