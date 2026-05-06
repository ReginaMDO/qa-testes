import { useState } from 'react';
import { usePessoas } from '@/hooks/usePessoas';
import { PessoaForm } from '@/components/molecules/PessoaForm';

export function PessoaPage() {
  const { data } = usePessoas();
  const [showForm, setShowForm] = useState(false);

  return (
    <div>
      <h1>Pessoas</h1>

      <button onClick={() => setShowForm(true)}>
        Adicionar Pessoa
      </button>

      {showForm && <PessoaForm />}

      <table>
        <thead>
          <tr>
            <th>Nome</th>
            <th>Data</th>
          </tr>
        </thead>
        <tbody>
          {data.map((p) => (
            <tr key={p.id}>
              <td>{p.nome}</td>
              <td>02/05/2026</td>
            </tr>
          ))}
        </tbody>
      </table>
    </div>
  );
}