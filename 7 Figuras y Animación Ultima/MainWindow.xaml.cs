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
using System.Windows.Threading;

namespace WpfApplication1
{
    /// <summary>
    /// Lógica de interacción para MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        ObservableCollection<Figura> listafiguras = new ObservableCollection<Figura>();
        DispatcherTimer timer;
        Secundaria cdsec = null; //Cuadro de dialogo secundario //EL CUADRO DIALOGO NO MODAL ENTRARÁ EN EL EXAMEN
        Figura figuraseleccionada = null;
        int indiceseleccionado = -1;

        public MainWindow()
        {
            InitializeComponent();
            timer = new DispatcherTimer();
            timer.Tick += OnTick;
            timer.Interval = new TimeSpan(0, 0, 0, 0, 100);

            listafiguras.CollectionChanged += Listafiguras_CollectionChanged; //Evento que avisa de si se añaden o eliminar figuras
                                                                              //Añadimos el manejador Listafiguras_CollectionChanged
        }

        private void Listafiguras_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
        {
            //En este manejador le decimos al canvas ("lienzo") de los cambios
            if (e.OldItems != null)
                foreach (Figura fig in e.OldItems)
                {
                    lienzo.Children.Remove(fig.fig); //El primer fig (figura) y el segundo fig (shape)
                }
            if (e.NewItems != null)
                foreach (Figura fig in e.NewItems)
                {
                    fig.fig.MouseDown += fig_MouseLeftButtonDown; //Se lanza cuando cualquier botón del ratón se pulsa (Izquierdo, Derecho o Rueda)
                    fig.PropertyChanged += Fig_PropertyChanged;
                    lienzo.Children.Add(fig.fig);
                    Canvas.SetLeft(fig.fig, fig.x);
                    Canvas.SetTop(fig.fig, fig.y);
                }
        }

        private void Fig_PropertyChanged(object sender, System.ComponentModel.PropertyChangedEventArgs e) //Manejador, cuando cambia cualquier propiedad actualizamos todo
        {
            Figura fig = (Figura)sender;
            switch (e.PropertyName)
            {
                case "x":
                    Canvas.SetLeft(fig.fig, fig.x);
                    break;
                case "y":
                    Canvas.SetTop(fig.fig, fig.y);
                    break;
            }
            
        }

        private void Button_Click_Crear(object sender, RoutedEventArgs e) //Manejador
        {
            Figura fig = new Figura((int)(lienzo.ActualWidth), (int)(lienzo.ActualHeight));
            listafiguras.Add(fig);
        }

        void fig_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            Shape shape = (Shape)sender;
            listafiguras.Remove(shape.Tag as Figura);

            /* Versión antigua
            Figura figaborrar = null;
            foreach (Figura f in listafiguras)
            {
                if ((Shape)sender == f.fig)
                {
                    figaborrar = f;
                    break;
                }
            }
            if (figaborrar != null)
                listafiguras.Remove(figaborrar); */                   
        
        }


        private void Button_Click_Animar(object sender, RoutedEventArgs e)
        {
            if (timer.IsEnabled)
            {
                timer.Stop();
                ((Button)sender).Content = "Animar";
            }
            else
            {
                timer.Start();
                ((Button)sender).Content = "Parar";
            }


        }

        private void Button_Click_Borrar(object sender, RoutedEventArgs e)
        {
            if (figuraseleccionada!=null)
                listafiguras.Remove(figuraseleccionada);
        }


        void OnTick(object sender, EventArgs e)
        {
            foreach (Figura mifig in listafiguras)
            {
                //   System.Console.Write("{0} {1} {2} {3}", mifig.x, mifig.y, mifig.deltax, mifig.deltay);
                mifig.mueve(lienzo.ActualWidth, lienzo.ActualHeight);
                //   System.Console.WriteLine("{0} {1}", mifig.x, mifig.y);
              //  Canvas.SetLeft(mifig.fig, mifig.x);
              //  Canvas.SetTop(mifig.fig, mifig.y);
            }
            
            }

        private void Conf_MenuItem_Click(object sender, RoutedEventArgs e)
        {
            if (cdsec == null)
            {
                cdsec = new Secundaria(listafiguras);
                cdsec.Owner = this; //Se añade para que la ventana no modal
                cdsec.Closed += cdsec_Closed;
                cdsec.CambioSeleccion += Cdsec_CambioSeleccion;

            }
            cdsec.Show(); //No la mostramos como Modal porque si no, no podríamos eliminar ni seleccionar las figuras
        }

        private void Cdsec_CambioSeleccion(object sender, CambioSeleccionEventArgs e)
        {
            if (figuraseleccionada != null)
            {
                figuraseleccionada.fig.Stroke = null;
                figuraseleccionada.fig.StrokeThickness = 1;

            }

            figuraseleccionada = e.figuraseleccionada;
            indiceseleccionado = e.indicefiguraseleccionada;

            if (figuraseleccionada != null)
            {
                figuraseleccionada.fig.Stroke = Brushes.Red;
                figuraseleccionada.fig.StrokeThickness = 3;
                botonborrar.IsEnabled = true;
            }
            else botonborrar.IsEnabled = false;
        }

        void cdsec_Closed(object sender, EventArgs e)
        {
           cdsec = null; ;
        }

        private void Cerrar_MenuItem_Click(object sender, RoutedEventArgs e)
        {
           Application.Current.Shutdown();
        }

    }
}
