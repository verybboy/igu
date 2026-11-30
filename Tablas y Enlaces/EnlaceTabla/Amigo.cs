using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;

namespace EnlaceTabla
{
    public class Amigo : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged; 

        // Atributos
        string nombre;
        string apellido;
        int edad;

        // Propiedades
        public string Nombre 
        {
            get { return nombre; }
            set { nombre = value; OnPropertyChanged("Nombre"); }
        }

        public string Apellido 
        {
            get { return apellido; }
            set { apellido = value; OnPropertyChanged("Apellido"); }
        }

        public int Edad 
        {
            get { return edad; }
            set { edad = value; OnPropertyChanged("Edad"); }
        }

        // Constructor
        public Amigo(string n, string a, int e)
        {
            Nombre = n;
            Apellido = a;
            Edad = e;
        }

        // Método que lanza el evento PropertyChanged cuando se cambia el valor de cualquier propiedad
        void OnPropertyChanged(String propertyname)
        {
            if (PropertyChanged != null)
                PropertyChanged(this, new PropertyChangedEventArgs(propertyname));
        }
    }
}
