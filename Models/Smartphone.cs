using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Text.RegularExpressions;

namespace AbstraindoCelular.Models
{
    public abstract class Smartphone
    {
        public Smartphone(string numero, string modelo, string imei, int memoria)
        {
            Numero = numero;
            Modelo = modelo;
            Imei = imei;
            Memoria = memoria;
        }

        protected string _numero;
        protected string _modelo;
        protected string _imei;
        protected int _memoria;

        public string Numero
        {
            get => _numero;
            set
            {
                value = Regex.Replace(value, @"\D", "");

                if (value.Length < 10 || value.Length > 11)
                {
                    throw new ArgumentException("Número inválido.");
                }

                // Insere o 9 após o DDD
                if (value.Length == 10)
                {
                    value = value.Insert(2, "9");
                }

                // Formata no padrão (XX) 9XXXX-XXXX
                if (value.Length == 11 && value[2] == '9')
                {
                    value = Regex.Replace(value, @"(\d{2})(\d{5})(\d{4})", "($1) $2-$3");
                }
                else
                {
                    throw new ArgumentException("Número inválido.");
                }

                _numero = value;
            }
        }
        public string Modelo
        {
            get => _modelo;
            set => _modelo = value;
        }
        public string Imei
        {
            get => _imei;
            set => _imei = value;
        }
        public int Memoria
        {
            get => _memoria;
            set => _memoria = value;
        }

        public void Ligar()
        {
            Console.WriteLine($"Ligando ...");
        }

        public void ReceberLigacao()
        {
            Console.WriteLine("Recebendo ligação...");
        }

        public abstract void InstalarAplicativo(string nomeApp);
    }
}