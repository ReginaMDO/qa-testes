# Bugs documentados

## BUG-001 — Campo `Data` ausente no retorno de `CreateAsync` de transação

Status: Confirmado

Ao criar uma transação via `POST /api/v1/transacoes`, o campo `Data` está ausente no DTO de retorno. O valor salvo no banco está correto, mas a resposta do `POST` retorna `0001-01-01T00:00:00`.

---

## BUG-002 — `InvalidOperationException` não tratada em `TransacoesController`

Status: Confirmado pelo comportamento observado na integração

O controller só captura `ArgumentException` em `TransacoesController.Create`, deixando `InvalidOperationException` (lançada pelas regras de domínio em vários cenários) sem tratamento explícito, o que pode resultar em **500** em vez de **400**.

Os testes de integração `TransacaoIntegrationTests` aceitam **400 ou 500** nesses cenários até o contrato HTTP ser corrigido na aplicação.

---

## BUG-003 — Tabela de visualização de transações não exibe categoria e pessoa

Status: Confirmado

Na tabela de visualização das transações, os campos categoria e pessoa não são exibidos, apesar de estarem presentes nos dados.

Correção sugerida: verificar o mapeamento e renderização no frontend para incluir categoria e pessoa na tabela.

---

## BUG-004 — Cadastro de pessoa permite menores de idade e data de nascimento atual

Status: Confirmado

É possível cadastrar uma pessoa menor de idade e até usar a data atual como data de nascimento, o que viola as regras de negócio.

Correção sugerida: implementar validação na API para verificar idade mínima (18 anos) e impedir data de nascimento futura ou atual.