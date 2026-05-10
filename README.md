# VenueAutomationAPI

Esta es mi solución para la prueba técnica de automatización y gestión de lugares/eventos (Venues en inglés). Está desarrollada en .NET 10.

## Configuración e Instalación

Para ejecutar este proyecto, es necesario agregar una clave de la API de Gemini (Google), ya que por seguridad no está subida al repositorio.

1. Abrir el archivo 'appsettings.json'.
2. En la sección 'Gemini', colocar tu clave en el campo 'ApiKey'.
3. Compilar el proyecto y correr las migraciones para inicializar la base de datos local en SQL Server.

## Nota sobre la Automatización (Background Service)

El proyecto incluye la automatización solicitada mediante la clase 'VenueSyncBackgroundService'. Sin embargo, para esta entrega dejé el servicio comentado en el archivo 'Program.cs'. 
Tomé esta decisión a propósito para proteger la cuota de consultas gratuitas de la API de Gemini. Si el evaluador levanta el proyecto y queda corriendo en segundo plano, la API Key se agotaría rápidamente por el límite de consultas. Para probar el ciclo automático, simplemente hay que descomentar la línea correspondiente en 'Program.cs'.
También se ha creado un endpoint de tipo POST, en caso de que se quiera disparar el proceso de ingesta y detección de duplicados de forma manual en cualquier momento desde Swagger. 'dadas'


## Criterio Técnico (Respuestas)

**¿Cómo evitás duplicados?**
El sistema utiliza un servicio especializado ('AiVenueDuplicateDetector') que procesa cada lugar obtenido de la fuente. Mediante un prompt estructurado, se le envía a la IA el nombre y la ubicación del nuevo lugar junto a los ya existentes. La IA analiza si representan el mismo sitio, permitiendo detectar duplicados incluso cuando hay variaciones en la escritura o el orden de las palabras (ej: "Irlanda Bar" vs "Bar Irlanda").

**¿Cómo escalarías este sistema?**
Para que el sistema soporte mucha más carga, lo primero que haría es que el proceso de guardado no sea "en el momento", sino que use una cola de tareas (como RabbitMQ). Así, la API recibe el bar, lo mete en una fila y sigue funcionando, mientras un proceso por detrás se encarga de hablar con la IA sin trabar todo. Además, para no gastar de más la API de Gemini, no compararía cada bar nuevo contra todos los que ya existen; primero haría un filtro rápido por zona o ciudad en la base de datos y solo le preguntaría a la IA por los que realmente tengan nombres parecidos.

**¿Qué problemas puede tener este flujo?**
El principal límite es que la API de Gemini tiene un tope de consultas por minuto. Si de golpe queremos procesar cientos de lugares, la IA nos va a bloquear por exceso de uso. Para mitigar esto por ahora, le puse una pausa de unos segundos entre cada consulta (Task.Delay), pero a futuro habría que programar algo para que el sistema intente de nuevo automáticamente si falla. Otro problema es que la IA no es infalible y podría generar un falso positivo si dos negocios diferentes tienen nombres demasiado parecidos en ubicaciones vagas.

**¿Cómo mejorarías la calidad de los datos?**
Integraría la API de Google Maps al momento de guardar para estandarizar todas las direcciones a coordenadas exactas y un mismo formato de calle. También sumaría un paso de procesamiento humano: si la IA está por debajo de cierto porcentaje de seguridad de que es un duplicado, el registro quedaría en estado "pendiente de revisión" para que un administrador lo apruebe manualmente.
