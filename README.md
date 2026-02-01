# Arquitectura del sistema

---

## Capa de Dominio (Domain)
**Resumen:** Entidades y reglas de negocio.
Esta es la capa más interna de la arquitectura. Contiene el corazón del negocio y es totalmente independiente de cualquier otra capa o framework.

### Contenido:
- **Common/**: Clases y constantes compartidas en todo el dominio, como la clase base para entidades.

- **Entities/**: Define los modelos de datos que representan el negocio (Professional, City, Trade). Heredan de `BaseEntity`.

- **Interfaces/**: Define los contratos de los repositorios (`IProfessionalRepository`). Esta capa dice *qué* se necesita, pero no *cómo* se hace.

---

## Capa de Aplicación (Application)
**Resumen:** Servicios, DTOs y lógica.
Esta capa orquesta la lógica de negocio. Actúa como mediadora entre la WebAPI y el Dominio.

### Contenido:
- **Services/**: Implementación de la lógica de negocio (`ProfessionalService`). Aquí se procesan las reglas antes de llegar al repositorio.

- **Interfaces/**: Contratos de los servicios para permitir la Inyección de Dependencias.

- **DTOs/**: (Data Transfer Objects) Clases diseñadas para enviar y recibir datos desde/hacia el exterior, evitando exponer las entidades reales.

- **Wrappers/**: Clases genéricas como `Response<T>` para estandarizar todas las respuestas del API.

> Solo depende de la capa de **Domain**.

---

## Capa de Infraestructura (Infrastructure)
**Resumen:** EF Core, SQL Server y Repositorios.
Aquí se encuentra la implementación técnica de las interfaces definidas en el Dominio. Se encarga de la persistencia y servicios externos.

### Contenido:
- **Contexts/**: El `OficiosContext` donde se configura Entity Framework Core y el mapeo de tablas (Fluent API).

- **Repositories/**: Implementación real de los repositorios (`ProfessionalRepository`) usando SQL Server.

- **Migrations/**: Historial de cambios y versiones de la base de datos.

> Solo depende de la capa de **Domain**.

---

## Capa WebAPI
**Resumen:** Endpoints REST y Middleware Global.
Es el punto de entrada de la aplicación. Expone los servicios mediante endpoints REST para que sean consumidos por un Frontend o apps móviles.

### Contenido:
- **Controllers/**: Clases que manejan las peticiones HTTP y llaman a los servicios de Aplicación.

- **Middlewares/**: Componentes globales como el `ErrorHandlerMiddleware` para capturar excepciones de forma centralizada.

- **Program.cs**: Configuración principal, Inyección de Dependencias y el pipeline del servidor.

> Solo depende de las capas de **Application** e **Infrastructure**.