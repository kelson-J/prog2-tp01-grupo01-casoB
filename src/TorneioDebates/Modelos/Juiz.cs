// Juiz
public class Juiz : Pessoa
{
    public string Indicacao { get; }

    public Juiz(string nome, int idade, string indicacao) : base(nome, idade)
    {
        if(string.IsNullOrWhiteSpace(indicacao)) throw new CompeticaoException("Indicacao obrigatorio.");
        Indicacao = indicacao.Trim();
    }
    public override string Funcao() =>"Juiz";
    public override string ToString() => $"[Juiz] ({Idade} anos) - Indicacao: {Indicacao}";
  
}
