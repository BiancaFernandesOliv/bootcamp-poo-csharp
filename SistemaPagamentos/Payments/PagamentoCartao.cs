using SistemaPagamentos.Interfaces;

namespace SistemaPagamentos.Payments {
    public class PagamentoCartao : FormaPagamento {

        public override string Nome => "Cartão de crédito";

        public override decimal CalcularValorFinal(decimal valor) {

            valor += valor * 0.03m;

            return valor;
        }
    }
}
