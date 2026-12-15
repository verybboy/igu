using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pruebas_finales
{
    class Archivo : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;
        private string estado;
        private string nombre;

        public string Nombre
        {
            get
            {
                return nombre;
            }
            set
            {
                nombre = value;
                OnPropertyChanged("Nombre");
            }
        }
        public int Tamanio { get; set; }
        public string Estado
        {
            get
            {
                return estado;
            }
            set
            {
                estado = value;
                OnPropertyChanged("Estado");
            }
        }

        public Archivo(String nombre, int t)
        {
            Tamanio = t;
            Nombre = nombre;
            Estado = "DESCARGANDO";
        }

        void OnPropertyChanged(string propertyName)
        {
            if(PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
            }
        }
    }
}
