using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    //Insert Panels
    [SerializeField] private GameObject requirementsCompletePanel;
    [SerializeField] private GameObject requirementsNotCompletePanel;
    [SerializeField] private GameObject lvl2RequirementsCompletePanel;
    [SerializeField] private GameObject deathPanel;

    //MAIN SCENES
    public void OpenMainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }

    public void OpenLobbyLevel()
    {
        SceneManager.LoadScene("Level_Lobby");
    }

    public void OpenFactoryLevel()
    {
        SceneManager.LoadScene("Level_Factory");
    }


    //Death UI PANEL

    public void OpenDeathPanel()
    {
        deathPanel.SetActive(true);
        Time.timeScale = 0f;
        Cursor.visible = true;
    }

    //Exit UI PANELS
    public void OpenRequirementsCompletePanel()
    {
        requirementsCompletePanel.SetActive(true);

        Time.timeScale = 0f;
        Cursor.visible = true;
    }

    public void CloseRequirementsCompletePanel()
    {
        requirementsCompletePanel.SetActive(false);

        Time.timeScale = 1f;
        Cursor.visible = false;
    }


    public void OpenRequirementsNotCompletePanel()
    {
        requirementsNotCompletePanel.SetActive(true);
        Time.timeScale = 0f;
        Cursor.visible = true;
    }

    public void CloseRequirementsNotCompletePanel()
    {
        requirementsNotCompletePanel.SetActive(false);
        Time.timeScale = 1f;
        Cursor.visible = false;
    }

    public void OpenLvl2RequirementsCompletePanel()
    {
        lvl2RequirementsCompletePanel.SetActive(true);
        Time.timeScale = 0f;
        Cursor.visible = true;
    }

    public void CloseLvl2RequirementsCompletePanel()
    {
        lvl2RequirementsCompletePanel.SetActive(false);
        Time.timeScale = 1f;
        Cursor.visible = false;
    }
}
