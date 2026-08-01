using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class Bola : MonoBehaviour
{

    public bool isGameStarted = false;
    [SerializeField] public float velocidadBola = 50.0f;
    public Opciones opciones;
    Vector3 ultimaPosicion = Vector3.zero;
    Vector3 direccion = Vector3.zero;
    Rigidbody rb;
    private ControlBordes control;
    public UnityEvent BolaDestruida;

    private void Awake()
    {
        control = GetComponent<ControlBordes>();
    }


    public Vector3 veolcidadBola { get; internal set; }

    void Start()
    {
        Debug.Log("Start de Bola ejecutado");
        Vector3 posicionInicial = GameObject.FindGameObjectWithTag("Jugador").transform.position;
        posicionInicial.y += 3;
        this.transform.position = posicionInicial;
        this.transform.SetParent(GameObject.FindGameObjectWithTag("Jugador").transform);
        rb = this.gameObject.GetComponent<Rigidbody>();
        velocidadBola = opciones.velocidadBola;
    }

    void Update()
    {

        if (control.salioAbajo)
        {
            BolaDestruida.Invoke();
            Destroy(this.gameObject);
        }
        if (control.salioArriba)
        {
            direccion = transform.position - ultimaPosicion;
            Debug.Log("La Bola toco el borde superior");
            direccion.y *= -1;
            direccion.Normalize();
            rb.linearVelocity = velocidadBola * direccion;
            control.salioArriba = false;
            control.enabled = false;
            Invoke("HabilitarControl", 0.5f);
            
        }
        if (control.salioDerecha)
        {
            direccion = transform.position - ultimaPosicion;
            Debug.Log("La Bola toco el borde Derecho");
            direccion.x *= -1;
            direccion.Normalize();
            rb.linearVelocity = velocidadBola * direccion;
            control.salioDerecha = false;
            control.enabled = false;
            Invoke("HabilitarControl", 0.5f);
        }
        if (control.salioIzquierda)
        {
            direccion = transform.position - ultimaPosicion;
            Debug.Log("La Bola toco el borde izquierda");
            direccion.x *= -1;
            direccion.Normalize();
            rb.linearVelocity = velocidadBola * direccion;
            control.salioIzquierda = false;
            control.enabled = false;
            Invoke("HabilitarControl", 0.5f);
        }

        if (Input.GetKey(KeyCode.Space) || Input.GetButton ("Submit"))
        {
            Debug.Log("isGameStarted = " +isGameStarted);
            if (!isGameStarted)
            {
                Debug.Log("lanzando bola");
                isGameStarted = true;
                this.transform.SetParent(null);
                GetComponent<Rigidbody>().linearVelocity = velocidadBola * Vector3.up;
            }
        }
    }

    private void HabilitarControl()
    {
        control.enabled = true;
    }
   

    private void FixedUpdate()
    {
        ultimaPosicion = transform.position;
    }

    public void LateUpdate()
    {
        if (direccion != Vector3.zero) direccion = Vector3.zero;
    }


    

    
}

