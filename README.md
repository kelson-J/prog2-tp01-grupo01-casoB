# Torneio Lusíada de Debates — Grupo 01
PROG II · TP01 · ISPLB 2026/2027 · Caso: B

## Membros e módulos
| Nº | Nome | Turma | Turno | Utilizador GitHub | Módulo |
|----|------|-------|-------|-------------------|--------|
| 1 | José Alberto | 2º Ano Informática | Diurno | isaacalberto491-droid | M1 |
| 2 | Nadja Coelho | 4º Ano Informática | Diurno | nadjacoelho783-beep | M2 |
| 3 | Kelson Ngando | 2º Ano Informática | Diurno | kelson-J | M3 |

## Como executar
    dotnet run --project src/TorneioDebates

## Diagrama de classes
![Diagrama](docs/diagrama-classes.png)

## Funcionalidades
1 Registar equipa · 2 Inscrever orador · 3 Registar juiz · 4 Registar debate · 5 Ver classificação · 6 Listar pessoas · 0 Sair

## Excepções próprias
- EquipaCompletaException: equipa já tem 6 oradores
- OradorDuplicadoException: número de orador repetido na equipa
- ResultadoInvalidoException: pontos fora de 0 a 100
