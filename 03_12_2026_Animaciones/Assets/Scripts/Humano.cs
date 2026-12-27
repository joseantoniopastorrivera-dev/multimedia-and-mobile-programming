
using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class Humano : MonoBehaviour
{
    [SerializeField] int municion = 10, maxMunicion = 10;
    [SerializeField] float velocidad = 5, fuerzaSalto = 6, distanciaSensorSuelo = 0.6f;
    [SerializeField] bool enSuelo = false;
    [SerializeField] LayerMask mascaraSuelo;
    [SerializeField] InputActionReference mover, saltar, atacar;
    [SerializeField] GameObject prefabBala;
    [SerializeField] Transform puntoDisparo;
    [SerializeField] TMP_Text textMunicion;
    [SerializeField] Image imageBarra;
    Rigidbody2D rb;
    Animator animator;
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        StartCoroutine(RecargaBala());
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
    private void Atacar(InputAction.CallbackContext obj)
    {
        animator.SetTrigger("atacar");
    }
    void CrearBala()
    {
        if (municion > 0)
        {
            municion--;
            Instantiate(prefabBala, puntoDisparo.position, puntoDisparo.rotation);
        }
    }
    IEnumerator RecargaBala()
    {
        while (true)
        {
            yield return new WaitForSeconds(2);
            if (municion < maxMunicion) municion++;
        }
    }
    private void Saltar(InputAction.CallbackContext obj)
    {
        if (enSuelo)
            rb.linearVelocityY = fuerzaSalto;
    }
    void Update()
    {
        SensorSuelo();
        Movimiento();
        ActualizarAnimator();
        ActualizarHUD();
    }
    void Movimiento()
    {
        float direccion = mover.action.ReadValue<float>();
        rb.linearVelocityX = velocidad * direccion;
        if (direccion < 0)
            transform.rotation = Quaternion.Euler(0, 180, 0);
        else if (direccion > 0)
            transform.rotation = Quaternion.Euler(0, 0, 0);
    }
    void SensorSuelo()
    {
        RaycastHit2D hit = Physics2D.Raycast(transform.position, Vector2.down, distanciaSensorSuelo, mascaraSuelo);
        Debug.DrawRay(transform.position, Vector2.down * distanciaSensorSuelo, Color.red);
        enSuelo = hit ? true : false;
    }
    void ActualizarAnimator()
    {
        if (rb.linearVelocityX == 0)
            animator.SetBool("movx", false);
        else
            animator.SetBool("movx", true);
        animator.SetFloat("vely", rb.linearVelocityY);
        animator.SetBool("ensuelo", enSuelo);
    }
    void ActualizarHUD()
    {
        textMunicion.text = municion + " MUNICIÓN";
        imageBarra.fillAmount = municion / (float)maxMunicion;
    }
}
