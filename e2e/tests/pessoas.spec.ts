import { test } from '@playwright/test';
import { Pessoas } from './pages/FeaturePessoas.page';
import pessoasData from '../data/pessoas.json';

test.describe('Pessoas', () => {
  test.beforeEach(async ({ page }) => {
    const pessoas = new Pessoas(page);
    await pessoas.navigate();
  });

  test('Cadastrar nova pessoa', async ({ page }) => {
    const pessoas = new Pessoas(page);
    await pessoas.clickPessoasLink();
    await pessoas.clicarBotaoAdicionarPessoa();
    await pessoas.preencherFormulario(pessoasData.pessoaPadrao.nome, pessoasData.pessoaPadrao.dataNascimento);
    await pessoas.clicarBotaoSalvar();
    await pessoas.validarCadastroDePessoa(pessoasData.pessoaPadrao.nome, pessoasData.pessoaPadrao.dataNascimento, pessoasData.pessoaPadrao.idade);
  });

  test('Editar dados de uma pessoa', async ({ page }) => {
    const pessoas = new Pessoas(page);
    await pessoas.clickPessoasLink();
    await pessoas.clicarBotaoEditar();
    await pessoas.preencherFormulario(pessoasData.pessoaParaEditar.nome, pessoasData.pessoaParaEditar.dataNascimento);
    await pessoas.clicarBotaoSalvar();
    await pessoas.validarEdicaoPessoa(pessoasData.pessoaParaEditar.nome, pessoasData.pessoaParaEditar.dataNascimento, pessoasData.pessoaParaEditar.idade);
  });

  test('Excluir uma pessoa', async ({ page }) => {
    const pessoas = new Pessoas(page);
    await pessoas.clickPessoasLink();
    await pessoas.clicarBotaoDeletar();
    await pessoas.confirmarExclusao();
    await pessoas.validarExclusaoPessoa(pessoasData.pessoaParaEditar.nome);
  });

});
