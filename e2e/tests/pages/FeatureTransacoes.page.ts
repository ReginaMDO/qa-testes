import { expect, Page } from '@playwright/test';
import { EnvConfig } from '../../config/EnvConfig';

export class Transacoes {
  private readonly page: Page;
  private readonly transacoesLink;
  private readonly tituloTransacoes;
  private readonly botaoAdicionarTransacao;
  private readonly descricao;
  private readonly valor;
  private readonly data;
  private readonly tipo;
  private readonly pessoa;
  private readonly categoria;
  private readonly mensagemDeCadastroComSucesso;

  constructor(page: Page) {
    this.page = page;
    this.transacoesLink = page.getByRole('link', { name: 'Transações' });
    this.tituloTransacoes = page.getByRole('heading', { name: 'Transações' });
    this.botaoAdicionarTransacao = page.getByRole('button', { name: 'Adicionar Transação' });
    this.descricao = page.locator('#descricao');
    this.valor = page.locator('#valor');
    this.data = page.locator('#data');
    this.tipo = page.locator('#tipo');
    this.pessoa = page.locator('#pessoa-select');
    this.categoria = page.locator('#categoria-select');
    this.mensagemDeCadastroComSucesso = page.getByText('Transação salva com sucesso!');
  }

  async navigate() {
    await this.page.goto(EnvConfig.urlBase);
  }

  async clickTransacoesLink() {
    await this.transacoesLink.first().click();
    await expect(this.tituloTransacoes).toBeVisible();
  }

  async clicarBotaoAdicionarTransacao() {
    await this.botaoAdicionarTransacao.click();
  }

  async preencherFormulario(descricao: string, valor: number, data: string, tipo: string, pessoa: string, categoria: string) {
    await this.descricao.fill(descricao);
    await this.valor.fill(valor.toString());
    await this.data.fill(data);
    await this.tipo.selectOption(tipo);
    await this.pessoa.fill(pessoa);
    await this.page.getByRole('option', { name: pessoa }).first().click();
    await this.categoria.fill(categoria);
    await this.page.getByRole('option', { name: categoria }).first().click();
  }

  private formatarDataBR(dataISO: string): string {
    const [ano, mes, dia] = dataISO.split("-");
    return `${dia}/${mes}/${ano}`;
  }

  async validarCadastroDeTransacao(descricao: string, valor: number, data: string, tipo: string, pessoa: string, categoria: string) {
    await expect(this.mensagemDeCadastroComSucesso).toBeVisible();
    const linha = this.page.locator('tr', {has: this.page.getByText(descricao)}).first();
    await expect(linha).toBeVisible();
    const dataFormatada = this.formatarDataBR(data);
    await expect(linha.locator('td').nth(0)).toHaveText(dataFormatada);
    await expect(linha.locator('td').nth(1)).toHaveText(descricao);
    await expect(linha.locator('td').nth(2)).toHaveText(valor.toLocaleString('pt-BR', { style: 'currency', currency: 'BRL' }));
    await expect(linha.locator('td').nth(3)).toHaveText(tipo);
    await expect(linha.locator('td').nth(4)).toHaveText(categoria);
    await expect(linha.locator('td').nth(5)).toHaveText(pessoa);
  }

}
