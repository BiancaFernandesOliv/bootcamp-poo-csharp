using SistemaPagamentos.Interfaces;

public class Venda {
    public int Numero { get; private set; }
    public Cliente Cliente { get; private set; }
    public decimal ValorCompra { get; private set; }
    public SituacaoVenda Situacao { get; private set; }
    public FormaPagamento FormaPagamento { get; private set; }
    public decimal ValorFinal { get; private set; }


    public Venda(int numero, Cliente cliente, decimal valorCompra) {
        if (numero <= 0) throw new ArgumentException("Número da venda é inválido");

        if (cliente == null) throw new ArgumentNullException("O cliente deve ser informado.");

        if (valorCompra <= 0) throw new ArgumentException("Valor da compra é inválido");

        Numero = numero;
        Cliente = cliente;
        ValorCompra = valorCompra;
        Situacao = SituacaoVenda.Pendente;
    }

    public void RealizarPagamento(FormaPagamento formaPagamento) {

        if (Situacao == SituacaoVenda.Pago) throw new InvalidOperationException("O pagamento dessa venda já foi realizado.");

        if (formaPagamento == null) throw new ArgumentNullException(nameof(formaPagamento));

        FormaPagamento = formaPagamento;

        ValorFinal = formaPagamento.CalcularValorFinal(ValorCompra);

        Situacao = SituacaoVenda.Pago;
    }
}
