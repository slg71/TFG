using UnityEngine;

public enum TipoHabilidad
{
    Ninguna,
    Ataque,
    DashSilencioso,
    Lucidez
}
public enum ModificadorMundo
{
    Ninguna,
    MasEnemigos,
    Atajos,
    Ralentizar
}

public enum Dimension
{
    Ninguna,
    Impetu,
    Cautela,
    Templanza
}

[CreateAssetMenu(fileName = "New Mecanismo Defensa", menuName = "Mecanismo Defensa")]
public class MecanismoDefensaSO : ScriptableObject
{
    [Header("Identificación")]
    [SerializeField] private Dimension dimension;
    [SerializeField] private string nombreMecanismoDefensa;
    [SerializeField] private string tituloPrompt;
    [SerializeField][TextArea] private string textoPrompt;

    [Header("Jugabilidad")]
    [Range(0.5f, 2.0f)]
    [SerializeField] private float multVelocidad;
    // radio de deteccion del mecanismo de defensa
    [Min(0.0f)]
    [SerializeField] private float radioDeteccion;
    // habililidad
    [SerializeField] private TipoHabilidad tipoHabilidad;
    // cooldown de la habilidad
    [Min(0.0f)]
    [SerializeField] private float cooldownHabilidad;

    [SerializeField] private ModificadorMundo modificadorMundo;
    
    [Header("UI")]
    // color de la víñeta UI
    [SerializeField] private Color colorUI = Color.white;
    // opacidad
    [Range(0.0f, 1.0f)]
    [SerializeField] private float opacidadUI;
    // vibracion UI
    [SerializeField] private bool vibracionUI;



    // métodos públicos para acceder a los campos privados
    public string getNombreMecanismoDefensa => nombreMecanismoDefensa;
    public string getTituloPrompt => tituloPrompt;
    public string getTextoPrompt => textoPrompt;
    public float getMultVelocidad => multVelocidad;
    public float getRadioDeteccion => radioDeteccion;
    public TipoHabilidad getTipoHabilidad => tipoHabilidad;
    public float getCooldownHabilidad => cooldownHabilidad;
    public Color getColorUI => colorUI;
    public float getOpacidadUI => opacidadUI;
    public bool getVibracionUI => vibracionUI;
    public ModificadorMundo getModificadorMundo => modificadorMundo;
    public Dimension getDimension => dimension;
}
