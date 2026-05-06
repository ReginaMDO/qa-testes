import { expect, Page } from '@playwright/test';
import { EnvConfig } from '../../config/EnvConfig';

export class Categorias {
  private readonly page: Page;
  private readonly categoriasLink;
  private readonly tituloCategorias;
  private readonly botaoAdicionarCategoria;
  private readonly descricao;
  private readonly finalidade;
  private readonly mensagemDeCadastroComSucesso;

  constructor(page: Page) {
    this.page = page;
    this.categoriasLink = page.getByRole('link', { name: 'Categorias' });
    this.tituloCategorias = page.getByRole('heading', { name: 'Categorias' });
    this.botaoAdicionarCategoria = page.getByRole('button', { name: 'Adicionar Categoria' });
    this.descricao = page.locator('#descricao');
    this.finalidade = page.locator('#finalidade');
    this.mensagemDeCadastroComSucesso = page.getByText('Categoria salva com sucesso!');
  }

  async navigate() {
    await this.page.goto(EnvConfig.urlBase);
  }

  async clickCategoriasLink() {
    await this.categoriasLink.first().click();
    await expect(this.tituloCategorias).toBeVisible();
  }

  async clicarBotaoAdicionarCategoria() {
    await this.botaoAdicionarCategoria.click();
  }

  async preencherFormulario(descricao: string, finalidade: string) {
    await this.descricao.fill(descricao);
    await this.finalidade.selectOption(finalidade);
  }

  async validarCadastroDeCategoria(descricao: string, finalidade: string) {
    await expect(this.mensagemDeCadastroComSucesso).toBeVisible();
    const linha = this.page.locator('tr', {has: this.page.getByText(descricao)}).first();
    await expect(linha).toBeVisible();
    await expect(linha.locator('td').nth(0)).toHaveText(descricao);
    await expect(linha.locator('td').nth(1)).toHaveText(finalidade);
  }

}
