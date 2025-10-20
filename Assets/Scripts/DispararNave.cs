using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DispararNave : MonoBehaviour
{
    [SerializeField] private GameObject disparo; 
    // Start is called before the first frame update
    void Start()
    {
        StartCoroutine(Disparar());
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    IEnumerator Disparar()
    {
        while (true)
        {
            float tiempo = Random.Range(3, 10);
            yield return new WaitForSeconds(tiempo);
            Vector2 posicionDisparo = transform.position;
            posicionDisparo.y += 0.5f;
            Instantiate(disparo, posicionDisparo, transform.rotation);
        }
    }
}
