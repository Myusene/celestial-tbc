using UnityEngine;

public class MenuManager : MonoBehaviour
{
    public GameObject MainMenu;

    public GameObject MainMenuPanel;

    public GameObject JetsScreen;
    
    public GameObject SkillsScreen;

    public GameObject OptionsPopup;

    GameObject[] menuButtons;

    void Awake()
    {
        menuButtons = new GameObject[] { MainMenuPanel, JetsScreen, SkillsScreen };
        Time.timeScale = 0f;

        OptionsPopup.SetActive(false);

        Showscreen(MainMenuPanel);
    }

    public void Showscreen(GameObject screen)
    {
        foreach (GameObject s in menuButtons)
        {
            s.SetActive( s == screen);
        }

        
    }

    public void OpenOptions()
    {
        OptionsPopup.SetActive(true);
    }

    public void CloseOptions()
    {
        OptionsPopup.SetActive(false);
    }

    public void PlayButton()
    {
        Time.timeScale = 1f;
        MainMenu.SetActive(false);
    }
    
    public void QuitButton()
    {
        Debug.Log("Quit");
        Application.Quit();
    }
}
