using UnityEngine;

public class Tortuga : MonoBehaviour
{
    [SerializeField] bool derecha = true;
    [SerializeField] float velocidad = 3;
    Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        Girar();
    }

    void Update()
    {
        if(derecha)
            rb.linearVelocity = new Vector2(velocidad, rb.linearVelocity.y);
        else
            rb.linearVelocity = new Vector2(-velocidad, rb.linearVelocity.y);
    }
    // MEJORA PATRULLA: al tocar un Tope cambia de sentido
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("Tope"))
        {
            derecha = !derecha;
            Girar();
        }
    }
    // Mira hacia donde camina, igual que el Jugador
    private void Girar()
    {
        if(derecha)
            transform.eulerAngles = new Vector3(0, 0, 0);
        else
            transform.eulerAngles = new Vector3(0, 180, 0);
    }
}
