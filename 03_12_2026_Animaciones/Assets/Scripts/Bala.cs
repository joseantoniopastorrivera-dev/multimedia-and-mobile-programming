using UnityEngine;

public class Bala : MonoBehaviour
{
    [SerializeField] float velocidad = 3;
    void Start()
    {
        
    }

    void Update()
    {
       // transform.position += new Vector3(0, velocidad, 0) * Time.deltaTime;
        transform.position += velocidad * transform.right * Time.deltaTime;
    }
}
