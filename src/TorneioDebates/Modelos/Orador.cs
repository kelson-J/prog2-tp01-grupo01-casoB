 // Orador
   public class Orador : Pessoa
{
    public int Numero { get; }
    public string Curso { get; }

    public Orador(string nome, int idade, int numero, string curso) : base(nome, idade)
    {
        if (numero < 1 || numero > 99) throw new CompeticaoException("Numero deve ser 1 a 99.");
        if(string.IsNullOrWhiteSpace(curso)) throw new CompeticaoException("Curso obrigatorio."); 

        Numero = numero;
        Curso = curso.Trim();  
    }
    public override string Funcao() => "Orador";
   public override string ToString() => $"[Orador # {Numero:D2}] {Nome} ({Idade} anos) - {Curso}";
} 
