import { test } from '@playwright/test';
import { Pessoas } from './pages/FeaturePessoas.page';
import { Transacoes } from './pages/FeatureTransacoes.page';
import transacoesData from '../data/transacoes.json';

test.describe('Transações', () => {
  test.beforeEach(async ({ page }) => {
    const transacoes = new Transacoes(page);
    await transacoes.navigate();
  });

  test('Adicionar uma transação', async ({ page }) => {
    const pessoas = new Pessoas(page);
    const transacoes = new Transacoes(page);
    await transacoes.clickTransacoesLink();
    await transacoes.clicarBotaoAdicionarTransacao();
    await transacoes.preencherFormulario(transacoesData.transacaoPadrao.descricao, transacoesData.transacaoPadrao.valor, transacoesData.transacaoPadrao.data, transacoesData.transacaoPadrao.tipo, transacoesData.transacaoPadrao.pessoa, transacoesData.transacaoPadrao.categoria);
    await pessoas.clicarBotaoSalvar();
    await transacoes.validarCadastroDeTransacao(transacoesData.transacaoPadrao.descricao, transacoesData.transacaoPadrao.valor, transacoesData.transacaoPadrao.data, transacoesData.transacaoPadrao.tipo, transacoesData.transacaoPadrao.pessoa, transacoesData.transacaoPadrao.categoria);
  });

});
