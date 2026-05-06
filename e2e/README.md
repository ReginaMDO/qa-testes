# MinhasFinanças - Testes E2E (Playwright)

Testes End-to-End do sistema MinhasFinanças utilizando **Playwright** com **Page Object Model (POM)**.

## 📁 Estrutura

```
tests/e2e/
├── tests/
│   ├── pages/
│   │   ├── FeatureCategorias.page.ts    # Page object para gerenciar categorias
│   │   ├── FeaturePessoas.page.ts       # Page object para gerenciar pessoas
│   │   ├── FeatureTotais.page.ts        # Page object para visualizar totais
│   │   └── FeatureTransacoes.page.ts    # Page object para gerenciar transações
│   ├── categorias.spec.ts               # Testes de categorias
│   ├── pessoas.spec.ts                  # Testes de pessoas
│   ├── relatorios.spec.ts               # Testes de relatórios/totais
│   └── transacoes.spec.ts               # Testes de transações
├── playwright.config.ts
├── package.json
└── tsconfig.json
```

## 🚀 Como Executar

### Instalação
```bash
cd tests/e2e
npm install
```

### Rodar todos os testes
```bash
npm test
```

### Rodar com UI interativa
```bash
npm run test:ui
```

### Rodar com navegador visível
```bash
npm run test:headed
```

### Modo debug
```bash
npm run test:debug
```

### Gerar código (Codegen)
```bash
npm run codegen
```

## 📊 Testes Implementados

### 👤 Pessoas
- ✅ Criar pessoa com sucesso
- ❌ Exigir nome
- ❌ Exigir data de nascimento
- ❌ Validar tamanho máximo do nome
- 🔄 Cancelar criação
- ✅ Listar pessoa após criação

### 💳 Transações
- ✅ Criar transação com dados válidos
- ❌ Exigir descrição
- ❌ Validar valor positivo
- ❌ Exigir categoria
- ❌ Exigir pessoa
- ⚠️ Impedir menor registrar receita
- 🔄 Cancelar criação
- ✅ Criar múltiplas transações

### 📊 Totais
- ✅ Exibir seção de totais
- ✅ Exibir receitas
- ✅ Exibir despesas
- ✅ Exibir saldo
- ✅ Carregar totais automaticamente

### 🔗 Fluxos Completos
- ✅ Criar Pessoa → Transação → Ver Totais
- ✅ Múltiplas transações de mesma pessoa
- ✅ Validação de regra de menor (receita bloqueada)
- ✅ Validação de dados inválidos
- ✅ Navegação entre páginas

## 🏗️ Padrão Page Object Model

Cada página possui sua classe com:
- **Métodos de navegação**: `navigate()`
- **Métodos de interação**: `clickNovaPessoa()`, `preencherNome()`, etc.
- **Métodos de verificação**: `verificarSucesso()`, `verificarErro*()`, etc.
- **Métodos compostos**: `criarPessoaCompleta()`, `criarTransacaoCompleta()`, etc.

### Exemplo de uso:
```typescript
const pessoasPage = new PessoasPage(page);
await pessoasPage.navigate();
await pessoasPage.clickNovaPessoa();
await pessoasPage.preencherNome('João Silva');
await pessoasPage.preencherDataNascimento('1990-05-15');
await pessoasPage.salvar();

const sucesso = await pessoasPage.verificarSucesso();
expect(sucesso).toBeTruthy();
```

## 🎯 Regras de Negócio Testadas

1. **Menor de 18 anos não pode registrar receita** ✅
2. **Categoria só permite transações do tipo compatível** ✅
3. **Validação de campos obrigatórios** ✅
4. **Validação de tamanho de strings** ✅
5. **Validação de valores positivos** ✅

## 📝 Configuração

O arquivo `playwright.config.ts` está configurado para:
- Executar em 1 navegador: Chrome
- Tirar screenshots apenas em falhas
- Registrar traces para debugging
- Subir automaticamente o frontend via `npm run dev` na pasta `web/`
- Reusar servidor existente (dev mode)
- Reportar resultados em HTML

## 🐛 Troubleshooting

Se os testes falharem:
1. Verifique se a API está rodando em `http://localhost:5000`
2. O frontend em `http://localhost:5173` é iniciado automaticamente pelo Playwright (`webServer`)
3. Se necessário, instale os browsers do Playwright: `npx playwright install`
4. Veja os logs detalhados: `npm run test:debug`
5. Se a API não estiver em `http://localhost:5000`, configure `VITE_API_URL` antes de rodar os testes
