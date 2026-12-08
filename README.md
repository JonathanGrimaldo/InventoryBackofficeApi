# 📦 Inventory Management API (.NET 10 + Azure)

API RESTful empresarial desarrollada en **.NET 10** para la gestión y control de inventario en tiempo real, basada en un subconjunto relacional optimizado de **AdventureWorks** y desplegada sobre una arquitectura cloud rentable y segura en **Microsoft Azure**.

---

## 🚀 Características Principales

* **Control de Stock e Integridad:** Gestión de entradas y salidas de inventario por producto y ubicación (`Location`), garantizando que las existencias nunca caigan en valores negativos (`Quantity >= 0`) tanto a nivel de lógica de negocio como de restricción relacional en base de datos.
* **Trazabilidad Automática:** Registro y actualización de `ModifiedDate` en cada operación de ajuste de inventario.
* **Modelo Relacional Enfocado:** Esquema limpio de 7 tablas esenciales del dominio `Production` de AdventureWorks, eliminando dependencias innecesarias de ventas, compras o recursos humanos.
* **Seguridad y Gobernanza Cloud:**
  * Gestión de secretos mediante variables de entorno en **Azure App Service** (cero credenciales expuestas en el código fuente).
  * Restricción de acceso perimetral mediante reglas de Firewall en **Azure SQL** y *Access Restrictions* por IP pública en **Azure App Service**.
* **Arquitectura Cost-Efficient:** Desplegada utilizando **Azure SQL Database Serverless (Free Tier)** con auto-pausa para optimizar el consumo de recursos.

---

## 🛠️ Stack Tecnológico

* **Backend:** .NET 10 (ASP.NET Core Web API)
* **Acceso a Datos:** Entity Framework Core / SQL Server
* **Base de Datos:** Azure SQL Database (Modelo relacional basado en AdventureWorks22)
* **Cloud & Infraestructura:** Microsoft Azure (App Service + Azure SQL Server)
* **Documentación / Pruebas:** OpenAPI / Swagger

---

## 🗄️ Modelo de Datos (Esquema `Production`)

La base de datos conserva únicamente las **7 tablas** necesarias para el dominio de inventario y clasificación de productos:

| Tabla | Descripción |
| :--- | :--- |
| `Production.ProductInventory` | Entidad central que almacena `Quantity`, `Shelf`, `Bin` y `ModifiedDate` por producto y ubicación. |
| `Production.Location` | Catálogo de almacenes, zonas y ubicaciones físicas de inventario. |
| `Production.Product` | Información maestra de los productos inventariables. |
| `Production.ProductModel` | Modelos asociados a cada producto. |
| `Production.ProductSubcategory` | Subcategorías de clasificación de productos. |
| `Production.ProductCategory` | Categorías principales del catálogo. |
| `Production.UnitMeasure` | Unidades de medida y peso estandarizadas. |

---

## 🏗️ Arquitectura del Proyecto

```text
├── sln/
│   ├── Inventory.API/            # Controladores, Middlewares, Configuración y Swagger
│   ├── Inventory.Application/    # Lógica de negocio, DTOs, Validaciones y Servicios (ej. AdjustQuantityAsync)
│   ├── Inventory.Models/         # Entidades, Interfaces y Reglas del dominio
│   └── Inventory.Infrastructure/ # DbContext y Configuraciones de EF Core
```
---

## ⚙️ Configuración Local

### Prerrequisitos
* [.NET 10 SDK](https://dotnet.microsoft.com/download)
* Acceso a la base de datos en **Azure SQL Database** (con tu IP pública habilitada en el firewall) o a una instancia local de SQL Server con el esquema configurado
* Visual Studio 2022+ o VS Code
---

### 📫 Let’s Connect!

- **LinkedIn:** [linkedin.com/in/heyimjonathan](https://www.linkedin.com/in/heyimjonathan/)
- **Location:** Coahuila, México
