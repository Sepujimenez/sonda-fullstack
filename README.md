# SondaPM — Sistema de Gestión de Proyectos

Sistema fullstack enterprise desarrollado con C# .NET 8, SQL Server y React.

## 🛠️ Stack tecnológico

**Backend**
- C# .NET 8 — API REST
- Entity Framework Core — ORM
- SQL Server — Base de datos
- JWT — Autenticación
- Swagger — Documentación

**Frontend**
- React + Vite
- Tailwind CSS
- Zustand — Estado global
- Axios — Consumo de API

## 🗄️ Base de datos

8 tablas relacionales con:
- Stored Procedures
- Triggers de auditoría
- Índices de performance

## ✅ Funcionalidades

- Autenticación JWT
- Gestión de proyectos y sprints
- Gestión de tareas con prioridades
- Dashboard con estadísticas en tiempo real
- Sistema de notificaciones
- Log de auditoría automático

## 🚀 Cómo correr el proyecto

**Backend**
```bash
cd SondaPM.API
dotnet run
```

**Frontend**
```bash
cd sondapm-frontend
npm install
npm run dev
```

## 📡 API

Documentación disponible en `http://localhost:5183/swagger`