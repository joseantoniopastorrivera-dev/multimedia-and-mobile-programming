using System.Collections;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField] GameObject prefabRoca;
    void Start()
    {
        StartCoroutine(SpawnRoca());
    }
    IEnumerator SpawnRoca()
    {
        while (true)
        {
            yield return new WaitForSeconds(Random.Range(2f,4f));
            CreaRoca();
        }
    }
    void CreaRoca()
    {
        Vector3 posicion = new Vector3(Random.Range(-9f, 9f), Random.Range(-5f, 5f), 0);
        Instantiate(prefabRoca, posicion, Quaternion.Euler(0, 0, Random.Range(0, 360)));
    }

}
