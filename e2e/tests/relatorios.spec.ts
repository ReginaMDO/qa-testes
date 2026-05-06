import { test } from '@playwright/test';
import { Totais } from './pages/FeatureTotais.page';
import totaisData from '../data/totais.json';

test.describe('Relatórios', () => {
  test.beforeEach(async ({ page }) => {
    const totais = new Totais(page);
    await totais.navigate();
  });

  test('Validar totais por pessoa', async ({ page }) => {
    const totais = new Totais(page);
    await totais.clickRelatóriosLink();
    await totais.validarCadastroDePessoa(totaisData.totaisPorPessoa.pessoa, totaisData.totaisPorPessoa.totalReceitas, totaisData.totaisPorPessoa.totalDespesas, totaisData.totaisPorPessoa.saldo);
  });

});
