import { expect, test } from '@playwright/test'

test('HU-1 HU-2 la portada muestra 12 tarjetas y la del partido 1 indica el ganador', async ({ page }) => {
  await page.goto('/')

  await expect(page.getByRole('list', { name: 'Partidos' }).getByRole('article')).toHaveCount(12)
  await expect(page.getByRole('article', { name: 'Partido 1', exact: true })).toContainText('Ganó Camba Cuá FC')
})
