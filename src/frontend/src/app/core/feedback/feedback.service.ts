import { inject, Injectable } from '@angular/core';
import { MatSnackBar } from '@angular/material/snack-bar';
@Injectable({ providedIn: 'root' })
export class FeedbackService {
  private readonly snackbar = inject(MatSnackBar);
  success(message: string): void {
    this.snackbar.open(message, 'Fechar', { duration: 5000 });
  }
}
