using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Nave : MonoBehaviour
{
    [SerializeField] private float velocidad;
    [SerializeField] private GameObject disparo;
    [SerializeField] private Transform posicionDisparo;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(Vector2.right * velocidad * Input.GetAxis("Horizontal") * Time.deltaTime);

        if (Input.GetButtonDown("Jump"))
        {
            Instantiate(disparo, posicionDisparo.position, posicionDisparo.rotation);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.transform.tag == "Disparo" || collision.transform.tag == "Enemigo")
        {
            Destroy(collision.gameObject);
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }
}
