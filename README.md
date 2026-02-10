# 📈 Plataforma de Seguimiento de Hábitos y Análisis Personal

> Una aplicación Fullstack diseñada para registrar, analizar y mejorar el comportamiento diario mediante el seguimiento de hábitos y estados de ánimo.

![Estado del Proyecto](https://img.shields.io/badge/Estado-Terminado-green)
![Angular](https://img.shields.io/badge/Frontend-Angular-red)
![.NET Core](https://img.shields.io/badge/Backend-.NET%20Core-purple)
![SQL Server](https://img.shields.io/badge/Database-SQL%20Server-blue)

## 📋 Descripción

Este proyecto nace de la necesidad de contar con una herramienta que vaya más allá de un simple "To-Do List". El sistema permite a los usuarios gestionar sus hábitos, registrar su cumplimiento diario y asociar su estado emocional para detectar patrones de comportamiento a lo largo del tiempo.

El foco principal del desarrollo fue implementar una **Arquitectura Limpia (Clean Architecture)**, asegurando la escalabilidad, el mantenimiento y la separación de responsabilidades.

## 🚀 Características Principales

* **🔐 Seguridad Robusta:** Sistema de autenticación y autorización mediante **JWT** (JSON Web Tokens).
* **📅 Gestión de Hábitos:** Creación, edición y configuración de frecuencias y objetivos semanales.
* **📝 Registro Diario Inteligente:** Validación de fechas, prevención de duplicados y asociación de estados de ánimo (escala 1-5).
* **📊 Métricas y Rachas:** Visualización del progreso semanal/mensual y cálculo de rachas (streaks).
* **🧠 Lógica de Negocio Pura:** Toda la lógica reside en la capa de Aplicación/Dominio, manteniendo los controladores de la API ligeros.

## 🛠️ Tecnologías y Arquitectura

### Backend (.NET Core 8)
El backend sigue los principios de **Clean Architecture**, dividido en capas:
* **Domain:** Entidades y lógica central del negocio.
* **Application:** Casos de uso, DTOs, interfaces y servicios.
* **Infrastructure:** Implementación de repositorios, Entity Framework Core y acceso a datos.
* **API:** Controladores RESTful y configuración de inyección de dependencias.

### Frontend (Angular)
* **Angular Material:** Para una interfaz limpia y consistente.
* **Lazy Loading:** Carga diferida de módulos para optimizar el rendimiento.
* **Guards & Interceptors:** Manejo de seguridad en rutas y adjunto automático de Tokens.
* **RxJS:** Manejo de estado y servicios mediante Observables.

### Base de Datos (SQL Server)
* Diseño relacional normalizado.
* **Stored Procedures:** Implementación de lógica compleja en base de datos para optimización.

---

## 💡 Decisión Técnica Destacada: Cálculo de Rachas

Para el cálculo de las "Rachas" (días consecutivos cumpliendo un hábito), decidí ir más allá de LINQ y utilizar un **Procedimiento Almacenado (Stored Procedure)** en SQL Server.

**¿Por qué?**
Calcular rachas implica agrupar fechas consecutivas (problema de "Gaps and Islands"). Hacerlo en memoria con C# podía ser ineficiente con grandes volúmenes de datos. Implementé el SP `sp_CalcularRachas` utilizando **CTEs (Common Table Expressions)** y funciones de ventana (`ROW_NUMBER`) para realizar este cálculo directamente en el motor de base de datos, obteniendo un rendimiento superior.
```sql
-- Fragmento de la lógica utilizada para agrupar fechas consecutivas
DATEADD(DAY, -ROW_NUMBER() OVER (ORDER BY Fecha), Fecha) AS GrupoFecha
```

## 🔧 Configuración e Instalación

Sigue estos pasos para correr el proyecto en local:

### 1. Clonar el repositorio
```bash
git clone https://github.com/jesustorrado01/HabitosPersonales.git
cd HabitosPersonales
```

### 2. Base de Datos
- Abre SQL Server Management Studio (SSMS).
- Ejecuta el script ubicado en la carpeta `/BaseDeDatos/Script_Inicial_Habitos.sql`.
- Esto creará la DB HabitoUsuarioDB, las tablas y el procedimiento almacenado.

### 3. Backend (.NET)
- Navega a la carpeta del backend.
- Abre el archivo `appsettings.json` y configura tu cadena de conexión si es necesario (o crea un `appsettings.Development.json` con tus credenciales locales).
- Ejecuta el proyecto:
```bash
dotnet run
```

### 4. Frontend (Angular)
- Navega a la carpeta `habitosCliente`.
- Instala las dependencias:
```bash
npm install
```

- Inicia el servidor de desarrollo:
```bash
ng serve
```

- Abre tu navegador en `http://localhost:4200`.

## 👤 Autor

**Jesús Berrio**

Desarrollador Junior Fullstack .NET + Angular.

## 📸 Capturas de Pantalla

### Inicio de Sesión (Login)
Aquí el usuario podra iniciar sesión. 
![Vista del Login](./assets/login.PNG)

### Registro de Usuario (Registro)
Aquí el usuario podra registrar una cuenta nueva. 
![Vista del Registro Usuario](./assets/registro.PNG)

### Panel Principal (Dashboard)
Aquí el usuario puede ver sus rachas y el resumen semanal.
![Vista del Dashboard](./assets/dashboard.PNG)

### Registro Diario (Registro Diario)
Interfaz limpia para marcar el cumplimiento diario.
![Registro Diario](./assets/registro-diario.PNG)

### Tabla de Habitos (Tabla Habitos)
Interfaz para crear, editar o eliminar habitos creados.
![Tabla Habitos](./assets/tabla-habitos.PNG)

### Tabla Frecuencias (Tabla Frecuencias)
Interfaz para crear, editar o eliminar frecuencias creadas.
![Tabla Frecuencias](./assets/tabla-frecuencias.PNG)

### Panel Principal (Reportes)
Interfaz para los reportes del usuario.
![Vista de Reportes](./assets/reportes.PNG)
