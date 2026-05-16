using System;

namespace ProyectoMonitoreo
{
    class ModeloPc
    {
        private string marca;
        private string modelo;
        private string procesador;
        private int ramGB;

        public string Marca
        {
            get { return marca; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new Exception("Marca inválida");

                marca = value;
            }
        }

        public string Modelo
        {
            get { return modelo; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new Exception("Modelo inválido");

                modelo = value;
            }
        }

        public string Procesador
        {
            get { return procesador; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new Exception("Procesador inválido");

                procesador = value;
            }
        }

        public int RamGB
        {
            get { return ramGB; }
            set
            {
                if (value <= 0)
                    throw new Exception("RAM inválida");

                ramGB = value;
            }
        }

        public ModeloPc(string marca, string modelo, string procesador, int ramGB)
        {
            Marca = marca;
            Modelo = modelo;
            Procesador = procesador;
            RamGB = ramGB;
        }
    }
}