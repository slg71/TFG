using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DirectorAlucinacion : MonoBehaviour
{
    // Propiedad estática para el patrón Singleton
    public static DirectorAlucinacion Instance { get; private set; }

    [Header("Ramas evolutivas")]
    [SerializeField] private MecanismoDefensaSO mecanismoBase;
    [SerializeField] private List<MecanismoDefensaSO> ramaImpetu;
    [SerializeField] private List<MecanismoDefensaSO> ramaCautela;
    [SerializeField] private List<MecanismoDefensaSO> ramaTemplanza;

    [Header("Contadores de evolución (ciclo actual)")]
    // empiezan en 0 y no se recortan a 1.0 mientras se suma
    [SerializeField] private float contadorImpetu;
    [SerializeField] private float contadorCautela;
    [SerializeField] private float contadorTemplanza;

    [Header("Contadores globales de evolución (acumulados)")]
    // nunca se reinician, solo se suman. Se usan para determinar la evolución final del jugador
    [SerializeField] private float contadorGlobalImpetu;
    [SerializeField] private float contadorGlobalCautela;
    [SerializeField] private float contadorGlobalTemplanza;

    [Header("Progreso y estado")]
    [SerializeField] private int indiceImpetu;
    [SerializeField] private int indiceCautela;
    [SerializeField] private int indiceTemplanza;

    //referencia a mecanismo activo, que es el que se está usando actualmente en el juego, que se arranca con S0_Base
    [SerializeField] private MecanismoDefensaSO mecanismoActivo;

    // lista de historial de transformaciones para el espejo de pausa o saber si rechazó todo
    [SerializeField] private List<MecanismoDefensaSO> historialTransformaciones = new List<MecanismoDefensaSO>();

    // rango de nivel de alucinacion empezando en 0 hasta 100
    [Range(0f, 100f)]
    [SerializeField] private float nivelAlucinacion;

    [Header("Reglas de evaluación")]
    // acciones minimas tramo por ejemplo 0.6 de peso total minimo en el tramo para que una sola acción no dé un 100% falso
    [SerializeField] private float accionesMinimasTramo = 0.6f;
    [SerializeField] private float umbralMayoriaBase = 0.45f;
    [SerializeField] private float umbralMayoriaActual;
    [SerializeField] private float margenVentaja = 0.15f;
    [SerializeField] private float incrementoRechazo = 0.15f;
    [SerializeField] private bool consentimientoPendiente;
    // referencia temporal al mecanismo candidato que se está evaluando para ver si se acepta o rechaza, y que se resetea a null cuando se acepta o rechaza
    [SerializeField] private MecanismoDefensaSO mecanismoCandidato;

    // evento de mecanismo cambiado, enviando el nuevo mecanismo activo
    public delegate void MecanismoCambiado(MecanismoDefensaSO nuevoMecanismo);

    // evento de consentimiento solicitado, enviando el candidato mecanismo.
    public delegate void ConsentimientoSolicitado(MecanismoDefensaSO candidatoMecanismo);

    // evento de alucinación actualizada, enviando el nivel de alucinación actual
    public delegate void AlucinacionActualizada(float nivelAlucinacion);

    // Declarar los eventos usando el delegado correspondiente
    public event MecanismoCambiado OnMecanismoCambiado;
    public event ConsentimientoSolicitado OnConsentimientoSolicitado;
    public event AlucinacionActualizada OnAlucinacionActualizada;


    // ------------------- TO DO: getters sin set
    void Awake()
    {
        // Inicializar el director de alucinación
        // si no existe otra instancia, guardo como referencia global y marco como dontdestroyonload, en caso contrario la destruyo
        if (Instance == null || Instance == this)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);

            // inicializar mecanismo y umbral
            mecanismoActivo = mecanismoBase;
            umbralMayoriaActual = umbralMayoriaBase;
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    
    //// Start is called before the first frame update
    //void Start()
    //{
        
    //}

    // Update is called once per frame
    void Update()
    {
        // ------------------- TO DO: teclas de prueba
    }

    // registro centralizado
    private void RegistroAlucinacion(Dimension dimension, float peso, float nivelAlu)
    {
        // sumar peso al contador actual y global de la dimension correspondiente
        switch (dimension)
        {
            case Dimension.Impetu:
                contadorImpetu += peso;
                contadorGlobalImpetu += peso;
                break;
            case Dimension.Cautela:
                contadorCautela += peso;
                contadorGlobalCautela += peso;
                break;
            case Dimension.Templanza:
                contadorTemplanza += peso;
                contadorGlobalTemplanza += peso;
                break;
            default:
                Debug.LogWarning("Dimension desconocida: " + dimension);
                return;
        }

        // actualizar nivel de alucinacion
        nivelAlucinacion = Mathf.Clamp(nivelAlucinacion + nivelAlu, 0f, 100f);

        // disparar evento de alucinacion actualizada
        OnAlucinacionActualizada?.Invoke(nivelAlucinacion);
    }

    // ------------------- TO DO: metodos publicos para registrar acciones de alucinacion, que llamen a RegistroAlucinacion con los parametros correspondientes
    // 3 puntuales, 3 continuos (Update)

    // ------------------- TO DO: evaluacion de mayoria en cada checkpoint o prueba
    // 1. si consentimientoSolicitado == true -> return;
    // 2. sumar 3 contadores
    // si suma < accionesMinimasTramo -> return;
    // 3. normalizar 3 valores dividiendo cada contador de tramo entre suma anterior
    // 4. calcular mayor valor y segundo mayor valor (metodo auxliar)
    // 5. si mayor valor >= umbralMayorActual && (mayor valor - segundo mayor valor) >= margenVentaja
    // 6. segun dimension del mayor valor, obten su lista de mecanismos y su índice actual, si mecanismo ya usada -> return sin lanzar consentimiento
    // 7. si cumple todo -> mecanismoCandidato = lista[indice] consentimientoSolicitado = true OnConsentimientoSolicitado?.Invoke(mecanismoCandidato)

    // ------------------- TO DO: respuesta del jugador al consentimiento solicitado
    // 1. si acepta ->
    // mecanismoActivo = mecanismoCandidato, indice++ de la dimension correspondiente, historialTransformaciones.Add(mecanismoActivo), 0f a los contadores de tramo (no global), umbralMayoriaActual = umbralMayoriaBase, consentimientoPendiente = false, mecanismoCandidato = null, OnMecanismoCambiado?.Invoke(mecanismoActivo)
    // 2. si rechaza -> 
    // umbralMayoriaActual = Mathf.Clamp(umbralMayorActual + incrementoRechazo, 0.95f), consentimientoPendiente = false, mecanismoCandidato = null

    // ------------------- TO DO: consultas
    // DimensionDominanteTramo() -> compara los 3 contadores de tramo y devuelve la dimesnion mayor else ninguna
    // DimensionDominanteGlobal() -> si historialTransformaciones.Count == 0, devuelve ninguna else compara los 3 contadores globales y devuelve la dimension mayor
}
