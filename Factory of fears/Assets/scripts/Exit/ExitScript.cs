using UnityEngine;
using UnityEngine.SceneManagement;
using static Codice.Client.Common.EventTracking.TrackFeatureUseEvent.Features.DesktopGUI.Filters;

public class ExitScript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
     private WaveSystem waveSystem;

    [SerializeField] private GameManager gameManager;

    private void Awake()
    {
        waveSystem = FindAnyObjectByType<WaveSystem>();
    }

    private void OnTriggerEnter(Collider collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            if(SceneManager.GetActiveScene().name == "Level_Lobby")
            {
                if (waveSystem.waveCleared == true)
                {
                    //"Room Cleared, Antidote Ingredient Obtained. Find the exit door." UI popup
                    //Application.Quit(); // for now
                    Debug.Log("Exit Requirements complete");

                    gameManager.OpenRequirementsCompletePanel();
                }
                else
                {
                    ///"Room Not Cleared, keep killing until you obtain the Antidote Ingredient." UI popup
                    Debug.Log("Exit Requirements not complete");

                    gameManager.OpenRequirementsNotCompletePanel();
                }
            }
            else if (SceneManager.GetActiveScene().name == "Level_Factory")
            {
                //level2

                if (waveSystem.waveCleared == true)
                {
                    //"Room Cleared, Antidote Ingredient Obtained. Find the exit door." UI popup
                   
                    Debug.Log("Exit Requirements complete");

                    gameManager.OpenLvl2RequirementsCompletePanel();
                }
                else
                {
                    ///"Room Not Cleared, keep killing until you obtain the Antidote Ingredient." UI popup
                    Debug.Log("Exit Requirements not complete");

                    gameManager.OpenRequirementsNotCompletePanel();
                }


            }

            

            
           
        }
    }


    


}
