using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;

namespace EnlaceSIN_INotifyPropertyChanged
{
    public class Amigo : INotifyPropertyChanged
    {
        //Atributos (¿espejo?)
        private string nombre;
        private string apellido;
        private int edad;
        // Propiedades
        public string Nombre
        {
            get { return nombre; }
            set
            {
                nombre = value; //Lo que recibe el set (set(value)) lo añade a nombre
                OnPropertyChanged("Nombre");
            }
        } 
        public string Apellido
        {
            get { return apellido; }
            set
            {
                apellido = value;
                OnPropertyChanged("Apellido");
            }
        }
        public int Edad
        {
            get { return edad; }
            set
            {
                edad = value;
                OnPropertyChanged("Edad");
            }
        }

        public event PropertyChangedEventHandler PropertyChanged; //Interfaz

        // Constructor
        public Amigo(string n, string a, int e)
        {
            Nombre = n;
            Apellido = a;
            Edad = e;
        }

        protected void OnPropertyChanged(string propiedad) //Lanza ordenadamente el evento
        {
            if(PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(propiedad)); //El "this" es la clase desde la que se instancia, en este caso Amigo
            }

            //PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propiedad)); //El "this" es la clase desde la que se instancia, en este caso Amigo
        }
    }
}
