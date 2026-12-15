using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace pruebas_finales
{
    /// <summary>
    /// Lógica de interacción para MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public event EventHandler<TrabajoEventArgs> evento_trabajo;
        Porcentaje porcentaje_trabajo = new Porcentaje(0);
        public int tamanioProceso;
        Label error = new Label();
        ObservableCollection<Archivo> coleccionArchivos = new ObservableCollection<Archivo>();
        //Practica Cuadro Dialogo No Modal
        private CDConfiguracion cd = null;
        private CDConfiguracion cd_Estado = null;
        public int velocidad = 1;
        //Evento cancelar
        public Boolean cancelar = false;
        //Variables botones CD Secundaria

        public MainWindow()
        {
            InitializeComponent();
            evento_trabajo += barraProgreso;
            evento_trabajo += porcentajeProgreso;
            etiquetaProgreso.DataContext = porcentaje_trabajo;
            listaArchivos.ItemsSource = coleccionArchivos;

        }

        private void cambiarColor_Click(object sender, RoutedEventArgs e)
        {
            if (cajaTextoTamanio.Text != "")
            {
                if (panel1.Children.Contains(error))
                {
                    panel1.Children.Remove(error);
                }
                try
                {
                    tamanioProceso = int.Parse(cajaTextoTamanio.Text);
                }
                catch
                {
                    if (!panel1.Children.Contains(error))
                    {
                        error.Content = "Añade un tamaño de archivo válido";
                        error.Foreground = Brushes.Red;
                        panel1.Children.Add(error);
                    }
                    return;
                }

                trabajandoAsync();
            }
            else
            {
                if (!panel1.Children.Contains(error))
                {
                    error.Content = "Añade un tamaño de archivo válido";
                    error.Foreground = Brushes.Red;
                    panel1.Children.Add(error);
                }  
            }
        }
        
        private async void trabajandoAsync()
        {
            int i = 0;
            TrabajoEventArgs trabajoProgreso = new TrabajoEventArgs(i);
            rectanguloProgreso.Background = Brushes.Green;
            cancelar = false;

            boton1.IsEnabled = false;

            Archivo archivo = new Archivo("Archivo " + coleccionArchivos.Count, tamanioProceso);
            coleccionArchivos.Add(archivo);

            for (i = 0; i <= tamanioProceso; i += velocidad)
            {
                if(cancelar == false)
                {
                    trabajoProgreso.progreso = i;
                    OnTrabajo(trabajoProgreso);
                    await Task.Delay(100);
                }
                else
                {
                    archivo.Estado = "CANCELADO";
                    boton1.IsEnabled = true;
                    return;
                }
            }

            trabajoProgreso.progreso = tamanioProceso;
            OnTrabajo(trabajoProgreso);
            archivo.Estado = "COMPLETADO";

            cajaTextoTamanio.Text = "";
            boton1.IsEnabled = true;
        }

        //Pruebas
        public class TrabajoEventArgs : EventArgs
        {
            public int progreso { get; set; }

            public TrabajoEventArgs (int p)
            {
                progreso = p;
            }
        }

        void OnTrabajo(TrabajoEventArgs e)
        {

            if(evento_trabajo != null)
            {
                evento_trabajo(this, e);
            }
        }

        void barraProgreso(object sender, TrabajoEventArgs trabajo)
        {
            //rectanguloProgreso.Width = trabajo.progreso * 20;
            rectanguloProgreso.Width = ((double)trabajo.progreso / tamanioProceso)*250;
        }

        //Clase que notifica cambio
        void porcentajeProgreso(object sender, TrabajoEventArgs trabajo)
        {
            porcentaje_trabajo.PorcentajeCompletado = ((double)trabajo.progreso/tamanioProceso)*100;
        }

        private void seleccionLista_Click(object sender, SelectionChangedEventArgs e)
        {
            if(listaArchivos.SelectedItem != null)
            {
                Archivo archivoSeleccionado = (Archivo)listaArchivos.SelectedItem;

                nombreArchivo.Text = archivoSeleccionado.Nombre;
            }
        }

        private void cambiarNombre_Click(object sender, RoutedEventArgs e)
        {
            Archivo archivoSeleccionado = (Archivo)listaArchivos.SelectedItem;

            if(nombreArchivo.Text != "" && listaArchivos.SelectedItem != null)
            {
                archivoSeleccionado.Nombre = nombreArchivo.Text;
            }
            
        }

        private void eliminarDescarga_Click(object sender, RoutedEventArgs e)
        {
            if (listaArchivos.SelectedItem != null)
            {
                Archivo archivoEliminar = (Archivo)listaArchivos.SelectedItem;
                cancelar = true;
                coleccionArchivos.Remove(archivoEliminar);
            }
        }

        void cambiarVelocidad(object sender, CDConfiguracion.VelociodadArg e)
        {
            velocidad = e.valor;
        }

        private void ventanaConfiguracion_Click(object sender, RoutedEventArgs e)
        {
            if(cd == null)
            {
                cd = new CDConfiguracion(velocidad);
                cd.Owner = this;
                //cd.Closed += Cd_Closed;
                cd.eventoVelocidad += cambiarVelocidad;
                cd.eventoCancelar += cancelarDescarga;
                cd.Show();
            }
        }

        void Cd_Closed(object sender, EventArgs e)
        {
            cd.eventoVelocidad -= cambiarVelocidad;
            cd = null;
        }

        void cancelarDescarga(object sender, CDConfiguracion.CancelarArg e)
        {
            cancelar = e.Valor;
            cajaTextoTamanio.Text = "";
        }
    }
}
