using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MoverEnemigos : MonoBehaviour
{
    [SerializeField] GameObject[] enemigos;
    [SerializeField] float velocidad;
    [SerializeField] Camera camara;
    [SerializeField] Vector2 posicionMinima, posicionMaxima;
    // Start is called before the first frame update
    void Start()
    {
        enemigos = GameObject.FindGameObjectsWithTag("Enemigo");
        camara = Camera.main;
        posicionMinima = camara.ViewportToWorldPoint(new Vector2(0, 0));
        posicionMaxima = camara.ViewportToWorldPoint(new Vector2(1, 1));
    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(Vector2.right * velocidad * Time.deltaTime);

        for (int i = 0; i < enemigos.Length; i++)
        {
            if (enemigos[i] != null && enemigos[i].transform.position.x < posicionMinima.x)
            {
                velocidad = -velocidad;
                transform.position -= new Vector3(0, 1,0);
                break;
            }
            if (enemigos[i] != null && enemigos[i].transform.position.x > posicionMaxima.x)
            {
                velocidad = -velocidad;
                transform.position -= new Vector3(0, 1, 0);
                break;
            }
        }
    }
}
