# Acordo da Equipa
## Torneio Lusíada de Debates 2027

- **Disciplina:** Programação II
- **Trabalho:** TP01 — Caso B
- **Grupo:** 01 · **Turma:** 2º Ano de Informática · **Turno:** Diurno
- **Tecnologia:** C# (.NET 8)
- **Repositório:** https://github.com/kelson-J/prog2-tp01-grupo01-casoB
- **Prazo de entrega:** 10/01/2027, às 23h59

## 1. Constituição da equipa

| Módulo | Nome | Utilizador GitHub |
|--------|------|-------------------|
| M1 | José Alberto | isaacalberto491-droid |
| M2 | Nadja Coelho | nadjacoelho783-beep |
| M3 | Kelson Ngando | kelson-J |

## 2. Divisão de responsabilidades

**M1 — José Alberto**
- Classes `Pessoa`, `Orador` e `Juiz`
- Método `CarregarDadosDeTeste()`

**M2 — Nadja Coelho**
- Classe `Equipa`
- `EquipaCompletaException` e `OradorDuplicadoException`

**M3 — Kelson Ngando**
- Classe `Debate`
- `ResultadoInvalidoException`
- Actualização dos pontos, marcados e sofridos
- Classificação geral do torneio

**Responsabilidades conjuntas**
- `Program.cs` e menu principal (cada um faz as opções do seu módulo)
- Integração dos módulos
- Definição e aprovação das decisões técnicas
- `CompeticaoException` e base da classe `Torneio`

## 3. Nomes das classes e métodos

| Classe e construtor | Métodos públicos |
|---------------------|------------------|
| `Pessoa(string nome, int idade)` | `Funcao()`, `ToString()` |
| `Orador(string nome, int idade, int numero, string curso)` | `Funcao()` |
| `Juiz(string nome, int idade, string instituicao)` | `Funcao()` |
| `Equipa(string nome)` | `AdicionarMembro(Orador orador)`, `RegistarResultado(int marcados, int sofridos)` |
| `Debate(Equipa equipaCasa, Equipa equipaVisitante, Juiz juiz, int pontosCasa, int pontosVisitante)` | — |
| `Torneio()` | `RegistarEquipa(Equipa equipa)`, `RegistarJuiz(Juiz juiz)`, `RegistarDebate(Debate debate)`, `ObterClassificacao()`, `ListarPessoas()`, `CarregarDadosDeTeste()` |

Excepções (todas recebem `string mensagem`): `CompeticaoException : Exception`; `EquipaCompletaException`, `OradorDuplicadoException` e `ResultadoInvalidoException` derivam de `CompeticaoException`.

## 4. Organização e convenções

- Respeitar a estrutura de pastas do projecto
- Uma classe por ficheiro; um método não tem ficheiro próprio
- Nomes em português, sem acentos
- PascalCase para classes, métodos e propriedades; camelCase para variáveis e parâmetros
- Atributos encapsulados, sem `set` público
- `Console` apenas em `Program.cs`

## 5. Desenvolvimento e colaboração

- Cada membro desenvolve e testa o seu módulo
- Cada membro faz commits pela sua conta: pelo menos 3, em 2 semanas diferentes
- Mensagem do commit: `[M1]`, `[M2]` ou `[M3]`, seguida da descrição
- Fazer `git pull` antes de trabalhar e antes do `git push`
- Todos respeitam as decisões técnicas acordadas
- Alterações que afectem outros módulos são discutidas entre os três
- O código é partilhado no repositório GitHub do grupo e integrado em conjunto
ing()

## Regras de convivência
- Ninguém altera o código de um colega sem o avisar.
