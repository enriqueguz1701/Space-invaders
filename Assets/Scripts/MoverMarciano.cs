using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MoverMarciano : MonoBehaviour
{
    [SerializeField] private float velocidad;
    [SerializeField] private float orientacion = 1;
    Vector2 posicionMinima, posicionMaxima;
    Camera camara;
    float cronometro = 3.5f;
    // Start is called before the first frame update
    void Start()
    {
        camara = Camera.main;
        posicionMinima = camara.ViewportToWorldPoint(Vector2.zero);
        posicionMaxima = camara.ViewportToWorldPoint(new Vector2(1, 1));
    }

    // Update is called once per frame
    void Update()
    {
        if (transform.position.x <= posicionMinima.x)
        {
            transform.root.GetComponent<Marciano>().velocidad = transform.parent.GetComponent<Marciano>().velocidad * -1;
            transform.root.position -= new Vector3(0, 1, 0);
        }
        if (transform.position.x >= posicionMaxima.x)
        {
            transform.root.GetComponent<Marciano>().velocidad = transform.parent.GetComponent<Marciano>().velocidad * -1;
            transform.root.position -= new Vector3(0, 1, 0);
        }
    }
}
