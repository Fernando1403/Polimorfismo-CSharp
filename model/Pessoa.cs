using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Polimorfismo.model
{
    internal class Pessoa
    {
        private string _nome;
        private string _cpf;
        private string _celular;

        public string Nome 
        { 
            get { return _nome; }
            set { _nome = value; }
        }

        public string Cpf
        {
            get { return _cpf; }
            set { _cpf = value; }
        }

        public string Celular
        {
            get { return _celular; }
            set { _celular = value; }
        }

        //metodos
        public void Cadastrar(string nome, string cpf, string celular)
        {
            Nome = nome;
            Cpf = cpf;
            Celular = celular;
        }

        public virtual string ExibirInformacoes()
        {
            return PessoaInfoFormat.FormatarInformacoes(Nome, Cpf, Celular);
        }

        //classe privada
        private static class PessoaInfoFormat
        {
            public static string FormatarInformacoes(string nome, string cpf, string celular)
            {
                return $"Nome: {nome}\n" +
                        $"CPF: {cpf}\n" +
                        $"Celular: {celular}";
            }
        }
    }
}
