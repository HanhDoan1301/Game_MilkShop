using UnityEngine;
using UnityEngine.SceneManagement;

public class GameMenu : MonoBehaviour
{
    public GameObject menuPanel;
    public GameObject pausePanel;
    public GameObject ingredientPanel;
    public GameObject pricePanel;
    public GameObject statisticsPanel;


    public IngredientShop ingredientShop;
    public PriceManager priceManager;

    public void ToggleMenu()
    {
        menuPanel.SetActive(!menuPanel.activeSelf);
    }

    public void PauseGame()
    {
        pausePanel.SetActive(true);
        menuPanel.SetActive(false);
        Time.timeScale = 0f;
        // PAUSE toàn bộ âm thanh
        AudioListener.pause = true;
    }

    public void ResumeGame()
    {
        pausePanel.SetActive(false);
        Time.timeScale = 1f;
        // bật lại toàn bộ âm thanh
        AudioListener.pause = false;
    }
    public void OpenIngredient()
    {
        ingredientPanel.SetActive(true);
        menuPanel.SetActive(false);
    }

    public void CloseIngredient()
    {
        ingredientPanel.SetActive(false);
        ingredientShop.ClearInput();
    }

    public void OpenPrice()
    {
        pricePanel.SetActive(true);
    }

    public void ClosePrice()
    {
        pricePanel.SetActive(false);
        priceManager.ClearInput();
    }
    public void ReturnToMainMenu()
    {
        // DỪNG gameplay
        Time.timeScale = 0f;
        // pause âm thanh
        AudioListener.pause = true;
        // save game
        FindFirstObjectByType<SaveSystem>().SaveGame();
        // load menu
        SceneManager.LoadScene("MainMenu");
    }

    public void OpenStatistics()
    {
        statisticsPanel.SetActive(true);

        menuPanel.SetActive(false);

        FindFirstObjectByType<StatisticsUI>().Show();
    }

    public void CloseStatistics()
    {
        statisticsPanel.SetActive(false);
    }

}