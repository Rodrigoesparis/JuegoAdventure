using UnityEngine;
using UnityEngine.SceneManagement;

public class Ganar : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        Movimiento2D player = collision.GetComponent<Movimiento2D>();

        if (player != null)
        {
            SceneManager.LoadScene("LevelComplete");
        }
    }
}