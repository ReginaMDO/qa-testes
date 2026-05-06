export function useTransacoes() {
  return {
    data: [
      {
        id: '1',
        descricao: 'Teste',
        valor: 5.77,
        tipo: 'Despesa',
        data: '2026-02-19',
      },
    ],
    isLoading: false,
  };
}