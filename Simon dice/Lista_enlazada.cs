using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Simon_dice
{
    internal class Lista_enlazada
    {
        public Nodo_lista nodo_inicio;
        public Nodo_lista nodo_actual;

        private Simon_dice form; // referencia al formulario

        public Lista_enlazada(Simon_dice formulario)
        {
            // constructor que trae la referencia al formulario
            form = formulario;
            nodo_actual = nodo_inicio;
        }

        public void Mostrar_colores(Nodo_lista nodo)
        {
            // comprobar que el nodo no sea nulo (que haya colores)
            if (nodo != null)
            {
                // iluminar los botones segun el color del nodo
                switch (nodo.color)
                {
                    case "Verde":
                        // iluminar el boton verde
                        Thread.Sleep(100); // esperar 100 milisegundos
                        form.btn_verde.BackColor = Color.LightGreen; // cambiar el color a uno mas claro
                        form.Refresh(); // refrescar el formulario
                        Thread.Sleep(500); // esperar
                        form.btn_verde.BackColor = Color.Lime; // regresar el boton a su color original
                        form.Refresh(); // refrescar el formulario
                        break;
                    case "Rojo":
                        // iluminar el boton rojo
                        Thread.Sleep(100); // esperar 100 milisegundos
                        form.btn_rojo.BackColor = Color.PaleVioletRed; // cambiar el color a uno mas claro
                        form.Refresh(); // refrescar el formulario
                        Thread.Sleep(500); // esperar
                        form.btn_rojo.BackColor = Color.Red; // regresar el boton a su color original
                        form.Refresh(); // refrescar el formulario
                        break;
                    case "Amarillo":
                        // iluminar el boton amarillo
                        Thread.Sleep(100); // esperar 100 milisegundos
                        form.btn_amarillo.BackColor = Color.LightYellow; // cambiar el color a uno mas claro
                        form.Refresh(); // refrescar el formulario
                        Thread.Sleep(500); // esperar
                        form.btn_amarillo.BackColor = Color.Yellow; // regresar el boton a su color original
                        form.Refresh(); // refrescar el formulario
                        break;
                    case "Azul":
                        // iluminar el boton azul
                        Thread.Sleep(100); // esperar 100 milisegundos
                        form.btn_azul.BackColor = Color.LightBlue; // cambiar el color a uno mas claro
                        form.Refresh(); // refrescar el formulario
                        Thread.Sleep(500); // esperar
                        form.btn_azul.BackColor = Color.Blue; // regresar el boton a su color original
                        form.Refresh(); // refrescar el formulario
                        break;
                }

                // recursividad
                Mostrar_colores(nodo.siguiente);
            }
        }

        public bool Comprobar_color(string color)
        {
            // comprobar que el color seleccionado sea el correcto
            if (color == nodo_actual.color)
            {
                // cuando es el correcto prepararse para el sigueinte y retornar true
                nodo_actual = nodo_actual.siguiente;
                return true;
            }
            else
            {
                // cuando no es el correcto retornar false
                return false;
            }
        }

        public bool Comprobar_secuencia()
        {
            // comprobar si la secuencia se completo
            if (nodo_actual == null)
            {
                // reiniciar el nodo actual y retornar true
                nodo_actual = nodo_inicio;
                return true;
            }
            else
            {
                // retornar false
                return false;
            }
        }

        public void Insertar(string color)
        {
            // crear un nuevo nodo
            Nodo_lista nuevo_nodo = new Nodo_lista();
            nuevo_nodo.color = color;
            nuevo_nodo.siguiente = null;

            // comprobar si la lista esta vacia
            if (nodo_inicio == null)
            {
                // insertar cuando la lista esta vacia
                nodo_inicio = nuevo_nodo;
                nodo_actual = nodo_inicio;
            }
            else
            {
                // insertar al final cuando la lista tiene elemetos
                Nodo_lista puntero = nodo_inicio;

                while (puntero.siguiente != null)
                {
                    // encontrar el nodo del final
                    puntero = puntero.siguiente;
                }

                // insertar el nuevo nodo
                puntero.siguiente = nuevo_nodo;
            }
        }
    }
}
