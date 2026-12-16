using System;
using System.Collections.Generic;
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

using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;


namespace practica_final
{
    /// <summary>
    /// Lógica de interacción para MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private GestionDatos cd = null; //Miembro de la clase ¿o atributo de clase?
        ObservableCollection<Hoja> listaHojas = new ObservableCollection<Hoja>();
        private bool mostrarBarras = false;
        private Color colorPolilinea = Colors.Orange;
        private Color colorBarras = Colors.SteelBlue;

        Hoja hojaSeleccionada = null; //Sirve para suscribir la ventana principal al evento de selección de la ventana de gestión de datos

        public MainWindow()
        {
            InitializeComponent();

            Hoja h1 = new Hoja("Hoja 1");
            h1.Puntos.Add(new Punto(1, 2));
            h1.Puntos.Add(new Punto(2, 4));
            listaHojas.Add(h1);

            Hoja h2 = new Hoja("Hoja 2");
            h2.Puntos.Add(new Punto(5, 10));
            h2.Puntos.Add(new Punto(6, 12));
            listaHojas.Add(h2);
        }

        private void Salir_click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void GestionarHojas_Click(object sender, RoutedEventArgs e)
        {
            if (cd == null) //Si no está abierta se crea
            {
                cd = new GestionDatos(listaHojas);
                cd.Owner = this; //Para que se cierre cuando está abierta y cerramos la ventana principal
                cd.Closed += Cd_Closed; //Se asigna un metodo al evento closed para que cuando se cierre la ventana, cd vuelva a estar a null 

                cd.CambioSeleccion += Cd_CambioSeleccion; //Cada vez que hay un cambio en la selección de la lista, la función Cd_CambioSeleccion almacena la hoja que se ha seleccionado

                cd.Show(); //Ventana en modo no modal
            }
        }

        private void Cd_Closed (object sender, EventArgs e)
        {
            cd = null;
        }

        private void Cd_CambioSeleccion(object sender, CambioSeleccionEventArgs e)
        {
            if (hojaSeleccionada != null) //Esto es importante para dejar de escuchar y desuscribimos el metodo al evento
            {
                hojaSeleccionada.Puntos.CollectionChanged -= Puntos_CollectionChanged;

                foreach (Punto p in hojaSeleccionada.Puntos)
                {
                    p.PropertyChanged -= Punto_PropertyChanged;
                }
            }

            hojaSeleccionada = e.HojaSeleccionada;

            if (hojaSeleccionada != null)
            {
                hojaSeleccionada.Puntos.CollectionChanged += Puntos_CollectionChanged; //Lanza esta función Puntos_CollectionChanged cuando se lanza el evento CollectionChanged

                foreach (Punto p in hojaSeleccionada.Puntos)
                {
                    p.PropertyChanged += Punto_PropertyChanged;
                }
            }

            //DibujarPolilinea();
            //DibujarBarras();
            DibujarGrafica();
        }

        //Función para dibujar la polilinea
        private void DibujarPolilinea()
        {
            lienzo.Children.Clear();

            if (hojaSeleccionada == null || hojaSeleccionada.Puntos.Count == 0)
            {
                return;
            }

            //Para representar correctamente los puntos
            double xmin = hojaSeleccionada.Puntos.Min(p => p.X);
            double xmax = hojaSeleccionada.Puntos.Max(p => p.X);

            double ymin = hojaSeleccionada.Puntos.Min(p => p.Y);
            double ymax = hojaSeleccionada.Puntos.Max(p => p.Y);

            double ancho = lienzo.ActualWidth;
            double alto = lienzo.ActualHeight;

            //Creación de la polilinea
            Polyline polilinea = new Polyline();
            polilinea.Stroke = new SolidColorBrush(colorPolilinea);

            //Añadir lo puntos de la hojaSeleccionada a la polilinea
            foreach (Punto p in hojaSeleccionada.Puntos)
            {
                double xp; //Para calcular la representación del punto en función de las dimensiones de nuestro canvas (lienzo)
                double yp;

                if (xmax == xmin)
                    xp = ancho / 2;
                else
                    xp = (p.X - xmin) / (xmax - xmin) * ancho; //Este condicional se hace para evitar que el demonimador sea 0

                if (ymax == ymin)
                    yp = alto / 2;
                else
                    yp = (ymax - p.Y) / (ymax - ymin) * alto; //Este condicional se hace para evitar que el demonimador sea 0

                polilinea.Points.Add(new Point(xp, yp));
            }

            lienzo.Children.Add(polilinea);
        }

        private void Puntos_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e) //Esto es la funcion que vamos a suscribir al evento
        {
            if (e.OldItems != null)
            {
                foreach (Punto p in e.OldItems)
                {
                    p.PropertyChanged -= Punto_PropertyChanged;
                }
            }

            if (e.NewItems != null)
            {
                foreach (Punto p in e.NewItems)
                {
                    p.PropertyChanged += Punto_PropertyChanged;
                }
            }

            //DibujarPolilinea();
            //DibujarBarras();
            DibujarGrafica();
        }
        private void Punto_PropertyChanged(object sender, PropertyChangedEventArgs e) //Función que se lanza cada vez que se cambia una propiedad
        {
            //DibujarPolilinea();
            //DibujarBarras();
            DibujarGrafica();
        }

        private void DibujarBarras()
        {
            lienzo.Children.Clear();

            if (hojaSeleccionada == null || hojaSeleccionada.Puntos.Count == 0)
            {
                return;
            }

            double xmin = hojaSeleccionada.Puntos.Min(p => p.X);
            double xmax = hojaSeleccionada.Puntos.Max(p => p.X);

            double ymin = Math.Min(0, hojaSeleccionada.Puntos.Min(p => p.Y));
            double ymax = Math.Max(0, hojaSeleccionada.Puntos.Max(p => p.Y));

            double ancho = lienzo.ActualWidth;
            double alto = lienzo.ActualHeight;

            double anchoBarra = ancho / hojaSeleccionada.Puntos.Count / 2;

            double yCero;

            if (ymax == ymin)
                yCero = alto / 2;
            else
                yCero = (ymax - 0) / (ymax - ymin) * alto;

            foreach (Punto p in hojaSeleccionada.Puntos)
            {
                double xp, yp;

                if (xmax == xmin)
                    xp = ancho / 2;
                else
                    xp = anchoBarra / 2 +
                        (p.X - xmin) / (xmax - xmin) *
                        (ancho - anchoBarra);

                if (ymax == ymin)
                    yp = alto / 2;
                else
                    yp = (ymax - p.Y) / (ymax - ymin) * alto;

                Rectangle barra = new Rectangle();

                barra.Width = anchoBarra;
                barra.Height = Math.Abs(yCero - yp);
                barra.Fill = new SolidColorBrush(colorBarras);

                Canvas.SetLeft(barra, xp - anchoBarra / 2);
                Canvas.SetTop(barra, Math.Min(yCero, yp));

                lienzo.Children.Add(barra);
            }   
        }

        private void DibujarGrafica()
        {
            if (mostrarBarras)
            {
                DibujarBarras();
            }
            else
            {
                DibujarPolilinea();
            }
        }

        private void Polilinea_Click(object sender, RoutedEventArgs e)
        {
            mostrarBarras = false;

            DibujarGrafica();
        }

        private void Barras_Click(object sender, RoutedEventArgs e)
        {
            mostrarBarras = true;

            DibujarGrafica();
        }

        private void Colores_Click(object sender, RoutedEventArgs e)
        {
            ConfiguracionColores cdColores = new ConfiguracionColores();

            cdColores.Owner = this;

            cdColores.ColorPolilinea = colorPolilinea;
            cdColores.ColorBarras = colorBarras;

            cdColores.ShowDialog();

            if (cdColores.DialogResult == true)
            {
                colorPolilinea = cdColores.ColorPolilinea;
                colorBarras = cdColores.ColorBarras;

                DibujarGrafica();
            }
        }

        private void lienzo_SizeChanged(object sender, SizeChangedEventArgs e)
        {
            DibujarGrafica();
        }
    }
}
