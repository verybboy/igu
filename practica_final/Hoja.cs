using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.ObjectModel;

using System.ComponentModel;

namespace practica_final
{
    public class Hoja : INotifyPropertyChanged //Sirve para notificar las modificaciones del objeto
    {
        public event PropertyChangedEventHandler PropertyChanged; //Evento que avisa cuando las propiedades del objeto cambian
        private string nombre; //Aquí se almacena el nombre, lo necesitamos declarar porque definimos el set y el get

        public String Nombre //Propiedad
        {
            get { return nombre; }
            set
            {
                nombre = value; //Value hace referencia a lo que pasamos en el Hoja.Nombre(value)
                OnPropertyChanged("Nombre");
            }
        }
        public ObservableCollection<Punto> Puntos { get; set; } //Propiedad de la colección de puntos

        public Hoja(string nombre) //Constructor
        {
            Nombre = nombre;
            Puntos = new ObservableCollection<Punto>();
        }

        void OnPropertyChanged(string propertyname) //Le pasamos el nombre de la propiedad modificada
        {
            if(PropertyChanged != null) //Comprueba si hay gestores suscritos al evento
            {
                PropertyChanged(this, new PropertyChangedEventArgs(propertyname)); //this (El objeto Hoja que notifica el cambio) | Y la información sobre la propiedad modificada
            }
        }
    }
}
