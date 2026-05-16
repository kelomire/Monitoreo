using System;

namespace ProyectoMonitoreo
{
    class Computadora
    {
        private string nombre;
        private string sistemaOperativo;

        public Laboratorio Laboratorio { get; set; }
        public ModeloPc Modelo { get; set; }

        public string Nombre
        {
            get { return nombre; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new Exception("Nombre inválido");

                nombre = value;
            }
        }

        public string SistemaOperativo
        {
            get { return sistemaOperativo; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new Exception("SO inválido");

                sistemaOperativo = value;
            }
        }

        public Computadora(string nombre,
                            string sistemaOperativo,
                            Laboratorio laboratorio,
                            ModeloPc modelo)
        {
            Nombre = nombre;
            SistemaOperativo = sistemaOperativo;
            Laboratorio = laboratorio;
            Modelo = modelo;
        }
    }
}