using UnityEngine;
using UnityEngine.SceneManagement;
 
public class GameOverUI : MonoBehaviour
{
    public void Retry()
    {
        SceneManager.LoadScene("SampleScene");
    }
 
    public void BackToMenu()
    {
        SceneManager.LoadScene("GameOver");
    }

    public void ExitGame()
    {

        Application.Quit();


        Debug.Log("Salir del juego");
    }
}