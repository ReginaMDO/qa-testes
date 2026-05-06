# Pirâmide de testes — Minhas Finanças

Este diretório cobre o escopo do teste técnico: **unitários (.NET)**, **integração (API HTTP)** e **front (Vitest + Playwright)**, com **bugs documentados** em `docs/bugs.md`.

## Regras do desafio

- **Não alterar código da aplicação** (`api/`, `web/`): falhas vão para `docs/*.md` e/ou testes que reproduzem o comportamento.

## Onde está cada camada

| Camada | Pasta | Tecnologia |
|--------|--------|------------|
| Unitários | `tests/backend/MinhasFinancas.UnitTests` | xUnit, Moq, FluentAssertions |
| Integração | `tests/backend/MinhasFinancas.IntegrationTests` | xUnit, WebApplicationFactory, HttpClient |
| UI (componentes) | `tests/frontend` | Vitest, Testing Library |
| E2E | `tests/e2e` | Playwright |

Foco das regras de negócio cobertas nos testes citados no enunciado: **menor sem receita**, **categoria compatível com tipo de transação**, **totais por pessoa**, **cascata ao excluir pessoa** (integração), além de CRUD básico em API (pessoa/categoria/transação).

## Como executar

### Backend

Na raiz do repositório (ou com caminhos ajustados):

```bash
dotnet test tests/backend/MinhasFinancas.UnitTests/MinhasFinancas.UnitTests.csproj
dotnet test tests/backend/MinhasFinancas.IntegrationTests/MinhasFinancas.IntegrationTests.csproj
```

Os testes de integração sobem a API via `WebApplicationFactory`, substituem o SQLite por arquivo SQLite temporário, usam ambiente **`Testing`** (sem seed do `Program.cs`) e chamam **`EnsureCreated()`** para criar o esquema.

### E2E (Playwright)

```bash
cd tests/e2e
npm ci
npx playwright install
npm test
```

Observação: o Playwright sobe automaticamente o frontend (`web/`) via `webServer`; para os testes passarem, a API deve estar disponível em `http://localhost:5000` (ou configure `VITE_API_URL`).

### UI (Vitest)

Testes unitários de componentes React em ambiente `jsdom` (não requer frontend rodando).

```bash
cd tests/frontend
npm ci
npm test
```

## Bugs Encontrados (Resumo)

Detalhamento completo em `docs/bugs.md`.

- Regra: resposta de criação de transação deve refletir os dados enviados
	- BUG-001: campo `Data` ausente/incorreto no retorno de `CreateAsync`.

- Regra: falhas de negócio devem retornar contrato HTTP consistente (4xx)
	- BUG-002: `InvalidOperationException` pode escapar sem tratamento explícito e resultar em `500`.

- Regra: exibição correta dos dados no frontend
	- BUG-003: tabela de transações não exibe categoria e pessoa.

- Regra: validação de pessoa (idade/data)
	- BUG-004: cadastro permite menor de idade e data de nascimento atual.

## Observação de Entrega

- Este workspace contém aplicação + testes para desenvolvimento local.
- Para aderir ao enunciado de entrega, o repositório final deve conter apenas a pasta `tests/` (incluindo `docs/*.md` e arquivos necessários para execução dos testes).

## Justificativas das escolhas de testes

- **Estrutura da pirâmide**: Seguimos a pirâmide clássica (unitários > integração > E2E) para balancear velocidade, confiabilidade e cobertura. Unitários focam em lógica isolada (ex.: validações de domínio), integração testa contratos da API, E2E valida fluxos completos do usuário, UI testa componentes isoladamente.
- **Backend (xUnit)**: Escolhido por ser nativo do .NET, suportar paralelização e integração com ferramentas como Moq para mocks e FluentAssertions para asserts legíveis. Foco em regras de negócio (ex.: menor sem receita, categoria compatível) sem buscar 100% de cobertura, priorizando qualidade.
- **Integração (WebApplicationFactory)**: Usa SQLite temporário para isolamento, testa CRUD e regras como cascata de exclusão. Evita dependências externas, garantindo testes rápidos e determinísticos.
- **UI (Vitest)**: Framework moderno para testes em Vite/React, com Testing Library para simular interações do usuário. Configurado em `tests/frontend/` com package.json próprio, alias para `web/src/`. Foca em componentes simples (ex.: LoadingSpinner), validando renderização e acessibilidade.
- **E2E (Playwright)**: Simula usuário real em navegador, validando UI e integrações. Page Object Model organiza testes, facilitando manutenção. Foca em fluxos críticos (pessoas, transações, totais).
- **Bugs documentados**: Em `docs/bugs.md`, sem alterar código. Foco em falhas de regras (ex.: BUG-001 campo Data ausente, BUG-005 tabela sem categoria/pessoa).
- **Organização**: Testes separados por tipo, com READMEs específicos. Repo final conterá apenas `tests/`, assumindo aplicação fornecida separadamente.
