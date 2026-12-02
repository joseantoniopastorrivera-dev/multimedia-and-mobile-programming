using System.Collections;
using UnityEngine;

public class Moneda : MonoBehaviour
{
    [SerializeField] float tiempoVida = 5;
    SpriteRenderer sr;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        StartCoroutine(Caducar());
    }

    // Espera, parpadea 3 veces y desaparece
    IEnumerator Caducar()
    {
        yield return new WaitForSeconds(tiempoVida);
        for(int i = 0; i < 3; i++)
        {
            sr.enabled = false;
            yield return new WaitForSeconds(0.2f);
            sr.enabled = true;
            yield return new WaitForSeconds(0.2f);
        }
        Destroy(gameObject);
    }
}
