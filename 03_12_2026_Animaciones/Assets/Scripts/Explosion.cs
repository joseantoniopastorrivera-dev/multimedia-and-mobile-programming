using UnityEngine;

public class Explosion : MonoBehaviour
{
    [SerializeField] float timer = 1;
    void Start()
    {
       //Destroy(gameObject, 1.5f);
    }

    void Update()
    {
        // timer -= Time.deltaTime;
        // if (timer < 0)
        //     Destroy(gameObject);
    }
    void Destruir()
    {
        Destroy(gameObject);
    }
}
