using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    // Miguel cambia tu puta escena aqui gilipollas 
    public string sceneToLoad = "LevelComplete";

    public void PlayGame()
    {

        SceneManager.LoadScene(sceneToLoad);
    }

    public void ExitGame()
    {

        Application.Quit();


        Debug.Log("Salir del juego");
    }

    public void Menu()
    {
  SceneManager.LoadScene("MainMenu");
    }
}