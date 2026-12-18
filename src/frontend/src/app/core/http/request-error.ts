import { HttpErrorResponse } from '@angular/common/http';
export function requestError(error: unknown): string {
  if (!(error instanceof HttpErrorResponse)) {
    return 'Não foi possível concluir a operação.';
  }
  if (error.status === 501) {
    return 'Esta funcionalidade está em preparação no backend. Nenhuma operação foi concluída.';
  }
  if (error.status === 0) {
    return 'Não foi possível conectar à API. Confira se o backend está em execução.';
  }
  if (error.status === 401) {
    return 'Sua sessão expirou. Entre novamente.';
  }
  if (error.status === 403) {
    return 'Você não tem autorização para esta operação.';
  }
  const body: unknown = error.error;
  if (typeof body === 'object' && body !== null) {
    const details = body as Record<string, unknown>;
    if (typeof details['message'] === 'string') {
      return details['message'];
    }
    if (typeof details['errors'] === 'object' && details['errors'] !== null) {
      return Object.values(details['errors'])
        .flat()
        .filter((value): value is string => typeof value === 'string')
        .join(' ');
    }
  }
  return 'Não foi possível concluir a operação. Tente novamente.';
}
