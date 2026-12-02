using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;
using Unity.VisualScripting;


public class Jugador : MonoBehaviour
{
    [SerializeField] int vida = 10, puntos = 0;
    [SerializeField] float velocidad = 5, fuerzaSalto = 8;
    [SerializeField] bool enSuelo = false;
    [SerializeField] LayerMask mascaraSuelo;
    // MEJORA SALTO: coyote y doble salto
    [SerializeField] float tiempoCoyote = 0.15f;
    [SerializeField] int saltosExtra = 1;
    float contadorCoyote;
    int saltosExtraRestantes;
    Collider2D col;
    public InputActionReference mover, atacar, saltar;
    [SerializeField] GameObject prefabBala;
    [SerializeField] Transform puntoDisparo;
    SpriteRenderer sr;
    Rigidbody2D rb;
    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<Collider2D>();
    }
   void Update()
    {
        float direccion = mover.action.ReadValue<float>();
        if(direccion > 0)
            transform.eulerAngles = new Vector3(0,0,0);
        else if(direccion < 0)
            transform.eulerAngles = new Vector3(0,180,0);
        // print(direccion);
        // transform.position += new Vector3(direccion, 0 , 0) * velocidad * Time.deltaTime;
        //rb.linearVelocity = new Vector2(direccion * velocidad, rb.linearVelocity.y);
        rb.linearVelocityX = direccion * velocidad;
        DetectarSuelo();
        ActualizarSaltos();
    }
    // MEJORA SALTO EN LOS BORDES: un rayo en cada pie en vez de uno en el centro
    private void DetectarSuelo()
    {
        Bounds limites = col.bounds;
        float y = limites.min.y + 0.05f;
        Vector3 pieIzquierdo = new Vector3(limites.min.x, y, 0);
        Vector3 pieDerecho = new Vector3(limites.max.x, y, 0);
        Vector3 direccion = Vector3.down;
        float distancia = 0.15f;
        RaycastHit2D contactoIzquierdo = Physics2D.Raycast(pieIzquierdo, direccion, distancia, mascaraSuelo);
        RaycastHit2D contactoDerecho = Physics2D.Raycast(pieDerecho, direccion, distancia, mascaraSuelo);
        Debug.DrawRay(pieIzquierdo, direccion * distancia, Color.red);
        Debug.DrawRay(pieDerecho, direccion * distancia, Color.red);
        if(contactoIzquierdo || contactoDerecho)
            enSuelo = true;
        else
            enSuelo = false;

    }
    // MEJORA COYOTE Y DOBLE SALTO: recarga los saltos al estar apoyado
    private void ActualizarSaltos()
    {
        bool apoyado = enSuelo && rb.linearVelocityY <= 0.1f;
        if(apoyado)
        {
            contadorCoyote = tiempoCoyote;
            saltosExtraRestantes = saltosExtra;
        }
        else
            contadorCoyote -= Time.deltaTime;
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Moneda"))
        {
            puntos += 25;
            Destroy(collision.gameObject);
        }
    }
    private void OnCollisionEnter2D(Collision2D collision){
        if(collision.gameObject.CompareTag("Tortuga")){
            // MEJORA PISAR TORTUGA: si la tocamos desde arriba, muere y rebotamos
            if(collision.GetContact(0).normal.y > 0.5f)
            {
                rb.linearVelocityY = fuerzaSalto * 2;
                Destroy(collision.gameObject);
            }
            else
            {
                vida--;

                StartCoroutine(Parpadeo());
            }
        }
        
        // if (collision.gameObject.CompareTag("Suelo"))
        // {
        //     enSuelo = true;
        // }
    }
    private void OnCollisionExit2D(Collision2D collision)
    {
        // if (collision.gameObject.CompareTag("Suelo"))
        // {
        //     enSuelo = false;
        // }
    }
 

    IEnumerator GolpeRojo(){
        sr.color = new Color(1, 0, 0, 0.5f);
        yield return new WaitForSeconds(0.2f);
        sr.color = Color.white;
    }
    IEnumerator Desaparecer(){
        
        while(sr.color.a > 0) {
            sr.color = new Color(1, 1, 1, sr.color.a - Time.deltaTime);
            yield return null;
        }
        Destroy(gameObject);
    }
    IEnumerator Parpadeo(){
        for(int i =0; i <3; i++)
        {
            sr.color = new Color(1, 1, 1, 0);
            yield return new WaitForSeconds(0.2f);
            sr.color = new Color(1, 1, 1, 1);
            yield return new WaitForSeconds(0.2f);
        }
    }

    private void Saltar(InputAction.CallbackContext obj)
    {
        //print("Saltar");
        // MEJORA COYOTE Y DOBLE SALTO
        if(contadorCoyote > 0)
        {
            rb.linearVelocityY = fuerzaSalto;
            contadorCoyote = 0;
        }
        else if(saltosExtraRestantes > 0)
        {
            rb.linearVelocityY = fuerzaSalto;
            saltosExtraRestantes--;
        }
        //rb.AddForce(new Vector2(0, fuerzaSalto), ForceMode2D.Impulse);
    }
    private void Atacar(InputAction.CallbackContext obj)
    {
        Instantiate(prefabBala, puntoDisparo.position, puntoDisparo.rotation);
    }
    void OnEnable()
    {
        atacar.action.started += Atacar;
        saltar.action.started += Saltar;
    }
    void OnDisable()
    {
        atacar.action.started -= Atacar;
        saltar.action.started -= Saltar;
    }

}
