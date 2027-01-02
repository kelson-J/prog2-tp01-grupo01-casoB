// Juiz
public class Juiz : Pessoa
{
    public string Instituicao { get; }

    public Juiz(string nome, int idade, string instituicao) : base(nome, idade)
    {
        if(string.IsNullOrWhiteSpace(Instituicao)) throw new CompeticaoException("Instituicao Obrigatória.");
        Instituicao= instituicao.Trim();
    }
    public override string Funcao() =>"Juiz";
    public override string ToString() => $"[Juiz] ({Idade} anos) - Instituicao: {Instituicao}";
  
}
