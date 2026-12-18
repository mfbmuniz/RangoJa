import { HttpErrorResponse } from '@angular/common/http';
import { Component, DestroyRef, inject, signal, viewChild } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { MatButtonModule } from '@angular/material/button';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatProgressBarModule } from '@angular/material/progress-bar';
import { finalize, Observable } from 'rxjs';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { SessionService } from '@app/core/security/session.service';
import { AuthenticationApiService } from '../../services/authentication-api.service';
import { requestError } from '@app/core/http/request-error';
import { ContactEditorComponent } from '@app/modules/user/components/contact-editor/contact-editor.component';
import type { ContactsValue } from '@app/modules/user/models/contacts-value';
@Component({
  selector: 'app-auth-page',
  imports: [
    ReactiveFormsModule,
    RouterLink,
    MatButtonModule,
    MatFormFieldModule,
    MatInputModule,
    MatProgressBarModule,
    ContactEditorComponent,
  ],
  templateUrl: './auth-page.component.html',
  styleUrl: './auth-page.component.scss',
})
export class AuthPageComponent {
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);
  private readonly session = inject(SessionService);
  private readonly api = inject(AuthenticationApiService);
  private readonly destroyRef = inject(DestroyRef);
  readonly mode = this.route.snapshot.data['mode'] as 'login' | 'register' | 'forgot' | 'reset';
  readonly titles = {
    login: 'Bem-vindo de volta.',
    register: 'Seu próximo pedido começa aqui.',
    forgot: 'Vamos recuperar seu acesso.',
    reset: 'Escolha sua nova senha.',
  };
  readonly contacts = signal<ContactsValue>({ addresses: [], phones: [] });
  readonly editor = viewChild(ContactEditorComponent);
  readonly busy = signal(false);
  readonly error = signal('');
  readonly success = signal('');
  readonly form = inject(FormBuilder).nonNullable.group({
    name: [''],
    email: ['', [Validators.required, Validators.email]],
    password: [''],
    token: [''],
  });
  constructor() {
    if (this.mode === 'register') {
      this.form.controls.name.addValidators([Validators.required, Validators.maxLength(200)]);
    }
    if (this.mode !== 'forgot') {
      this.form.controls.password.addValidators([Validators.required, Validators.minLength(6)]);
    }
    if (this.mode === 'reset') {
      this.form.controls.token.addValidators(Validators.required);
    }
  }
  submit(): void {
    if (this.busy()) {
      return;
    }
    this.form.markAllAsTouched();
    if (this.form.invalid || (this.mode === 'register' && !this.editor()?.validate())) {
      return;
    }
    this.busy.set(true);
    this.error.set('');
    this.success.set('');
    const value = this.form.getRawValue();
    const operation: Observable<unknown> =
      this.mode === 'login'
        ? this.session.login({ email: value.email, password: value.password })
        : this.mode === 'register'
          ? this.api.register({
              name: value.name,
              email: value.email,
              password: value.password,
              ...this.contacts(),
            })
          : this.mode === 'forgot'
            ? this.api.forgotPassword({ email: value.email })
            : this.api.resetPassword({
                email: value.email,
                token: value.token,
                newPassword: value.password,
              });
    operation
      .pipe(
        finalize(() => this.busy.set(false)),
        takeUntilDestroyed(this.destroyRef),
      )
      .subscribe({
        next: () => {
          if (this.mode === 'login') {
            void this.router.navigate(['/app']);
          } else {
            this.success.set(
              this.mode === 'register'
                ? 'Cadastro realizado. Você já pode entrar.'
                : this.mode === 'forgot'
                  ? 'Se os dados estiverem corretos, você receberá as instruções por e-mail.'
                  : 'Senha redefinida. Entre com sua nova senha.',
            );
          }
        },
        error: (error: unknown) => {
          const invalidCredentials =
            this.mode === 'login' && error instanceof HttpErrorResponse && error.status === 401;
          this.error.set(
            invalidCredentials
              ? 'E-mail ou senha incorretos, ou conta indisponível.'
              : requestError(error),
          );
        },
      });
  }
}
