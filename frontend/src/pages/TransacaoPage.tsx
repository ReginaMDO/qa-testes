import { useState } from 'react';
import { useTransacoes } from '@/hooks/useTransacoes';

export function TransacaoPage() {
  const { data } = useTransacoes();
  const [showForm, setShowForm] = useState(false);

  return (
    <div>
      <h1>Transações</h1>

      <button onClick={() => setShowForm(true)}>
        Adicionar Transação
      </button>

      {showForm && (
        <form>
          <input placeholder="Digite a descrição" />
          <input name="valor" />
          <select name="tipo">
            <option>Despesa</option>
            <option>Receita</option>
          </select>
          <button>Salvar</button>
        </form>
      )}

      <table>
        <thead>
          <tr>
            <th>Data</th>
            <th>Descrição</th>
            <th>Valor</th>
            <th>Tipo</th>
          </tr>
        </thead>
        <tbody>
          {data.map((t) => (
            <tr key={t.id}>
              <td>19/02/2026</td>
              <td>{t.descricao}</td>
              <td>
                {t.valor.toLocaleString('pt-BR', {
                  style: 'currency',
                  currency: 'BRL',
                })}
              </td>
              <td>{t.tipo}</td>
            </tr>
          ))}
        </tbody>
      </table>

      <button>Anterior</button>
      <button>Próximo</button>
    </div>
  );
}