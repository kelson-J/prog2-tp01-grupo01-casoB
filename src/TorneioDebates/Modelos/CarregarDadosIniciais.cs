 public void CarregarDadosDeTeste()
    {
        Equipa e1 = new("Informatica 2.o Ano");
        e1.AdicionarMembro(new Orador("Carlos",20, 1, "Informatica"));
        e1.AdicionarMembro(new Orador("Sansa",19, 4, "Informatica"));

         Equipa e2 = new("Direito 3.o Ano");
        e2.AdicionarMembro(new Orador("Tiago",21, 2, "Direito"));
        e2.AdicionarMembro(new Orador("Sansa",19, 4, "Direito"));

        Equipa e3 = new("Gestao 1.o Ano");
        e3.AdicionarMembro(new Orador("Marta",22, 3, "Gestao"));
        e3.AdicionarMembro(new Orador("Ines",18, 6, "Gestao"));

        _equipas.AddRange(new[] {e1, e2, e3 });
    }
