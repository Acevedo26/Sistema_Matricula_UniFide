# Sistema de Matrícula Universitaria
## Historias de Usuario

---

## Módulo: Autenticación y Gestión de Usuarios

### HU-001 Registro de Estudiante
**Como** estudiante nuevo  
**Quiero** registrarme en el sistema proporcionando mis datos personales y seleccionando una carrera  
**Para** poder acceder a las funcionalidades de matrícula.

### Funcionalidades:
- Registro de nuevos estudiantes.
- Validación de correo único.
- Validación de contraseña segura.
- Selección de carrera activa.
- Confirmación por correo.
- Inicio de sesión posterior al registro.

### Criterios de Aceptación:
1. Solicitar nombre completo, correo institucional, identificación, contraseña y carrera.
2. El correo debe ser único.
3. Contraseña mínima de 8 caracteres con mayúscula, número y símbolo.
4. Validar carrera activa.
5. Enviar correo de confirmación.
6. Permitir iniciar sesión luego del registro.

---

### HU-002 Inicio de Sesión
**Como** usuario registrado  
**Quiero** iniciar sesión  
**Para** acceder según mi rol.

### Funcionalidades:
- Login seguro.
- Redirección según rol.
- Bloqueo temporal.
- Cierre de sesión.

### Criterios de Aceptación:
1. Validar credenciales.
2. Redirigir al dashboard correspondiente.
3. Mostrar error genérico.
4. Bloquear cuenta tras 5 intentos fallidos por 15 minutos.
5. Mantener sesión activa 2 horas.
6. Permitir cerrar sesión.

---

### HU-003 Recuperación de Contraseña
**Como** usuario  
**Quiero** recuperar mi contraseña  
**Para** volver a ingresar al sistema.

### Funcionalidades:
- Solicitud de recuperación.
- Enlace temporal.
- Cambio de contraseña.

### Criterios de Aceptación:
1. Solicitar correo.
2. Enviar enlace válido por 1 hora.
3. Redirigir a página segura.
4. Validar nueva contraseña.
5. Cerrar sesiones activas.
6. No revelar si el correo existe.

---

### HU-004 Gestión de Perfil
**Como** estudiante  
**Quiero** actualizar mis datos  
**Para** mantener información vigente.

### Funcionalidades:
- Editar perfil.
- Auditoría de cambios.

### Criterios de Aceptación:
1. Editar nombre, correo alternativo, teléfono y dirección.
2. Carrera e identificación solo lectura.
3. Validar formatos.
4. Guardado inmediato.
5. Mostrar historial.
6. Registrar fecha y hora.

---

## Módulo: Gestión de Carreras

### HU-005 Crear Carrera

### Funcionalidades:
- Registro de carreras.
- Estado activo por defecto.

### Criterios de Aceptación:
1. Ingresar código, nombre, descripción, duración y créditos.
2. Código único.
3. Duración entre 4 y 12 semestres.
4. Estado activa.
5. Registrar auditoría.
6. Visible en catálogo.

---

### HU-006 Editar Carrera

### Funcionalidades:
- Modificar datos de carrera.

### Criterios de Aceptación:
1. Editar nombre, descripción, duración y créditos.
2. Código no editable.
3. No afectar estudiantes actuales.
4. Mostrar advertencia si hay estudiantes activos.
5. Registrar historial.
6. Reflejar cambios inmediatos.

---

### HU-007 Consultar Carreras

### Funcionalidades:
- Visualización pública.
- Filtros y ordenamiento.

### Criterios de Aceptación:
1. Mostrar carreras activas.
2. Mostrar detalles.
3. Filtrar por área y duración.
4. Ordenar alfabéticamente o popularidad.
5. Ver malla curricular.
6. Sin iniciar sesión.

---

### HU-008 Activar / Desactivar Carrera

### Funcionalidades:
- Cambio de estado.

### Criterios de Aceptación:
1. Activar o desactivar.
2. No visible para nuevos registros si está inactiva.
3. Estudiantes actuales continúan.
4. Mostrar advertencia.
5. Registrar auditoría.
6. Reactivable.

---

## Módulo: Gestión de Cursos

### HU-009 Crear Curso

### Funcionalidades:
- Registro de cursos.
- Configuración de prerequisitos.

### Criterios de Aceptación:
1. Código, nombre, descripción, créditos, horas, semestre y carrera.
2. Código único.
3. Definir prerequisitos.
4. Validar existencia.
5. Créditos entre 1 y 6.
6. Estado activo.

---

### HU-010 Asignar Docente

### Funcionalidades:
- Asignación académica.

### Criterios de Aceptación:
1. Seleccionar curso y periodo.
2. Asignar docente.
3. Definir horario, aula y cupo.
4. Sin choque horario docente.
5. Aula disponible.
6. Estado pendiente.

---

### HU-011 Consultar Cursos por Carrera

### Funcionalidades:
- Ver cursos disponibles.

### Criterios de Aceptación:
1. Filtrar por carrera.
2. Agrupar por semestre.
3. Mostrar detalles.
4. Indicar aprobados.
5. Resaltar prerequisitos faltantes.
6. Filtros avanzados.

---

### HU-012 Ver Detalle Curso

### Funcionalidades:
- Consulta detallada.

### Criterios de Aceptación:
1. Mostrar descripción, objetivos y temario.
2. Mostrar prerequisitos.
3. Mostrar secciones disponibles.
4. Información docente.
5. Comentarios estudiantiles.
6. Botón agregar matrícula.

---

## Módulo: Sistema de Matrícula

### HU-017 Matricular Curso

### Funcionalidades:
- Inscripción de cursos.

### Criterios de Aceptación:
1. Mostrar cursos disponibles.
2. Validar prerequisitos.
3. Validar choques.
4. Validar cupos.
5. Confirmación previa.
6. Código único.
7. Actualizar cupo.
8. Enviar correo.

---

### HU-018 Ver Cursos Matriculados

### Funcionalidades:
- Consulta de matrícula actual.

### Criterios de Aceptación:
1. Mostrar cursos matriculados.
2. Mostrar detalles.
3. Resumen créditos.
4. Calendario semanal.
5. Descargar horario.
6. Estado matrícula.

---

### HU-019 Validación de Prerequisitos

### Funcionalidades:
- Validación automática.

### Criterios de Aceptación:
1. Revisar prerequisitos.
2. Validar nota mínima.
3. Mensaje específico.
4. Marcar no disponible.
5. Considerar correquisitos.
6. Tiempo real.

---

### HU-020 Choques de Horario

### Funcionalidades:
- Detección automática.

### Criterios de Aceptación:
1. Comparar horarios.
2. Detectar traslapes.
3. Informar conflicto.
4. Sugerir secciones.
5. Considerar traslado.
6. Bloquear matrícula.

---

### HU-021 Cancelar Matrícula

### Funcionalidades:
- Retiro de curso.

### Criterios de Aceptación:
1. Dentro del plazo permitido.
2. Validar dependencias.
3. Solicitar razón.
4. Liberar cupo.
5. Generar comprobante.
6. Fuera de plazo requiere aprobación.

---

### HU-022 Lista de Espera

### Funcionalidades:
- Gestión de cupos llenos.

### Criterios de Aceptación:
1. Permitir unirse.
2. Mostrar posición.
3. Notificar cupo libre.
4. Confirmar en 24h.
5. Pasar al siguiente.
6. Salir de lista.

---

## Módulo: Panel Administrativo

### HU-023 Dashboard Administrativo

### Funcionalidades:
- KPIs y estadísticas.

### Criterios de Aceptación:
1. Mostrar indicadores principales.
2. Gráficos dinámicos.
3. Tiempo real.
4. Filtrar por periodo.
5. Comparativas históricas.
6. Alertas relevantes.

---

### HU-024 Reportes de Matrícula

### Funcionalidades:
- Reportería avanzada.

### Criterios de Aceptación:
1. Reportes por carrera, curso, docente.
2. Aplicar filtros.
3. Información agregada.
4. Exportar PDF/Excel/CSV.
5. Incluir gráficos.
6. Programación automática.

---

### HU-025 Periodos Académicos

### Funcionalidades:
- Gestión de calendarios.

### Criterios de Aceptación:
1. Crear periodo.
2. Definir fechas clave.
3. Solo uno activo.
4. Sin traslapes.
5. Clonar periodos.
6. Editar antes de iniciar.

---

### HU-026 Solicitudes Especiales

### Funcionalidades:
- Gestión administrativa de excepciones.

### Criterios de Aceptación:
1. Bandeja de solicitudes.
2. Mostrar detalles.
3. Aprobar/rechazar.
4. Justificación obligatoria.
5. Notificar estudiante.
6. Registrar decisiones.
