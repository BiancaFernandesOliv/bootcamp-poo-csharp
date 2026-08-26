using SistemaPagamentos.Interfaces;

namespace SistemaPagamentos.Payments {
    public class PagamentoDinheiro : FormaPagamento {

        public override decimal CalcularValorFinal(decimal valor) {

            return valor;
        }
    }
}