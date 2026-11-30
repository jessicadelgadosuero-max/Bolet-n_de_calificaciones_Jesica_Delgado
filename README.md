# Boletín de Calificaciones Jesica Delgado

# Nombre: Jesica Delgado (2024-3909)


# Descripción del programa: 

Este programa es una aplicación de escritorio desarrollada en C#, utilizando Windows Forms, destinada al registro y control de las calificaciones académicas de un estudiante.

Permite ingresar los datos del estudiante, seleccionar su tanda y registrar las calificaciones correspondientes a cuatro períodos de diferentes asignaturas. Además, calcula automáticamente los promedios, determina la situación académica de cada asignatura y presenta un resumen general con las cantidades de materias aprobadas, en recuperación y reprobadas.

# Datos de entrada:

1. Nombre del estudiante
2. Tanda (Matutina o Vespertina)
3. Asignatura seleccionada entre Matemática, Lengua Española, Ciencias Naturales, Inglés e Informática
4. Calificaciones de los cuatro períodos
5. Confirmación del cumplimiento de la asistencia mínima del 80 %.
   

# Datos que procesa:

Validación de los datos ingresados, comprobación de que las calificaciones sean numéricas y estén dentro del rango de 0 a 100, cálculo del promedio de cada asignatura y clasificación de acuerdo con las reglas establecidas:

1) 70 puntos o más: Aprobada.
2) De 60 a 69.99 puntos: En recuperación.
3) Menos de 60 puntos: Reprobada.
4) Si no cumple con la asistencia mínima del 80 %, la asignatura se considera reprobada por asistencia, sin importar el promedio.

También calcula el promedio general de las asignaturas registradas 

# Datos de salida:

Listado de las asignaturas registradas con sus respectivos promedios y situaciones académicas, mensajes de validación ante datos incorrectos, promedio general del estudiante con dos decimales, cantidad de asignaturas aprobadas, en recuperación y reprobadas, y situación académica general.


# Capturas del programa:

# Registro exitoso de las Asignaturas:

En esta captura se evidencia el ingreso correcto de los datos del estudiante, la selección de la tanda y el registro de al menos tres asignaturas con sus respectivas calificaciones de los cuatro períodos. También se muestra cómo el programa calcula automáticamente el promedio y determina la situación académica de cada materia.



# Resumen general de calificaciones:

Muestra el resultado final del proceso de registro, incluyendo el promedio general del estudiante con dos decimales, la cantidad de asignaturas aprobadas, en recuperación y reprobadas, así como la situación académica general.



# Manejo de errores y validacion:

En esta captura se evidencia el funcionamiento de las validaciones implementadas mediante mensajes de MessageBox ante datos incorrectos, como dejar el nombre del estudiante vacío, no seleccionar una tanda o asignatura, ingresar letras en los campos de calificaciones o colocar valores fuera del rango permitido de 0 a 100.

El sistema informa al usuario sobre el dato que debe corregir y evita que se registren calificaciones inválidas.

# Limpiar:

Esta captura muestra el funcionamiento del botón Limpiar, que permite restablecer los campos de entrada, las selecciones, la lista de asignaturas y los contadores, dejando el formulario en su estado inicial para realizar un nuevo registro.


# Sistema que se utilizo:

Visual studio (C# - Aplicacion de Windows Forms) 


