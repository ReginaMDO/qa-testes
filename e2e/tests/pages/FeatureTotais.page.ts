import { expect, Page } from '@playwright/test';
import { EnvConfig } from '../../config/EnvConfig';

export class Totais {
  private readonly page: Page;
  private readonly relatóriosLink;
  private readonly tituloRelatórios;
  private readonly botaoTotais;

  constructor(page: Page) {
    this.page = page;
    this.relatóriosLink = page.getByRole('link', { name: 'Relatórios' });
    this.tituloRelatórios = page.getByRole('heading', { name: 'Totais por pessoa' });
    this.botaoTotais = page.getByRole('button', { name: '3' });
  }

  async navigate() {
    await this.page.goto(EnvConfig.urlBase);
  }

  async clickRelatóriosLink() {
    await this.relatóriosLink.first().click();
    await expect(this.tituloRelatórios).toBeVisible();
  }

  async validarCadastroDePessoa(pessoa: string, totalReceitas: string, totalDespesas: string, saldo: string ) {
    await this.botaoTotais.click();
    const linha = this.page.locator('tr', {has: this.page.getByText(pessoa)}).first();
    await expect(linha).toBeVisible();
    await expect(linha.locator('td').nth(0)).toHaveText(pessoa);
    await expect(linha.locator('td').nth(1)).toHaveText(totalReceitas);
    await expect(linha.locator('td').nth(2)).toHaveText(totalDespesas);
    await expect(linha.locator('td').nth(3)).toHaveText(saldo);
  }

}