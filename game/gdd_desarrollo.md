# GDD Técnico y Narrativo - Prototipo TFG

> **Propósito del documento:** Guía técnica y narrativa de trabajo para programación en Unity.  
> **Enfoque:** Jugador como único protagonista silencioso; el entorno, las mecánicas y la UI reaccionan a sus decisiones sin imponer pensamientos internos.

---

## 1. BIBLIA NARRATIVA Y FLUJO DE ESCENAS

### 1.1. Reglas de Narrativa
- **Silencio absoluto del avatar:** El jugador no tiene ni una sola línea de diálogo ni monólogo interno en todo el juego.
<!-- Link básicamente -->
- **Voz externa en segunda persona:** Solo las entidades externas (la sombra, las manos de oscuridad, el susurro del consentimiento) se dirigen a «ti» en segunda persona.
- **Respuesta exclusivamente jugable:** El jugador responde únicamente a través de sus acciones físicas (moverse, empujar, esconderse, detenerse a mirar, aceptar o rechazar mutaciones).
- **Regla de la metáfora y no-juicio:** En los Mundos 1 y 2 no se menciona el instituto ni la identidad de género; ninguna ruta es «buena» o «mala», todas son respuestas válidas de supervivencia.

### 1.2. Ficha de Progresión por Niveles
Al arrancar el ejecutable se muestra un **menú de inicio** minimalista con tres opciones: **Comenzar**, **Opciones** (volumen general y sensibilidad de ratón) y **Salir**. Al pulsar *Comenzar*, carga directamente la secuencia de prólogo.

#### 0. Intro / Prólogo *(Opcional)*
- **Disparador de inicio (`OnSceneLoad`):** Carga en un aula vacía con iluminación de alarma roja y sonido ambiental tenso *(reutiliza geometría base del Mundo 3)*.
- **Objetivo jugable:** Mirar hacia la ventana (donde se ve el apocalipsis estallar), salir al pasillo (hordas de zombis y personas huyendo) y correr hacia la puerta de las escaleras de emergencia.
- **Evento clave / Manifestación:** Una silueta junto a la ventana desaparece al mirarla; al salir al pasillo, un zombi te muerde el brazo; al tocar la puerta de la azotea, una mano de sombra cubre la tuya.
- **Condición de salida (*Trigger* final):** Destello rojo a pantalla completa sin texto y transición directa al Mundo 1.

#### 1. Mundo 1: *Calles de Cuarentena*
- **Disparador de inicio (`OnSceneLoad`):** Spawn en callejón oscuro con niebla densa y linterna tenue activa.
- **Objetivo jugable:** Cruzar dos sectores de barricadas y hordas de siluetas hasta alcanzar una puerta de un centro de salud cerrada.
- **Pistas ambientales (Metáfora):** Restos de carteles escolares rotos y mobiliario cotidiano mezclado entre los escombros de hormigón.
- **Evento clave / Manifestación:** **La Sala Amarilla y las Manos de Oscuridad.**
  - *Desarrollo:* Al cruzar la puerta, entras en una sala cerrada con una única luz amarilla sobre un pupitre. Unas manos gigantes de oscuridad salen de las paredes y proyectan preguntas sobre la mesa (*«¿Por qué huyes?»*, *«¿Por qué golpeas?»*).
  - *Resolución:* Se abre una salida u otra según el patrón dominante registrado en el nivel (forzar el paso, rodear en sombra o esperar quieto).
- **Condición de salida (*Trigger* final):** Cruzar el umbral de salida → se dispara la **1.ª evaluación del *Director de Alucinación*** y el 1.er *Consentimiento Explícito*.

#### 2. Mundo 2: *Laberinto Fracturado*
- **Disparador de inicio (`OnSceneLoad`):** Carga del laberinto con luz violeta/verde y aplicación del primer `MecanismoDefensaSO` (si fue aceptado).
- **Objetivo jugable:** Orientarse por pasillos flotantes e inestables, resolver 2 puzles visuales y encontrar la salida.
- **Pistas ambientales (Metáfora):** Taquillas suspendidas, puertas con símbolos y ecos lejanos de pasos de alguien que se aleja sin esperar.
- **Evento clave / Manifestación:** **El Reflejo Mutado sin Ojos** *(bloquea e imita el paso)*.
  - *Desarrollo:* Un *billboard* con tu propia silueta pero sin ojos bloquea los cruces principales e imita tus desplazamientos laterales.
  - *Resolución:* Al superar el encuentro aplicando tu estilo de juego (embestida, sigilo o calma), los ojos aparecen en el reflejo y el paso queda libre.
- **Condición de salida (*Trigger* final):** Abrir la puerta final → se dispara la **2.ª evaluación del *Director de Alucinación*** y el 2.º *Consentimiento Explícito*.

#### 3. Mundo 3: *Instituto y Azotea*
- **Disparador de inicio (`OnSceneLoad`):** Transición brusca a un pasillo recto de instituto iluminado por fluorescentes fríos que parpadean.
- **Objetivo jugable:** Atravesar el pasillo repleto de siluetas hasta abrir la puerta final de la azotea.
- **Pistas ambientales (Metáfora):** Al acercarte, los *billboards* de infectados parpadean y revelan ser siluetas de estudiantes mirándote en silencio.
- **Evento clave / Manifestación:** **Clímax en Azotea** *(silencio sin enemigos)*.
  - *Escenario:* Espacio abierto con cielo despejado en tono púrpura/cálido, viento ambiental, una **cometa estática** en el cielo y una superficie reflectante en la puerta. Sin enemigos ni diálogos.
  - *Registro final:* El juego observa tu recorrido libre hasta la barandilla (si cruzas rápido, pegado al borde o despacio).
- **Condición de salida (*Trigger* final):** Al llegar al borde se muestra la frase espejo de tus acciones y la pantalla funde a negro sin cinemática.

### 1.3. Diseño Detallado de Puzles (Mundo 2: *Laberinto Fracturado*)
Lógica de los puzles en primera persona:

- **Puzle 1: Bloqueo adaptativo de tres vías** *(Puerta sellada frente a cruce)*
  - **Mecánica de interacción:** Una puerta bloqueada por cadenas y símbolos frente a un cruce principal. Puede superarse mediante tres enfoques distintos: rompiendo el sello a golpes (*Ímpetu*), colándose por un hueco lateral en penumbra con la linterna apagada (*Cautela*) o permaneciendo quieto frente a ella hasta que los símbolos se iluminen en secuencia (*Templanza*).
  - **Condición de resolución:** Superar el bloqueo por cualquiera de las tres vías (el *Director de Alucinación* registra automáticamente qué método se ha empleado para sumar peso a esa dimensión).
  - **Efecto en iluminación/niebla al resolver:** Se disipa la niebla de la sala (`RenderSettings.fogDensity`) y la luz ambiental cambia gradualmente al tono cromático correspondiente a la dimensión utilizada.

- **Puzle 2: El puente del reflejo inverso** *(Encuentro con el Reflejo Mutado sin Ojos)*
  - **Mecánica de interacción:** El *Reflejo sin Ojos* (*billboard* con la silueta del jugador) bloquea un pasillo estrecho copiando en espejo tu desplazamiento lateral (`X`) para impedir el paso.
  - **Condición de resolución:** Superar el bloqueo aplicando tu mecánica o actitud: desplazarlo con *Embestida* (*Ímpetu*), cruzar cuando apagas la linterna en la oscuridad (*Cautela*) o detenerte por completo durante `3 segundos` hasta que deje de imitarte, recupere los ojos y se aparte (*Templanza*).

### 1.4. Banco de Textos en Pantalla (*String Keys*)
Claves de texto para cargar desde los `ScriptableObjects` o archivo JSON sin escribir frases fijas dentro de los scripts C#:

#### Prompts de Consentimiento Explícito
- `CONSENT_IMPETU_TITLE`: **Rabia Defensiva**
- `CONSENT_IMPETU_DESC`: *«Si empujas con fuerza, nadie podrá cerrarte el paso. ¿Quieres esta fuerza?»*
- `CONSENT_CAUTELA_TITLE`: **Desplazamiento Velado**
- `CONSENT_CAUTELA_DESC`: *«Si te fundes con la sombra, dejarán de mirarte. ¿Quieres desaparecer de su vista?»*
- `CONSENT_TEMPLANZA_TITLE`: **Foco Introspectivo**
- `CONSENT_TEMPLANZA_DESC`: *«Si detienes el paso, el ruido dejará de alcanzarte. ¿Quieres mirar con claridad?»*

#### Textos del Desenlace Abierto (Azotea - Mundo 3)
- `ENDING_IMPETU`: *No había monstruos. Te abriste paso empujando a todos en el pasillo.*
- `ENDING_CAUTELA`: *No había monstruos. Cruzaste todo el pasillo ocultándote de sus miradas.*
- `ENDING_TEMPLANZA`: *No había monstruos. Caminaste hasta aquí sin dejarte arrastrar por el ruido.*
- `ENDING_RECHAZADO`: *No había monstruos. Llegaste hasta aquí sin ceder ni cambiar nada.*

---

## 2. DISEÑO DE MECÁNICAS Y ESPECIFICACIÓN TÉCNICA

### 2.1. *Core Loop* y Controles Base (Estado Inicial)
Configuración de partida antes de aceptar cualquier *Mecanismo de Defensa*:

- **Movimiento:** `WASD` (Velocidad base: `5.0f` m/s) + Ratón (Cámara 1.ª persona).
- **Acción Primaria (`Click Izq`):** Empujón corto / golpe débil (permite romper barricadas frágiles y sumar *Ímpetu* incluso sin habilidad activa).
- **Interacción (`E`):** Activar puertas, mecanismos y objetos de puzle.
- **Linterna (`F` / `Click Der`):** Encender o apagar la luz frontal tenue (apagarla reduce visibilidad pero permite avanzar en sigilo).
- **Agacharse (`Shift`):** Reduce la velocidad a `2.5f` m/s y disminuye el radio de detección de los enemigos.
- **Habilidad Activa (`Q`):** Desbloqueada solo al aceptar un `MecanismoDefensaSO` (`Embestida`, `DashSilencioso` o `CorazaMental`).
- **Pausa (`Esc`):** Congela el juego (`Time.timeScale = 0`) y muestra el espejo visual de estado.

### 2.2. Telemetría y Fórmulas del *Director de Alucinación*
Variables continuas: Vector de Afrontamiento $V = [I, C, T] \in [0.0, 1.0]$ y `nivelAlucinacion` $\in [0, 100]$.

- **Confrontación / Impacto**
  - *Detección en C#:* Colisión frontal con horda o rotura de barricada.
  - *Suma al vector:* `+0.15f` **Ímpetu**
  - *Impacto en `nivelAlucinacion`:* `+5`

- **Carrera hacia el peligro**
  - *Detección en C#:* Velocidad `> 4.5f` mirando hacia enemigo a `< 6.0f` m.
  - *Suma al vector:* `+0.05f / seg` **Ímpetu**
  - *Impacto en `nivelAlucinacion`:* `+2`

- **Permanencia en sombra**
  - *Detección en C#:* `OnTriggerStay` en zona oscura o linterna apagada.
  - *Suma al vector:* `+0.05f / seg` **Cautela**
  - *Impacto en `nivelAlucinacion`:* `-1`

- **Evasión limpia**
  - *Detección en C#:* Salir del radio de alerta sin ser detectado.
  - *Suma al vector:* `+0.20f` **Cautela**
  - *Impacto en `nivelAlucinacion`:* `-3`

- **Observación / Pausa activa**
  - *Detección en C#:* Detenerse `> 2.5f` seg mirando pista o enemigo sin chocar.
  - *Suma al vector:* `+0.05f / seg` **Templanza**
  - *Impacto en `nivelAlucinacion`:* `-2`

- **Resolución limpia de puzle**
  - *Detección en C#:* Completar puzle sin fallos de secuencia.
  - *Suma al vector:* `+0.25f` **Templanza**
  - *Impacto en `nivelAlucinacion`:* `-5`

#### Reglas de Disparo del Consentimiento Explícito
- **Condición de disparo del Consentimiento:**
  - $\text{Eje}_{\max} \ge 0.45\text{f}$ **Y** $(\text{Eje}_{\max} - \text{Eje}_{\text{segundo}}) \ge 0.15\text{f}$
- **Si el jugador pulsa RECHAZAR:**
  - Se conserva el `MecanismoDefensaSO` activo actualmente.
  - El umbral mínimo sube en `+0.15f` para evitar repeticiones inmediatas.

### 2.3. Arquitectura de `ScriptableObjects` (`MecanismoDefensaSO.cs`)
Parámetros para crear los 4 *assets* en `Assets/ScriptableObjects/`:

#### Asset 1: `SO_Base` *(Estado inicial)*
- `string idMecanismo` = `"BASE"`
- `string tituloPrompt` = `""`
- `string textoPrompt` = `""`
- `float multVelocidad` = `1.0f`
- `float radioDeteccion` = `8.0f`
- `TipoHabilidad habilidad` = `Ninguna`
- `float cooldownHabilidad` = `0f`
- `Color colorViñetaUI` = `#1A202C`
- `float opacidadViñetaUI` = `0.40f`
- `bool vibracionUI` = `false`
- `ModificadorMundo nivel` = `Normal`

#### Asset 2: `SO_RabiaDefensiva` *(Dimensión: Ímpetu)*
- `string idMecanismo` = `"IMPETU_01"`
- `string tituloPrompt` = `CONSENT_IMPETU_TITLE`
- `string textoPrompt` = `CONSENT_IMPETU_DESC`
- `float multVelocidad` = `1.25f`
- `float radioDeteccion` = `12.0f`
- `TipoHabilidad habilidad` = `Embestida`
- `float cooldownHabilidad` = `3.0f`
- `Color colorViñetaUI` = `#9B2C2C` *(Rojo oscuro)*
- `float opacidadViñetaUI` = `0.85f`
- `bool vibracionUI` = `true`
- `ModificadorMundo nivel` = `Más enemigos / muros rompibles`

#### Asset 3: `SO_DesplazamientoVelado` *(Dimensión: Cautela)*
- `string idMecanismo` = `"CAUTELA_01"`
- `string tituloPrompt` = `CONSENT_CAUTELA_TITLE`
- `string textoPrompt` = `CONSENT_CAUTELA_DESC`
- `float multVelocidad` = `1.10f`
- `float radioDeteccion` = `4.0f`
- `TipoHabilidad habilidad` = `DashSilencioso`
- `float cooldownHabilidad` = `2.5f`
- `Color colorViñetaUI` = `#2B6CB0` *(Azul frío)*
- `float opacidadViñetaUI` = `0.15f`
- `bool vibracionUI` = `false`
- `ModificadorMundo nivel` = `Abre atajos laterales`

#### Asset 4: `SO_FocoIntrospectivo` *(Dimensión: Templanza)*
- `string idMecanismo` = `"TEMPLANZA_01"`
- `string tituloPrompt` = `CONSENT_TEMPLANZA_TITLE`
- `string textoPrompt` = `CONSENT_TEMPLANZA_DESC`
- `float multVelocidad` = `0.95f`
- `float radioDeteccion` = `7.0f`
- `TipoHabilidad habilidad` = `CorazaMental`
- `float cooldownHabilidad` = `4.0f`
- `Color colorViñetaUI` = `#D69E2E` *(Ámbar claro)*
- `float opacidadViñetaUI` = `0.45f`
- `bool vibracionUI` = `false`
- `ModificadorMundo nivel` = `Reduce velocidad trampas/hordas`

### 2.4. Máquina de Estados de Entidades (*Billboards* 2D)
Lógica base para el script `EnemyBillboardAI.cs`:

1. **`Estado_Reposo (Idle)`:** El *billboard* orienta su plano hacia la cámara (`Billboard2D.cs`). Pasa a *Acecho* si `distancia < radioDeteccion`.
2. **`Estado_Acecho (Stalk)`:** Se desplaza hacia el jugador a velocidad `3.2f` m/s (o mantiene bloqueo en pasillo).
3. **`Estado_ImpactoJugador (Drain)`:** Al colisionar con el jugador, incrementa `nivelAlucinacion` en `+10` y aplica distorsión temporal de `1.5f` seg.
4. **`Estado_ReaccionMecanismo (Stunned / Ignored)`:**
   - *Ante `Embestida` (Ímpetu):* Retrocede por impulso físico y queda aturdido `2.0f` seg.
   - *Ante `DashSilencioso` (Cautela):* Pierde la línea de visión y regresa a `Estado_Reposo`.
   - *Ante `CorazaMental` (Templanza):* El incremento sobre `nivelAlucinacion` al tocar al jugador se reduce al 50 %.

---

## 3. CHECKLIST DE IMPLEMENTACIÓN EN UNITY

- [ ] **Paso 1:** Crear carpeta `Assets/_Scripts/Data` e implementar `MecanismoDefensaSO.cs`.
- [ ] **Paso 2:** Generar los 4 *assets* (`SO_Base`, `SO_RabiaDefensiva`, `SO_DesplazamientoVelado`, `SO_FocoIntrospectivo`).
- [ ] **Paso 3:** Programar `DirectorAlucinacion.cs` (*Singleton* con `DontDestroyOnLoad`) y sus métodos de telemetría.
- [ ] **Paso 4:** Montar el `Canvas` único con barra de alucinación, viñeta dinámica y panel de Consentimiento Explícito (`Time.timeScale = 0`).
- [ ] **Paso 5:** Implementar `EnemyBillboardAI.cs` y probar interacciones con los 3 mecanismos en la escena *Greybox*.