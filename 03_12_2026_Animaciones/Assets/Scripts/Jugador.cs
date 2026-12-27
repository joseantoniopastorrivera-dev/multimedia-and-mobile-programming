using UnityEngine;
using UnityEngine.InputSystem;

public class Jugador : MonoBehaviour
{
    public InputActionReference mover, atacar;
    [SerializeField] float numeroDecimal = 0, velocidad = 3f;
    [SerializeField] int vida = 5;
    [SerializeField] string nombre = "PJ 1";
    [SerializeField] bool invulnerable = false;
    [SerializeField] Vector3 posicionInicial = new Vector3(0, 0, 0);
    [SerializeField] int[] municiones = { 500, 0, 0 };
    [SerializeField] GameObject prefabBala;
    void OnEnable()
    {
        atacar.action.started += Atacar;
    }
    void OnDisable()
    {
        atacar.action.started -= Atacar;
    }
    private void Atacar(InputAction.CallbackContext obj)
    {
        TripleDisparo();
    }
    void TripleDisparo()
    {
        CrearBala(new Vector3(0, 0.5f, 0), 90);
        CrearBala(new Vector3(0.4f, 0, 0), 60);
        CrearBala(new Vector3(-0.4f, 0, 0), 120);
    }
    void CrearBala(Vector3 desplazamiento, float angulo)
    {
        Instantiate(prefabBala, transform.position + desplazamiento, Quaternion.Euler(0, 0, angulo));
    }


    // Update is called once per frame
    void Update()
    {
        Vector2 direccion = mover.action.ReadValue<Vector2>();
        // print("Direccion: " + direccion);
        // print(Time.deltaTime);
        transform.position += velocidad * (Vector3)direccion * Time.deltaTime;

    }
}
