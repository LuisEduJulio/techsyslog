import { Component, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { AuthApiService } from '../../core/services/auth-api.service';

@Component({
  selector: 'app-register',
  imports: [ReactiveFormsModule, RouterLink],
  templateUrl: './register.component.html',
  styleUrl: './register.component.scss'
})
export class RegisterComponent {
  private readonly fb = inject(FormBuilder);
  private readonly authApi = inject(AuthApiService);
  private readonly router = inject(Router);

  readonly error = signal('');
  readonly success = signal('');
  readonly loading = signal(false);

  readonly form = this.fb.nonNullable.group({
    name: ['', [Validators.required, Validators.maxLength(120)]],
    email: ['', [Validators.required, Validators.email]],
    password: ['', [Validators.required, Validators.minLength(6)]]
  });

  submit(): void {
    if (this.form.invalid) return;

    this.loading.set(true);
    this.error.set('');
    this.success.set('');

    const { name, email, password } = this.form.getRawValue();

    this.authApi.register(name, email, password).subscribe({
      next: (result) => {
        this.loading.set(false);
        if (!result.success) {
          this.error.set(result.message);
          return;
        }

        this.success.set('Cadastro realizado! Redirecionando para login...');
        setTimeout(() => void this.router.navigate(['/login']), 1500);
      },
      error: () => {
        this.loading.set(false);
        this.error.set('Não foi possível cadastrar o usuário.');
      }
    });
  }
}
