using UnityEngine;

public class PlayerDeath : MonoBehaviour
{
    public float deathY = -10f; // Coordenada límite

    void Update()
    {
        if (transform.position.y <= deathY)
        {
            Die();
        }
    }

    void Die()
    {
        Debug.Log("Jugador murió");
        
        // Aquí puedes:
        // - Reiniciar nivel
        // - Restar vida
        // - Mostrar animación
        // - Cargar escena

        // Ejemplo: reiniciar escena
        UnityEngine.SceneManagement.SceneManager.LoadScene(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene().name
        );
    }
}