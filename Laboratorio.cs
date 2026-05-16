using System;
using System.Collections.Generic;

namespace ProyectoMonitoreo
{
    class Laboratorio
    {
        private string nombre;
        private string ubicacion;

        public List<Computadora> Computadoras { get; set; }

        public string Nombre
        {
            get { return nombre; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new Exception("El nombre no puede estar vacío");

                nombre = value;
            }
        }

        public string Ubicacion
        {
            get { return ubicacion; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new Exception("La ubicación no puede estar vacía");

                ubicacion = value;
            }
        }

        public Laboratorio(string nombre, string ubicacion)
        {
            Nombre = nombre;
            Ubicacion = ubicacion;
            Computadoras = new List<Computadora>();
        }
    }
}