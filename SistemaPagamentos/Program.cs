using SistemaPagamentos.Interfaces;
using SistemaPagamentos.Payments;

List<Venda> vendas = new List<Venda>();

bool continuar = true;

Console.WriteLine("\n================================");
Console.WriteLine("        SISTEMA DE VENDAS");
Console.WriteLine("================================");

Console.WriteLine("\n1 - Cadastrar venda");
Console.WriteLine("2 - Listar vendas");
Console.WriteLine("3 - Realizar pagamento");
Console.WriteLine("0 - Sair");
Console.WriteLine("\n================================");

while (continuar) {
    Console.Write("\nDigite uma opção: ");
    if (!int.TryParse(Console.ReadLine(), out int opcao)) {
        Console.WriteLine("Digite uma opção válida!");
        continue;
    }

    switch (opcao) {
        case 1:
            CadastrarVenda();
            break;
        case 2:
            ListarVendas();
            break;
        case 3:
            RealizarPagamento(vendas);
            break;
        case 0:
            Console.WriteLine("Sistema encerrado.");
            continuar = false;
            break;
        default:
            Console.WriteLine("Digite uma opção válida!");
            break;
    }
}

void CadastrarVenda() {

    Console.WriteLine("\n======= CADASTRAR VENDA ========");

    bool numeroValido = false;
    int numeroVenda = 0;

    while (!numeroValido) {
        Console.Write("\nInforme o número da venda: ");
        if (!int.TryParse(Console.ReadLine(), out numeroVenda) || numeroVenda <= 0) {
            Console.WriteLine("Número da venda informado é inválido! Digite novamente.");
        }
        else {
            numeroValido = true;
        }
    }

    bool nomeValido = false;
    string nome = "";

    while (!nomeValido) {
        Console.Write("Informe o nome do cliente: ");
        nome = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(nome)) {
            Console.WriteLine("Nome informado é inválido! Digite novamente.");
        }
        else {
            nomeValido = true;
        }
    }

    bool cpfValido = false;
    string cpf = "";

    while (!cpfValido) {
        Console.Write("Informe o CPF do cliente: ");
        cpf = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(cpf) || cpf.Length != 11) {
            Console.WriteLine("CPF informado é inválido! Digite novamente.");
        }
        else {
            cpfValido = true;
        }
    }

    Cliente cliente = new Cliente(nome, cpf);

    bool valorValido = false;
    decimal valorCompra = 0;

    while (!valorValido) {

        Console.Write("Informe o valor da compra: ");
        if (!decimal.TryParse(Console.ReadLine(), out valorCompra) || valorCompra <= 0) {
            Console.WriteLine("Valor informado é inválido! Digite novamente.");
        }
        else {
            valorValido = true;
        }
    }

    try {
        Venda venda = new Venda(numeroVenda, cliente, valorCompra);

        vendas.Add(venda);

        Console.WriteLine("Venda cadastrada com sucesso!");
    }
    catch (Exception ex) {
        Console.WriteLine(ex.Message);
    }
}

void ListarVendas() {

    Console.WriteLine("\n=========== VENDAS =============");

    foreach (var venda in vendas) {
        Console.WriteLine($"\nVenda: {venda.Numero}");
        Console.WriteLine($"Cliente: {venda.Cliente.Nome.ToUpper()}");
        Console.WriteLine($"Valor original: {venda.ValorCompra:C2}");
        Console.WriteLine($"Situação: {venda.Situacao}");

        if (venda.Situacao == SituacaoVenda.Pago) {
            Console.WriteLine($"Forma de pagamento: {venda.FormaPagamento.Nome}");
            Console.WriteLine($"Valor final: {venda.ValorFinal:C2}");
        }
    }
}

void RealizarPagamento(List<Venda> vendas) {

    Console.WriteLine("\n====== REALIZAR PAGAMENTO ======");

    Console.Write("\nInforme o número da venda: ");
    if (!int.TryParse(Console.ReadLine(), out int numeroVenda)) {
        Console.WriteLine("Número da venda inválido.");
        return;
    }

    var venda = vendas.FirstOrDefault(x => x.Numero == numeroVenda);
    if (venda == null) {
        Console.WriteLine("Venda não encontrada");
        return;
    }

    if (venda.Situacao == SituacaoVenda.Pago) {
        Console.WriteLine("O pagamento dessa venda já foi realizado.");
        return;
    }

    Console.WriteLine("Informe a forma de pagamento:");
    Console.WriteLine("1 - Pix \n2 - Cartão de crédito \n3 - Dinheiro");

    bool formaPagamentoValida = false;
    FormaPagamento formaPagamento;

    while (!formaPagamentoValida) {

        Console.Write("\nDigite uma opção: ");
        if (!int.TryParse(Console.ReadLine(), out int opcao)) {
            Console.WriteLine("Digite uma opção válida!");
            continue;
        }

        switch (opcao) {
            case 1:
                formaPagamento = new PagamentoPix();
                formaPagamentoValida = true;
                break;
            case 2:
                formaPagamento = new PagamentoCartao();
                formaPagamentoValida = true;
                break;
            case 3:
                formaPagamento = new PagamentoDinheiro();
                formaPagamentoValida = true;
                break;
            default:
                Console.WriteLine("Informe uma forma de pagamento válida.");
                return;
        }

        venda.RealizarPagamento(formaPagamento);

        Console.WriteLine($"Pagamento em {formaPagamento.Nome} no valor de {venda.ValorFinal:C2} realizado com sucesso!");
    }
}