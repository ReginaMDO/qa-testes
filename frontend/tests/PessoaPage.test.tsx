import { render, screen, fireEvent } from '@testing-library/react';
import { PessoaPage } from '@/pages/PessoaPage';
import { describe, it, expect } from 'vitest';

describe('PessoaPage', () => {
  it('render tabela', () => {
    render(<PessoaPage />);

    expect(screen.getByText('Maria')).toBeInTheDocument();
  });

  it('abre form', () => {
    render(<PessoaPage />);

    fireEvent.click(screen.getByText(/adicionar pessoa/i));

    expect(screen.getByLabelText(/nome/i)).toBeInTheDocument();
  });
});