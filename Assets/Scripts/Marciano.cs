using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Marciano : MonoBehaviour
{
    [SerializeField] public float velocidad;

    // Update is called once per frame
    void Update()
    {
        transform.Translate(Vector2.right * velocidad * Time.deltaTime);
    }
}
