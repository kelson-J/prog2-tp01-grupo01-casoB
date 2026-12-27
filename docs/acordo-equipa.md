# Acordo da equipa
## Responsáveis
- M1 (Pessoa, Orador, Juiz, CarregarDadosDeTeste):
- M2 (Equipa, EquipaCompletaException, OradorDuplicadoException):
- M3 (Debate, ResultadoInvalidoException, pontos):
- M4 (Torneio, CompeticaoException, Program):

## Nomes públicos
- Equipa.AdicionarMembro(Orador orador)
- Equipa.RegistarResultado(int marcados, int sofridos)
- Torneio.RegistarEquipa(Equipa equipa)
- Torneio.RegistarJuiz(Juiz juiz)
- Torneio.RegistarDebate(Debate debate)
- Torneio.ObterClassificacao()
- Torneio.ListarPessoas()
- Torneio.CarregarDadosDeTeste()

## Classes e construtores
- Pessoa(string nome, int idade)
- Orador(string nome, int idade, int numero, string curso) : Pessoa
- Juiz(string nome, int idade, string instituicao) : Pessoa
- Equipa(string nome)
- Debate(Equipa equipaCasa, Equipa equipaVisitante, Juiz juiz, int pontosCasa, int pontosVisitante)
- Torneio()
- CompeticaoException(string mensagem) : Exception
- EquipaCompletaException(string mensagem) : CompeticaoException
- OradorDuplicadoException(string mensagem) : CompeticaoException
- ResultadoInvalidoException(string mensagem) : CompeticaoException

## Outros métodos públicos
- Pessoa.Funcao() (sobreposto em Orador e Juiz)
- Pessoa.ToString()

## Regras de convivência
- Ninguém altera o código de um colega sem o avisar.
