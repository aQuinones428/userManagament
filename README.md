#  Sistema de Gestión de Usuarios

Este proyecto es una solución integral para la gestión de usuarios, desarrollada como parte de una prueba técnica. Cuenta con una arquitectura desacoplada utilizando **.NET 8** para el backend y **Angular** para el frontend.

---

##  Tecnologías Utilizadas

- **Backend:** .NET 8 (C#) con Entity Framework Core.
- **Frontend:** Angular (Material Design).
- **Base de Datos:** SQL Server Express 2022.
- **Mapeo:** AutoMapper.
- **Serialización:** System.Text.Json con manejo de referencias circulares.

---

##  Configuración del Backend

### Requisitos Previos
*   **SQL Server Express 2022** instalado y en ejecución.
*   **SDK de .NET 8** instalado.

### Pasos de Instalación

1.  **Base de Datos:** 
    *   Crea una base de datos llamada `PruebaTecnica`.
    *   Crea un login de SQL Server con usuario `PruebaTecnica` y contraseña `PruebaTecnica`.
    *   *Nota: Si usas credenciales distintas, ajústalas en `UserManagament-Api\Config\DatabaseContext.cs`.*

2.  **Esquema y Datos:** 
    *   Ejecuta el script `DML.sql` ubicado en la raíz del proyecto para crear las tablas e insertar los datos iniciales.

3.  **Ejecución:**
    ```bash
    cd UserManagament-Api
    dotnet run
    ```
    *El backend estará disponible en `http://localhost:5000` (o el puerto configurado).*

---

##  Configuración del Frontend

### Requisitos Previos
*   **Repositorio** https://github.com/aQuinones428/UserManagament-frontEnd.git
*   **Node.js** (LTS recomendado).
*   **Angular CLI** instalado globalmente (`npm install -g @angular/cli`).

### Pasos de Instalación

1.  **Instalar dependencias:**
    ```bash
    npm install
    ```

2.  **Ejecutar la aplicación:**
    ```bash
    ng serve
    ```
    *Abre tu navegador en `http://localhost:4200`.*

---

##  Estructura de Archivos Clave

- `DML.sql`: Contiene el **DDL** (estructura) y **DML** (datos) necesarios para la base de datos.
- `Query.sql`: Consultas específicas solicitadas en los requerimientos de la prueba.
- `DatabaseContext.cs`: Configuración de **Entity Framework**, incluyendo la conversión de Enums a String y relaciones Fluent API.
- `MappingProfile.cs`: Configuraciones de **AutoMapper** para evitar errores de `IDENTITY_INSERT`.

---

##  Solución de Problemas Comunes

### Error de CORS
Si el navegador bloquea las peticiones, asegúrate de que la política CORS en `Program.cs` coincida con la URL de tu frontend (`http://localhost:4200`).

### Error "ng no se reconoce"
Si al intentar ejecutar `ng serve` recibes un error de comando no encontrado:
1. Asegúrate de haber instalado el CLI: `npm install -g @angular/cli`.
2. Verifica que la ruta `%AppData%\npm` esté en las **Variables de Entorno** de tu sistema.

### Error de Referencia Circular (JSON)
El backend está configurado para ignorar ciclos de objetos mediante `ReferenceHandler.IgnoreCycles` en la configuración de controladores, permitiendo la navegación fluida entre Usuarios y Tareas.

---

## 📈 Consultas Técnicas
Las respuestas a las preguntas de análisis de datos y reportes se encuentran documentadas con comentarios detallados dentro del archivo `Query.sql`.
