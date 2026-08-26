public class Cliente {

    public string Nome { get; private set; }
    public string CPF { get; }

    public Cliente(string nome, string cpf) {

        if (string.IsNullOrWhiteSpace(nome)) throw new ArgumentException("Nome é inválido");

        if (string.IsNullOrWhiteSpace(cpf) || cpf.Length != 11) throw new ArgumentException("CPF é inválido");

        Nome = nome;
        CPF = cpf;
    }

    public void AlterarNome(string novoNome) {
        if (string.IsNullOrWhiteSpace(novoNome)) throw new ArgumentException("Nome é inválido");

        Nome = novoNome;
    }
}

