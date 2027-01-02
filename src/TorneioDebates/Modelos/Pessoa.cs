// Pessoa

public class Pessoa
{
    public string Nome { get; }
    public int Idade { get; }
    public Pessoa(string nome, int idade)
    {
        if(string.IsNullOrWhiteSpace(nome)) throw new CompeticaoException("Nome obrigatorio.");
        if(idade < 0 || idade >120) throw new CompeticaoException("Idade invalida.");
        Nome = nome.Trim();
        Idade = idade;
    }
    public virtual string Funcao() => "Participante";
    public override string ToString() => $"{Funcao()}: {Nome} ({Idade} anos)";
}