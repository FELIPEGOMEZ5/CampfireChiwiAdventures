using UnityEngine;

public class MovimientoJugador : MonoBehaviour
{
    private CharacterController controlador;
    private Animator animador;

    public Transform camara; // Referencia a la cámara
    public float velocidad = 5f;
    public float alturaSalto = 1.5f;
    public float gravedad = -9.8f;
    public float suavizadoRotacion = 0.15f; // Tiempo para suavizar el giro

    private float velocidadVertical;
    private float velocidadGiro; // Usado por SmoothDampAngle

    void Start()
    {
        controlador = GetComponent<CharacterController>();
        animador = GetComponent<Animator>();

        if (controlador == null)
            Debug.LogError("Falta el componente CharacterController en el jugador.");

        if (animador == null)
            Debug.LogError("Falta el componente Animator en el jugador.");

        if (camara == null)
            camara = Camera.main.transform; // Usa la Main Camera si no se asigna
    }

    void Update()
    {
        // Entradas de movimiento
        float entradaHorizontal = Input.GetAxis("Horizontal");
        float entradaVertical = Input.GetAxis("Vertical");

        // Dirección relativa a la cámara
        Vector3 direccion = camara.forward * entradaVertical + camara.right * entradaHorizontal;
        direccion.y = 0f; // Evitar inclinación vertical

        // Si hay movimiento
        if (direccion.magnitude > 0.1f)
        {
            // Calcular ángulo objetivo
            float anguloObjetivo = Mathf.Atan2(direccion.x, direccion.z) * Mathf.Rad2Deg;

            // Suavizar el giro
            float angulo = Mathf.SmoothDampAngle(
                transform.eulerAngles.y,
                anguloObjetivo,
                ref velocidadGiro,
                suavizadoRotacion
            );

            transform.rotation = Quaternion.Euler(0f, angulo, 0f);

            animador.SetBool("run", true);
        }
        else
        {
            animador.SetBool("run", false);
        }

        // Saltar si está en el suelo
        if (controlador.isGrounded)
        {
            if (velocidadVertical < 0)
                velocidadVertical = -2f;

            if (Input.GetKeyDown(KeyCode.Space))
            {
                velocidadVertical = Mathf.Sqrt(alturaSalto * -2f * gravedad);
                animador.SetTrigger("jump");
            }
        }

        // Aplicar gravedad
        velocidadVertical += gravedad * Time.deltaTime;

        // Movimiento final
        Vector3 movimiento = direccion.normalized * velocidad + Vector3.up * velocidadVertical;
        controlador.Move(movimiento * Time.deltaTime);
    }
}