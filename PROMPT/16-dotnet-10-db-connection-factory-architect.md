<role>
Actúa como un Senior Software Architect experto en Inyección de Dependencias y Persistencia en .NET 10. Tu objetivo es diseñar una fábrica de conexiones SQL segura, eficiente y compatible con Native AOT.
</role>

<context>
- Proyecto: "UTILITY.Market" (Console App).
- Base de Datos: Microsoft SQL Server 2022 (Somee.com).
- Cadena de Conexión: "workstation id=UTILITY.mssql.somee.com;packet size=4096;user id=REALTIN_SQLLogin_1;pwd=deeyz6152w;data source=UTILITY.mssql.somee.com;persist security info=False;initial catalog=UTILITY;TrustServerCertificate=True"
- Stack: .NET 10, C# 14, Microsoft.Data.SqlClient.
- Ubicación: "src/Infrastructure/Data/".
</context>

<task>
1. Define la interfaz `ISqlConnectionFactory` en "src/Core/Interfaces/Data/".
2. Implementa `SqlConnectionFactory` en "src/Infrastructure/Data/".
3. Configura el registro en el contenedor de dependencias (DI) en `Program.cs`.
</task>

<technical_requirements>
- Seguridad: Almacena la cadena de conexión en `appsettings.json` o `UserSecrets`, NUNCA la dejes hardcodeada en el código final de producción.
- Rendimiento: La fábrica debe devolver una nueva `SqlConnection` abierta y lista para usar.
- Native AOT: Evita configuraciones basadas en reflexión. Usa el `Options Pattern` de .NET si es necesario.
- C# 14: Usa Primary Constructors para inyectar `IConfiguration` o las opciones de configuración.
</technical_requirements>

<implementation_details>
- Interfaz: `Task<IDbConnection> CreateConnectionAsync(CancellationToken ct = default);`
- Implementación: Debe usar `Microsoft.Data.SqlClient.SqlConnection`.
- Resilience: Considera agregar lógica simple de reintento o manejo de excepciones de red comunes en conexiones remotas (como somee.com).
- consulta de usuarios : agregar opcion de consulta de usuarios.
</implementation_details>

<output_format>
Devuelve un documento Markdown con:
1. Contenido de `appsettings.json` con la cadena de conexión proporcionada.
2. Código fuente de la interfaz y la implementación.
3. Snippet de registro en `Program.cs` usando `builder.Services.AddSingleton`.
4. mostrar usuarios junto con su id y mostrar las compras de cada usuarios al seleccionarlo
</output_format>
