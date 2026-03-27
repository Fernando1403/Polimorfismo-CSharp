using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Polimorfismo.model
{
    internal class Cliente : Pessoa
    {
        public DateOnly DataUltCompra {  get; set; }

        public void Cadastrar(string nome, string cpf, string celular, DateOnly dataUltCompra)
        {
            base.Cadastrar(nome, cpf, celular);
            DataUltCompra = dataUltCompra;
        }

        //polimorfismo
        public override string ExibirInformacoes()
        {
            return base.ExibirInformacoes() + "\n Data da ultima compra: " + DataUltCompra;
        }
    }
}
