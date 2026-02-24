using UnityEngine;

public class DeathZone : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        Movimiento2D player = collision.GetComponent<Movimiento2D>();

        if (player != null)
        {
            player.InstantDeath();
        }
    }
}