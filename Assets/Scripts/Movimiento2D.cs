using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using TMPro;

public class Movimiento2D : MonoBehaviour
{

    private bool invulnerable = false;

    [Header("Vida")]
    public float velocidad = 6f;
    public float fuerzaSalto = 8f;
    public int lives;
    public int maxLives = 3;

    [Header("UI")]
    public TextMeshProUGUI livesText;

    private Rigidbody2D rb;
    private bool enElSuelo;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Start()
    {
        ActualizarUI();
    }

    void Update()
    {
        float movimientoX = 0f;

        if (Keyboard.current.aKey.isPressed) movimientoX = -1f;
        if (Keyboard.current.dKey.isPressed) movimientoX = 1f;

        rb.linearVelocity = new Vector2(movimientoX * velocidad, rb.linearVelocity.y);

        if (Keyboard.current.spaceKey.wasPressedThisFrame && enElSuelo)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, fuerzaSalto);
            enElSuelo = false;
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Suelo"))
        {
            enElSuelo = true;
        }
    }

    public void TakeDamage(int damage)
    {
        if (invulnerable) return;

        lives -= damage;
        ActualizarUI();

        if (lives <= 0)
        {
            SceneManager.LoadScene("GameOver");
        }

        StartCoroutine(InvulnerabilityCoroutine());
    }

    private System.Collections.IEnumerator InvulnerabilityCoroutine()
    {
        invulnerable = true;
        yield return new WaitForSeconds(2f);
        invulnerable = false;
    }

    public void InstantDeath()
    {
        lives = 0;
        ActualizarUI();
        Die();
    }

    void Die()
    {
        SceneManager.LoadScene("GameOver");
    }

    void ActualizarUI()
    {
        if (livesText != null)
        {
            livesText.text = "Vidas: " + lives;
        }
    }
}