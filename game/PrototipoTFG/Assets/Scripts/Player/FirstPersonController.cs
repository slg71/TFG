using UnityEngine;

public class FirstPersonController : MonoBehaviour
{
    [Header("Movement")]
    public float speed = 5f;
    private float velocidadBase = 5f;
    private float velocidadAgachado = 2.5f;
    private float multVelocidadActual = 1f;
    public float gravity = -9.81f;

    private float alturaNormal;
    private Vector3 centroNormal;
    private float camaraYNormal;
    private float alturaAgachado = 1f;
    private float velocidadAgachar = 10f;

    [Header("Camara")]
    public Transform camaraPlayer;
    public float sensitivity = 2f;

    private CharacterController controller;
    private float rotationX = 0f;
    private Vector3 speedVertical;

    [Header("Pausa")]
    public bool isPaused = false;
    [SerializeField] private bool controlBlock = false;

    [Header("Mecanismo")]
    [SerializeField] private bool suscrito = false;

    //****************************************************************
    //********************** MAIN METODOS ****************************
    //****************************************************************

    // Start is called before the first frame update
    void Start()
    {
        controller = GetComponent<CharacterController>();

        alturaNormal = controller.height;
        centroNormal = controller.center;
        if (camaraPlayer != null)
        {
            camaraYNormal = camaraPlayer.localPosition.y;
        }

        //reintento
        suscribir();

        speed = velocidadBase * multVelocidadActual;

        // block y ocluto el raton
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (controlBlock)
        {
            return;
        }

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isPaused)
            {
                Resume();
            }
            else
            {
                Pause();
            }
        }

        if(isPaused)
        {
            return;
        }

        //// mientras se mantenga presionado el shift, el player se agacha, si se suelta vuelve a la altura normal
        //if (Input.GetKey(KeyCode.LeftShift))
        //{
        //    Agachar();
        //}
        //else
        //{
        //    controller.height = 2f;
        //    speed = velocidadBase * multVelocidadActual;
        //}
        ActualizarAgachado(Input.GetKey(KeyCode.LeftShift));

        Move();
        RotateCam();
    }


    //****************************************************************
    //************************ TIEMPO ********************************
    //****************************************************************
    public void Resume()
    {
        if (controlBlock)
        {
            return;
        }

        isPaused = false;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        // reanudar el tiempo del juego
        Time.timeScale = 1f;
        // ocultar el menu de pausa
    }

    private void Pause()
    {
        isPaused = true;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        // detener el tiempo del juego
        Time.timeScale = 0f;
        // mostrar el menu de pausa

    }

    public void setControlBlock(bool block)
    {
        controlBlock = block;

        if (block)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }else if (!isPaused)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }


    //****************************************************************
    //*********************** MOVIMIENTO *****************************
    //****************************************************************
    private void ActualizarAgachado(bool agachado)
    {
        // Altura y velocidad objetivo (sin bajar nunca de radius * 2)
        float alturaObjetivo = agachado ? Mathf.Max(alturaAgachado, controller.radius * 2f) : alturaNormal;
        speed = (agachado ? velocidadAgachado : velocidadBase) * multVelocidadActual;

        // Cambio suave de altura
        controller.height = Mathf.Lerp(controller.height, alturaObjetivo, Time.deltaTime * velocidadAgachar);

        // Cuánto ha bajado para compensar centro y cámara por igual
        float bajada = alturaNormal - controller.height;
        controller.center = new Vector3(centroNormal.x, centroNormal.y - (bajada * 0.5f), centroNormal.z);

        if (camaraPlayer != null)
        {
            Vector3 posCam = camaraPlayer.localPosition;
            posCam.y = camaraYNormal - bajada;
            camaraPlayer.localPosition = posCam;
        }
    }

    private void Move()
    {
        float moveX = Input.GetAxis("Horizontal"); // A D
        float moveZ = Input.GetAxis("Vertical"); // W S

        Vector3 direction = transform.right * moveX + transform.forward * moveZ;
        if (direction.sqrMagnitude > 1f)
        {
            direction.Normalize();
        }
        controller.Move(direction * speed * Time.deltaTime);

        // aplicar gravedad
        if(controller.isGrounded && speedVertical.y < 0)
        {
            speedVertical.y = -2f; // fuerza de gravedad
        }

        speedVertical.y += gravity * Time.deltaTime;
        controller.Move(speedVertical * Time.deltaTime);
    }
    private void RotateCam()
    {
        if (camaraPlayer == null) return;

        float mouseX = Input.GetAxis("Mouse X") * sensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * sensitivity;
        
        // rotar la cam up y down
        rotationX -= mouseY;
        rotationX = Mathf.Clamp(rotationX, -90f, 90f);
        camaraPlayer.localRotation = Quaternion.Euler(rotationX, 0f, 0f);
        
        // rotar hacia los lados el player
        transform.Rotate(Vector3.up * mouseX);
    }


    //****************************************************************
    //************************ MECANISMO *****************************
    //****************************************************************
    private void suscribir()
    {
        if (suscrito || DirectorAlucinacion.Instance == null)
        {
            return;
        }

        DirectorAlucinacion.Instance.OnMecanismoCambiado += MecanismoCambiado;
        suscrito = true;

        MecanismoDefensaSO mecanismoActual = DirectorAlucinacion.Instance.getMecanismoDefensaSO();
        if (mecanismoActual != null)
        {
            multVelocidadActual = mecanismoActual.getMultVelocidad;
        }
    }
    private void MecanismoCambiado (MecanismoDefensaSO nuevoMecanismo)
    {
        if (nuevoMecanismo != null)
        {
            multVelocidadActual = nuevoMecanismo.getMultVelocidad;
        }
    }

    private void OnEnable()
    {
        suscribir();
    }

    private void OnDisable()
    {
        if (suscrito && DirectorAlucinacion.Instance != null)
        {
            DirectorAlucinacion.Instance.OnMecanismoCambiado -= MecanismoCambiado;
        }
        suscrito = false;
    }
}
