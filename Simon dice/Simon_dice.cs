using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Simon_dice
{
    public partial class Simon_dice : Form
    {
        Lista_enlazada secuencia;

        public Simon_dice()
        {
            InitializeComponent();
            secuencia = new Lista_enlazada(this); // lista enlazada para la secuencia de colores

            // deshabilitar los colores
            btn_verde.Enabled = false;
            btn_rojo.Enabled = false;
            btn_amarillo.Enabled = false;
            btn_azul.Enabled = false;
        }

        private void btn_iniciar_Click(object sender, EventArgs e)
        {
            btn_iniciar.Visible = false;

            // habilitar los colores
            btn_verde.Enabled = true;
            btn_rojo.Enabled = true;
            btn_amarillo.Enabled = true;
            btn_azul.Enabled = true;

            Mostrar_colores();
        }

        private void Reiniciar()
        {
            // deshabilitar los colores
            btn_verde.Enabled = false;
            btn_rojo.Enabled = false;
            btn_amarillo.Enabled = false;
            btn_azul.Enabled = false;

            btn_iniciar.Visible = true;
            secuencia = new Lista_enlazada(this); // reiniciar la secuencia de colores
        }

        public void Mostrar_colores()
        {
            // insertar un nuevo color
            string[] colores = { "Verde", "Rojo", "Amarillo", "Azul" }; // posibles colores
            Random rng = new Random(); // numero aleatorio
            secuencia.Insertar(colores[rng.Next(0, 4)]); // insertar un color aleatorio

            // mostrar la secuencia de colores
            secuencia.Mostrar_colores(secuencia.nodo_inicio);
        }

        private void btn_verde_Click(object sender, EventArgs e)
        {
            // iluminar el boton verde
            btn_verde.BackColor = Color.LightGreen; // cambiar el color a uno mas claro
            Refresh(); // refrescar el formulario
            Thread.Sleep(500); // esperar 500 milisegundos
            btn_verde.BackColor = Color.Lime; // regresar el boton a su color original
            Refresh(); // refrescar el formulario

            if (!secuencia.Comprobar_color("Verde"))
            {
                MessageBox.Show("Perdiste");
                Reiniciar();
            }
            else if (secuencia.Comprobar_secuencia())
            {
                Thread.Sleep(1000);
                Mostrar_colores();
            }
        }

        private void btn_rojo_Click(object sender, EventArgs e)
        {
            // iluminar el boton rojo
            btn_rojo.BackColor = Color.PaleVioletRed; // cambiar el color a uno mas claro
            Refresh(); // refrescar el formulario
            Thread.Sleep(500); // esperar 500 milisegundos
            btn_rojo.BackColor = Color.Red; // regresar el boton a su color original
            Refresh(); // refrescar el formulario

            if (!secuencia.Comprobar_color("Rojo"))
            {
                MessageBox.Show("Perdiste");
                Reiniciar();
            }
            else if (secuencia.Comprobar_secuencia())
            {
                Thread.Sleep(1000);
                Mostrar_colores();
            }
        }

        private void btn_amarillo_Click(object sender, EventArgs e)
        {
            // iluminar el boton amarillo
            btn_amarillo.BackColor = Color.LightYellow; // cambiar el color a uno mas claro
            Refresh(); // refrescar el formulario
            Thread.Sleep(500); // esperar 500 milisegundos
            btn_amarillo.BackColor = Color.Yellow; // regresar el boton a su color original
            Refresh(); // refrescar el formulario

            if (!secuencia.Comprobar_color("Amarillo"))
            {
                MessageBox.Show("Perdiste");
                Reiniciar();
            }
            else if (secuencia.Comprobar_secuencia())
            {
                Thread.Sleep(1000);
                Mostrar_colores();
            }
        }

        private void btn_azul_Click(object sender, EventArgs e)
        {
            // iluminar el boton azul
            btn_azul.BackColor = Color.LightBlue; // cambiar el color a uno mas claro
            Refresh(); // refrescar el formulario
            Thread.Sleep(500); // esperar 500 milisegundos
            btn_azul.BackColor = Color.Blue; // regresar el boton a su color original
            Refresh(); // refrescar el formulario

            if (!secuencia.Comprobar_color("Azul"))
            {
                MessageBox.Show("Perdiste");
                Reiniciar();
            }
            else if (secuencia.Comprobar_secuencia())
            {
                Thread.Sleep(1000);
                Mostrar_colores();
            }
        }
    }
}
