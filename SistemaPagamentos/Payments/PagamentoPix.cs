using SistemaPagamentos.Interfaces;

namespace SistemaPagamentos.Payments {
    public class PagamentoPix : FormaPagamento {

        public override decimal CalcularValorFinal(decimal valor) {

            valor -= valor * 0.05m;

            return valor;
        }

    }
}
