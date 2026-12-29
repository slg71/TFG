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
    private Dimension dimensionCandidata = Dimension.Ninguna;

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


    // getters sin set
    public MecanismoDefensaSO getMecanismoDefensaSO() { return mecanismoActivo; }
    public float getNivelAlucinacion() { return nivelAlucinacion; }
    public bool getConsentimientoPendiente() { return consentimientoPendiente; }

    // cosas de debug
    public float getContadorImpetu() { return contadorImpetu; }
    public float getContadorCautela() { return contadorCautela; }
    public float getContadorTemplanza() { return contadorTemplanza; }
    public float getContadorGlobalImpetu() { return contadorGlobalImpetu; }
    public float getContadorGlobalCautela() { return contadorGlobalCautela; }
    public float getContadorGlobalTemplanza() { return contadorGlobalTemplanza; }
    public int getIndiceImpetu() { return indiceImpetu; }
    public int getIndiceCautela() { return indiceCautela; }
    public int getIndiceTemplanza() { return indiceTemplanza; }
    public float getUmbralMayoriaActual() { return umbralMayoriaActual; }

    void Awake()
    {
        // Inicializar el director de alucinación
        // si no existe otra instancia, guardo como referencia global y marco como dontdestroyonload, en caso contrario la destruyo
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        if (mecanismoBase == null)
        {
            Debug.LogWarning("Mecanismo base no asignado en el Inspector. Asignando un mecanismo base por defecto.");
        }
        // Inicializar mecanismo y umbral
        mecanismoActivo = mecanismoBase;
        umbralMayoriaActual = umbralMayoriaBase;
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }


    //// Start is called before the first frame update
    //void Start()
    //{

    //}

    // Update is called once per frame
    void Update()
    {
        if (Time.timeScale == 0f)
        {
            return;
        }
        if (Input.GetKeyDown(KeyCode.K))
        {
            EvaluarConsentimiento();
        }
    }

    // registro centralizado
    private void RegistroAlucinacion(Dimension dimension, float peso, float nivelAlu)
    {
        if (Time.timeScale == 0f || consentimientoPendiente || (peso == 0f && nivelAlu == 0f))
        {
            return;
        }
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

    // metodos publicos para registrar acciones de alucinacion, que llamen a RegistroAlucinacion con los parametros correspondientes
    // 3 puntuales, 3 continuos (Update)
    public void RegistrarConfrontacion()
    {
        RegistroAlucinacion(Dimension.Impetu, 0.15f, 5f);
    }
    public void RegistrarEvasion()
    {
        RegistroAlucinacion(Dimension.Cautela, 0.20f, -3f);
    }
    public void RegistrarResolucion()
    {
        RegistroAlucinacion(Dimension.Templanza, 0.25f, -5f);
    }
    public void RegistrarConfrontacionContinuo()
    {
        RegistroAlucinacion(Dimension.Impetu, 0.05f * Time.deltaTime, 2f * Time.deltaTime);
    }
    public void RegistrarEvasionContinuo()
    {
        RegistroAlucinacion(Dimension.Cautela, 0.05f * Time.deltaTime, -1f * Time.deltaTime);
    }
    public void RegistrarResolucionContinuo()
    {
        RegistroAlucinacion(Dimension.Templanza, 0.05f * Time.deltaTime, -2f * Time.deltaTime);
    }

    // evaluacion de mayoria en cada checkpoint o prueba
    // 1. si consentimientoSolicitado == true -> return;
    // 2. sumar 3 contadores
    // si suma < accionesMinimasTramo -> return;
    // 3. normalizar 3 valores dividiendo cada contador de tramo entre suma anterior
    // 4. calcular mayor valor y segundo mayor valor (metodo auxliar)
    // 5. si mayor valor >= umbralMayorActual && (mayor valor - segundo mayor valor) >= margenVentaja
    // 6. segun dimension del mayor valor, obten su lista de mecanismos y su índice actual, si mecanismo ya usada -> return sin lanzar consentimiento
    // 7. si cumple todo -> mecanismoCandidato = lista[indice] consentimientoSolicitado = true OnConsentimientoSolicitado?.Invoke(mecanismoCandidato)
    public void EvaluarConsentimiento()
    {
        //1.
        if (consentimientoPendiente == true || Time.timeScale == 0f)
        {
            return;
        }
        //2.
        float totalTramo = contadorImpetu + contadorCautela + contadorTemplanza;
        if (totalTramo <= 0f || totalTramo < accionesMinimasTramo)
        {
            return;
        }

        //3.
        float normalizadoImpetu = contadorImpetu / totalTramo;
        float normalizadoCautela = contadorCautela / totalTramo;
        float normalizadoTemplanza = contadorTemplanza / totalTramo;

        //4.
        float[] mayorValorYSegundo = ObtenerMayorYSegundoMayor(normalizadoImpetu, normalizadoCautela, normalizadoTemplanza);

        float mayorValor = mayorValorYSegundo[0];
        float segundoMayorValor = mayorValorYSegundo[1];

        //5.
        if (mayorValor > segundoMayorValor && mayorValor >= umbralMayoriaActual && (mayorValor - segundoMayorValor) >= margenVentaja)
        {
            //6.
            Dimension dimGanadora = Dimension.Ninguna;
            List<MecanismoDefensaSO> listaMecanismos = null;
            int indiceActual = 0;
            if (mayorValor == normalizadoImpetu)
            {
                dimGanadora = Dimension.Impetu;
                listaMecanismos = ramaImpetu;
                indiceActual = indiceImpetu;
            }
            else if (mayorValor == normalizadoCautela)
            {
                dimGanadora = Dimension.Cautela;
                listaMecanismos = ramaCautela;
                indiceActual = indiceCautela;
            }
            else if (mayorValor == normalizadoTemplanza)
            {
                dimGanadora = Dimension.Templanza;
                listaMecanismos = ramaTemplanza;
                indiceActual = indiceTemplanza;
            }
            if (listaMecanismos != null && indiceActual < listaMecanismos.Count && indiceActual >= 0)
            {
                MecanismoDefensaSO candidato = listaMecanismos[indiceActual];
                //7.
                if (candidato != null && !historialTransformaciones.Contains(candidato))
                {
                    dimensionCandidata = dimGanadora;
                    mecanismoCandidato = candidato;
                    consentimientoPendiente = true;
                    OnConsentimientoSolicitado?.Invoke(mecanismoCandidato);
                }
            }
        }
    }

    //metodo auxiliar para obtener el valor contador mayor y el segundo mayor valor de los contadores normalizados
    private float[] ObtenerMayorYSegundoMayor(float impetu, float cautela, float templanza)
    {
        float mayor = Mathf.Max(impetu, cautela, templanza);
        float segundoMayor = Mathf.Max(
            Mathf.Min(impetu, cautela),
            Mathf.Min(impetu, templanza),
            Mathf.Min(cautela, templanza)
        );
        return new float[] { mayor, segundoMayor };
    }

    // respuesta del jugador al consentimiento solicitado
    // 1. si acepta ->
    // mecanismoActivo = mecanismoCandidato, indice++ de la dimension correspondiente, historialTransformaciones.Add(mecanismoActivo), 0f a los contadores de tramo (no global), umbralMayoriaActual = umbralMayoriaBase, consentimientoPendiente = false, mecanismoCandidato = null, OnMecanismoCambiado?.Invoke(mecanismoActivo)
    // 2. si rechaza -> 
    // umbralMayoriaActual = Mathf.Clamp(umbralMayorActual + incrementoRechazo, 0.95f), consentimientoPendiente = false, mecanismoCandidato = null
    public void ResponderConsentimiento(bool respuesta)
    {
        if (respuesta)
        {
            AceptarTransformacion();
        }
        else
        {
            RechazarTransformacion();
        }
    }
    private void AceptarTransformacion()
    {
        if (!consentimientoPendiente || mecanismoCandidato == null)
        {
            return;
        }
        mecanismoActivo = mecanismoCandidato;

        // incrementar el índice correspondiente
        switch (dimensionCandidata)
        {
            case Dimension.Impetu:
                indiceImpetu++;
                break;
            case Dimension.Cautela:
                indiceCautela++;
                break;
            case Dimension.Templanza:
                indiceTemplanza++;
                break;
            default:
                Debug.LogWarning("Dimension candidata invalida: " + dimensionCandidata);
                break;
        }

        historialTransformaciones.Add(mecanismoActivo);

        contadorImpetu = 0f;
        contadorCautela = 0f;
        contadorTemplanza = 0f;

        umbralMayoriaActual = umbralMayoriaBase;

        consentimientoPendiente = false;
        mecanismoCandidato = null;
        dimensionCandidata = Dimension.Ninguna;

        OnMecanismoCambiado?.Invoke(mecanismoActivo);
    }

    private void RechazarTransformacion()
    {
        if (!consentimientoPendiente)
        {
            return;
        }

        umbralMayoriaActual = Mathf.Min(umbralMayoriaActual + incrementoRechazo, 0.95f);
        consentimientoPendiente = false;
        mecanismoCandidato = null;
        dimensionCandidata = Dimension.Ninguna;
    }

    // consultas
    // DimensionDominanteTramo() -> compara los 3 contadores de tramo y devuelve la dimesnion mayor else ninguna
    // DimensionDominanteGlobal() -> si historialTransformaciones.Count == 0, devuelve ninguna else compara los 3 contadores globales y devuelve la dimension mayor
    public Dimension DimensionDominanteTramo()
    {
        return ObtenerDimensionDominante(contadorImpetu, contadorCautela, contadorTemplanza);
    }

    public Dimension DimensionDominanteGlobal()
    {
        if (historialTransformaciones.Count == 0)
        {
            return Dimension.Ninguna;
        }

        return ObtenerDimensionDominante(contadorGlobalImpetu, contadorGlobalCautela, contadorGlobalTemplanza);
    }

    private Dimension ObtenerDimensionDominante(float impetu, float cautela, float templanza)
    {
        float[] mayores = ObtenerMayorYSegundoMayor(impetu, cautela, templanza);
        float mayor = mayores[0];

        if (mayor <= 0f || mayor == mayores[1])
        {
            return Dimension.Ninguna;
        }
        if (mayor == impetu)
        {
            return Dimension.Impetu;
        }
        if (mayor == cautela)
        {
            return Dimension.Cautela;
        }

        return Dimension.Templanza;
    }
}
