namespace SistemaPagamentos.Interfaces {
    public abstract class FormaPagamento {

        public abstract decimal CalcularValorFinal(decimal valor);
    }
}
