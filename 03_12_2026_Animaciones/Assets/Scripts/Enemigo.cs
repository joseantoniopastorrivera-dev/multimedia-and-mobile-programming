using System.Collections;
using UnityEngine;

public class Enemigo : MonoBehaviour
{
    [SerializeField] int vida = 3;
    [SerializeField] float velocidad = 5, limIzquierdo = -6, limDerecho = 6, tiempoDisparo = 3;
    [SerializeField] bool derecha = true;
    [SerializeField] GameObject prefabExplosion, prefabBalaE;
    SpriteRenderer spriteRenderer;
    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        StartCoroutine(DisparoRepetitivo());
    }
    void Update()
    {
        Movimiento();
    }
    void Movimiento()
    {
        if (transform.position.x > limDerecho) derecha = false;
        if (transform.position.x < limIzquierdo) derecha = true;
        if (derecha) transform.position += new Vector3(velocidad, 0, 0) * Time.deltaTime;
        else transform.position += new Vector3(-velocidad, 0, 0) * Time.deltaTime;
    }
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Bala"))
        {
            vida--;
            Destroy(collision.gameObject);
            StartCoroutine(RecibirImpacto());
            if(vida <= 0)
            {
                Destroy(gameObject);
                Instantiate(prefabExplosion, transform.position, Quaternion.identity);
            }

        }
    }
    void OnCollisionEnter2D(Collision2D collision)
    {

    }

    IEnumerator DisparoRepetitivo()
    {
        while (true)
        {
            yield return new WaitForSeconds(tiempoDisparo);
            CrearBala();
        }
    }
    void CrearBala()
    {
        Instantiate(prefabBalaE, transform.position + Vector3.down, Quaternion.Euler(0, 0, -90));
    }
    IEnumerator RecibirImpacto()
    {
        spriteRenderer.color = new Color(0, 0.85f, 0.93f, 0.5f);
        yield return new WaitForSeconds(0.5f);
        spriteRenderer.color = Color.white;
    }

}
