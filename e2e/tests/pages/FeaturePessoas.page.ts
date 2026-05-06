import { expect, Page } from '@playwright/test';
import { EnvConfig } from '../../config/EnvConfig';

export class Pessoas {
  private readonly page: Page;
  private readonly pessoasLink;
  private readonly tituloPessoas;
  private readonly botaoAdicionarPessoa;
  private readonly nome;
  private readonly dataNascimento;
  private readonly botaoSalvar;
  private readonly mensagemDeCadastroComSucesso;
  private readonly botaoEditar;
  private readonly mensagemDeEdicaoComSucesso;
  private readonly botaoDeletar;
  private readonly botaoConfirmar;

  constructor(page: Page) {
    this.page = page;
    this.pessoasLink = page.getByRole('link', { name: 'Pessoas' });
    this.tituloPessoas = page.getByRole('heading', { name: 'Pessoas' });
    this.botaoAdicionarPessoa = page.getByRole('button', { name: 'Adicionar Pessoa' });
    this.nome = page.locator('#nome');
    this.dataNascimento = page.locator('#dataNascimento');
    this.botaoSalvar = page.getByRole('button', { name: 'Salvar' });
    this.mensagemDeCadastroComSucesso = page.getByText('Pessoa salva com sucesso!');
    this.botaoEditar = page.getByRole('button', { name: 'Editar' });
    this.mensagemDeEdicaoComSucesso = page.getByText('Pessoa atualizada com sucesso!');
    this.botaoDeletar = page.getByRole('button', { name: 'Deletar' });
    this.botaoConfirmar = page.getByRole('button', { name: 'Confirmar' });
  }

  async navigate() {
    await this.page.goto(EnvConfig.urlBase);
  }

  async clickPessoasLink() {
    await this.pessoasLink.click();
    await expect(this.tituloPessoas).toBeVisible();
  }

  async clicarBotaoAdicionarPessoa() {
    await this.botaoAdicionarPessoa.click();
  }

  async preencherFormulario(nome: string, dataNascimento: string) {
    await this.nome.fill(nome);
    await this.dataNascimento.fill(dataNascimento);
  }

  async clicarBotaoSalvar() {
    await this.botaoSalvar.click();
  }

  private formatarDataBR(dataISO: string): string {
    const [ano, mes, dia] = dataISO.split("-");
    return `${dia}/${mes}/${ano}`;
  }

  async validarCadastroDePessoa(nome: string, dataNascimento: string, idade: number) {
    await expect(this.mensagemDeCadastroComSucesso).toBeVisible();
    const linha = this.page.locator('tr', {has: this.page.getByText(nome)}).first();
    await expect(linha).toBeVisible();
    await expect(linha.locator('td').nth(0)).toHaveText(nome);
    await expect(linha.locator('td').nth(2)).toHaveText(idade.toString());
    await expect(linha.locator('td').nth(1)).toHaveText(this.formatarDataBR(dataNascimento));
  }

  async clicarBotaoEditar() {
    await this.botaoEditar.first().click();
  }

  async validarEdicaoPessoa(nome: string, dataNascimento: string, idade: number) {
    await expect(this.mensagemDeEdicaoComSucesso).toBeVisible();
    const linha = this.page.locator('tr', {has: this.page.getByText(nome)}).first();
    await expect(linha).toBeVisible();
    await expect(linha.locator('td').nth(0)).toHaveText(nome);
    await expect(linha.locator('td').nth(2)).toHaveText(idade.toString());
    await expect(linha.locator('td').nth(1)).toHaveText(this.formatarDataBR(dataNascimento));
  }

  async clicarBotaoDeletar() {
    await this.botaoDeletar.first().click();
  }

  async confirmarExclusao() {
    await this.botaoConfirmar.click();
  }

  async validarExclusaoPessoa(nome: string) {
    await expect(this.page.getByText(nome)).not.toBeVisible();
  }

}