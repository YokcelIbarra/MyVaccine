<div align="center">
  <p><strong>Instituto Tecnológico Metropolitano (ITM)</strong></p>
  <h1>My Vaccine</h1>
  <p><strong>Presentado por:</strong><br>
  Yokcel Alejandro Gaviria Ibarra</p>
  <p><strong>Profesor:</strong><br>
  Juan Esteban Angulo Uribe</p>
  <p><strong>Medellín, Colombia</strong></p>
  <p><strong>2026-2</strong></p>
</div>

---

# My Vaccine

API académica basada en el repositorio de Juan Esteban Angulo Uribe, rama
[`07_DOTNET_COMPLETE_CODE`](https://github.com/juaneangulou/dotnet-webapi-basic/tree/07_DOTNET_COMPLETE_CODE).
Esta entrega contiene una copia limpia, sin el historial Git heredado, y conserva **.NET 7**.

## Requisitos

- .NET SDK 7.0 o posterior con soporte para compilar `net7.0`.
- SQL Server 2022 local o Docker Desktop.
- `dotnet-ef` 7.0.12 para aplicar las migraciones existentes.

> .NET 7 está fuera de soporte. No se actualizó el framework para respetar la
> versión del curso. Si solo tiene un runtime posterior instalado, puede probar
> `DOTNET_ROLL_FORWARD=Major`; lo recomendado es instalar el runtime de .NET 7.

## Ejecución local en Windows (PowerShell)

Requisitos: Docker Desktop en ejecución y .NET SDK. El proyecto conserva
`net7.0`; .NET 7 está fuera de soporte. En esta máquina con SDK/runtime 10,
el iniciador usa `DOTNET_ROLL_FORWARD=Major` para ejecutar la aplicación sin
modificar su framework.

Desde PowerShell, ejecute el iniciador (también después de reiniciar Windows):

```powershell
Set-Location '<ruta-local>\MyVaccine'
powershell.exe -NoProfile -ExecutionPolicy Bypass -File .\start-myvaccine.ps1
```

El iniciador crea o reutiliza el contenedor `myvaccine-sql`, persiste los datos
en el volumen Docker `myvaccine-sql-data`, aplica las migraciones existentes
con `dotnet-ef` 7.0.12 e inicia la API en
<http://localhost:5133/swagger>. En el primer inicio genera contraseñas y
una clave JWT y las almacena cifradas con DPAPI para la cuenta Windows actual,
fuera del repositorio, en `%LOCALAPPDATA%\MyVaccine\local-secrets.xml`. No
suba ni comparta ese archivo. Los registros de la API también quedan fuera del
repositorio en `%LOCALAPPDATA%\MyVaccine`.

El inicio requiere que Docker Desktop esté activo y que los puertos 14330
(SQL Server) y 5133 (API) estén disponibles. No elimine el volumen
`myvaccine-sql-data` si quiere conservar los datos entre reinicios.

## API

Las rutas CRUD disponibles son `GET`, `GET /{id}`, `POST`, `PUT /{id}` y
`DELETE /{id}` en `/api/dependents`, `/api/familygroups`, `/api/allergies`,
`/api/vaccines`, `/api/vaccinecategories` y `/api/vaccinerecords`.
`/api/users` ofrece las mismas operaciones; sus altas crean también la cuenta
ASP.NET Core Identity y solo devuelve el perfil público (nunca contraseña,
hash ni identificador de Identity). No se permite borrar un usuario vinculado
a registros de vacunación.

El registro e inicio de sesión originales siguen disponibles en
`POST /api/auth/register` y `POST /api/auth/login`; el token también permite
probar `POST /api/auth/refresh-token` y `GET /api/auth/user-info`.
Los DTO validan campos y referencias: los dependientes y registros de vacunas
deben pertenecer al usuario indicado, y las categorías/vacunas y grupos
familiares mantienen sus relaciones.

La colección de demostración importable está en
[`MyVaccine.postman_collection.json`](./MyVaccineAppSln/MyVaccine.WebApi/MyVaccine.postman_collection.json).
Genera credenciales de prueba dinámicas al ejecutar el flujo; no contiene
credenciales reales ni claves privadas.

## Atribución y contribuciones

Código base: [juaneangulou/dotnet-webapi-basic](https://github.com/juaneangulou/dotnet-webapi-basic),
rama `07_DOTNET_COMPLETE_CODE`, de **Juan Esteban Angulo Uribe**.

El repositorio de origen no declara una licencia de redistribución. Solicite
autorización al docente antes de volver a publicar su código fuente.

Contribuciones de esta actividad: operaciones PUT/DELETE para dependientes;
CRUD de grupos familiares, alergias, vacunas, categorías, registros y perfiles
de usuario integrados con Identity; DTO, validadores, mapeos e inyección de
dependencias siguiendo el patrón existente; configuración de SQL Server/JWT
por variables de entorno; colección Postman e instrucciones locales.

## Entrega académica

Entrega de **Yokcel Alejandro Gaviria Ibarra** (GitHub: **YokcelIbarra**).
La actividad consiste en completar los CRUD del material de los tutoriales del
profesor **Juan Esteban Angulo Uribe** y entregar el resultado mediante un repositorio.

Este repositorio es **público**. La atribución no implica autorización
de redistribución pública. No se declara una licencia sobre el código ajeno.

La entrega inicia un historial nuevo: no incorpora commits del repositorio de
origen. Se excluyen credenciales, claves JWT, configuraciones privadas, archivos
temporales y resultados de compilación. Las migraciones, solución, proyecto,
código fuente, configuración sin secretos, iniciador y colección Postman se conservan.