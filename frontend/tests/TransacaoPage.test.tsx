import { render, screen, fireEvent } from '@testing-library/react';
import { TransacaoPage } from '@/pages/TransacaoPage';
import { describe, it, expect } from 'vitest';

describe('TransacaoPage', () => {
  it('render lista', () => {
    render(<TransacaoPage />);

    expect(screen.getByText('Teste')).toBeInTheDocument();
    expect(screen.getByText('R$ 5,77')).toBeInTheDocument();
  });

  it('botao existe', () => {
    render(<TransacaoPage />);

    expect(
      screen.getByText(/adicionar transação/i)
    ).toBeInTheDocument();
  });

  it('abre form', () => {
    render(<TransacaoPage />);

    fireEvent.click(screen.getByText(/adicionar transação/i));

    expect(screen.getByText(/salvar/i)).toBeInTheDocument();
  });

  it('paginação', () => {
    render(<TransacaoPage />);

    expect(screen.getByText(/anterior/i)).toBeInTheDocument();
    expect(screen.getByText(/próximo/i)).toBeInTheDocument();
  });
});