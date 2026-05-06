import { test } from '@playwright/test';
import { Pessoas } from './pages/FeaturePessoas.page';
import { Categorias } from './pages/FeatureCategorias.page';
import categoriasData from '../data/categorias.json';

test.describe('Categorias', () => {
  test.beforeEach(async ({ page }) => {
    const categorias = new Categorias(page);
    await categorias.navigate();
  });

  test('Adicionar uma categoria', async ({ page }) => {
    const pessoas = new Pessoas(page);
    const categorias = new Categorias(page);
    await categorias.clickCategoriasLink();
    await categorias.clicarBotaoAdicionarCategoria();
    await categorias.preencherFormulario(categoriasData.categorias.descricao, categoriasData.categorias.finalidade);
    await pessoas.clicarBotaoSalvar();
    await categorias.validarCadastroDeCategoria(categoriasData.categorias.descricao, categoriasData.categorias.finalidade);
  });

});
