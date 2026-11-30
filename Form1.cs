using System;
using System.Windows.Forms;

namespace BoletinCalificaciones
{
    public partial class Form1 : Form
    {
        // Constantes para los cálculos.
        private const double NOTA_APROBACION = 70;
        private const double NOTA_RECUPERACION = 60;
        private const int CANTIDAD_PERIODOS = 4;

        // Variables generales del formulario.
        private int cantidadAprobadas = 0;
        private int cantidadRecuperacion = 0;
        private int cantidadReprobadas = 0;
        private int totalAsignaturas = 0;

        private double acumuladorPromedios = 0;

        // Constructor del formulario.
        public Form1()
        {
            InitializeComponent();

            // Cargar las asignaturas.
            cmbAsignatura.Items.Clear();
            cmbAsignatura.Items.Add("Matemática");
            cmbAsignatura.Items.Add("Lengua Española");
            cmbAsignatura.Items.Add("Ciencias Naturales");
            cmbAsignatura.Items.Add("Inglés");
            cmbAsignatura.Items.Add("Informática");

            // Configurar el formulario al iniciar.
            cmbAsignatura.SelectedIndex = -1;
            rdbMatutina.Checked = true;
            chkAsistencia.Checked = true;

            // Conectar los eventos de los botones.
            btnRegistrar.Click += btnRegistrar_Click;
            btnResumen.Click += btnResumen_Click;
            btnLimpiar.Click += btnLimpiar_Click;
            btnSalir.Click += btnSalir_Click;
        }

        // Evento para registrar una asignatura.
        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            // Validar el nombre del estudiante.
            if (string.IsNullOrWhiteSpace(txtEstudiante.Text))
            {
                MessageBox.Show(
                    "Debe escribir el nombre del estudiante.",
                    "Validación",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtEstudiante.Focus();
                return;
            }

            // Validar la selección de la tanda.
            if (!rdbMatutina.Checked && !rdbVespertina.Checked)
            {
                MessageBox.Show(
                    "Debe seleccionar una tanda.",
                    "Validación",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            // Validar la selección de la asignatura.
            if (cmbAsignatura.SelectedIndex == -1)
            {
                MessageBox.Show(
                    "Debe seleccionar una asignatura.",
                    "Validación",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                cmbAsignatura.Focus();
                return;
            }

            // Preparar los campos de las cuatro calificaciones.
            TextBox[] camposNotas =
            {
                txtP1, txtP2, txtP3, txtP4
            };

            double[] notas = new double[CANTIDAD_PERIODOS];

            // Validar que las notas sean numéricas y estén entre 0 y 100.
            for (int i = 0; i < CANTIDAD_PERIODOS; i++)
            {
                if (!double.TryParse(camposNotas[i].Text, out notas[i]))
                {
                    MessageBox.Show(
                        "Todas las calificaciones deben ser numéricas.",
                        "Error en las calificaciones",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    camposNotas[i].Focus();
                    return;
                }

                if (notas[i] < 0 || notas[i] > 100)
                {
                    MessageBox.Show(
                        "Las calificaciones deben estar entre 0 y 100.",
                        "Calificación inválida",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    camposNotas[i].Focus();
                    return;
                }
            }

            // Calcular el promedio de la asignatura.
            double sumaNotas = 0;

            for (int i = 0; i < CANTIDAD_PERIODOS; i++)
            {
                sumaNotas += notas[i];
            }

            double promedio = sumaNotas / CANTIDAD_PERIODOS;

            // Determinar la situación académica.
            string situacion;

            if (!chkAsistencia.Checked)
            {
                situacion = "Reprobada por asistencia";
                cantidadReprobadas++;
            }
            else if (promedio >= NOTA_APROBACION)
            {
                situacion = "Aprobada";
                cantidadAprobadas++;
            }
            else if (promedio >= NOTA_RECUPERACION)
            {
                situacion = "En recuperación";
                cantidadRecuperacion++;
            }
            else
            {
                situacion = "Reprobada";
                cantidadReprobadas++;
            }

            // Obtener el nombre de la asignatura.
            string asignatura = cmbAsignatura.Text;

            // Agregar el resultado al ListBox.
            string linea = asignatura + " - "
                + promedio.ToString("F2") + " - "
                + situacion;

            lstBoletin.Items.Add(linea);

            // Actualizar el acumulador y el total de asignaturas.
            acumuladorPromedios += promedio;
            totalAsignaturas++;

            // Actualizar los contadores del resumen.
            lblAprobadas.Text = cantidadAprobadas.ToString();
            lblRecuperacion.Text = cantidadRecuperacion.ToString();
            lblReprobadas.Text = cantidadReprobadas.ToString();

            // Limpiar los campos de las calificaciones.
            foreach (TextBox campo in camposNotas)
            {
                campo.Clear();
            }

            // Preparar el siguiente registro.
            cmbAsignatura.SelectedIndex = -1;
            chkAsistencia.Checked = true;

            MessageBox.Show(
                "La asignatura se registró correctamente.",
                "Registro exitoso",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            cmbAsignatura.Focus();
        }

        // Evento para mostrar el resumen académico.
        private void btnResumen_Click(object sender, EventArgs e)
        {
            // Verificar que existan asignaturas registradas.
            if (totalAsignaturas == 0)
            {
                MessageBox.Show(
                    "No hay asignaturas registradas para mostrar el resumen.",
                    "Sin registros",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            // Calcular el promedio general.
            double promedioGeneral =
                acumuladorPromedios / totalAsignaturas;

            lblPromedioGeneral.Text =
                promedioGeneral.ToString("F2");

            // Determinar la situación general.
            string situacionGeneral;

            if (cantidadReprobadas > 0)
            {
                situacionGeneral =
                    "Tiene asignaturas reprobadas";
            }
            else if (cantidadRecuperacion > 0)
            {
                situacionGeneral =
                    "Tiene asignaturas en recuperación";
            }
            else
            {
                situacionGeneral =
                    "Aprobó todas las asignaturas";
            }

            // Mostrar la situación general.
            lblSituacion.Text = situacionGeneral;

            // Actualizar las cantidades del resumen.
            lblAprobadas.Text = cantidadAprobadas.ToString();
            lblRecuperacion.Text = cantidadRecuperacion.ToString();
            lblReprobadas.Text = cantidadReprobadas.ToString();

            MessageBox.Show(
                "Resumen académico generado correctamente.",
                "Resumen",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        // Evento para limpiar y reiniciar el formulario.
        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            // Limpiar el nombre del estudiante.
            txtEstudiante.Clear();

            // Restablecer la tanda.
            rdbMatutina.Checked = true;
            rdbVespertina.Checked = false;

            // Restablecer la asignatura.
            cmbAsignatura.SelectedIndex = -1;

            // Limpiar las cuatro calificaciones.
            txtP1.Clear();
            txtP2.Clear();
            txtP3.Clear();
            txtP4.Clear();

            // Restablecer la asistencia.
            chkAsistencia.Checked = true;

            // Limpiar la lista de asignaturas.
            lstBoletin.Items.Clear();

            // Reiniciar los contadores.
            cantidadAprobadas = 0;
            cantidadRecuperacion = 0;
            cantidadReprobadas = 0;
            totalAsignaturas = 0;

            // Reiniciar el acumulador.
            acumuladorPromedios = 0;

            // Restablecer las etiquetas del resumen.
            lblPromedioGeneral.Text = "0.00";
            lblAprobadas.Text = "0";
            lblRecuperacion.Text = "0";
            lblReprobadas.Text = "0";
            lblSituacion.Text = "Pendiente";

            // Colocar el cursor en el nombre.
            txtEstudiante.Focus();
        }

        // Evento para salir de la aplicación.
        private void btnSalir_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void grpDatos_Enter(object sender, EventArgs e)
        {

        }

        private void grpRegistro_Enter(object sender, EventArgs e)
        {

        }
    }
}
