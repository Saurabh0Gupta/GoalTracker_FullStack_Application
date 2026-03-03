import { Component } from '@angular/core';
import { AuthService } from '../../service/auth.service';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterLink],
  templateUrl: './login.component.html',
  styleUrl: './login.component.css'
})
export class LoginComponent {
  loginForm: FormGroup;
  loading = false;
  errorMessage = '';

  constructor(private fb: FormBuilder,
    private authService: AuthService,
    private router: Router) { 
      this.loginForm = this.fb.group({
        email: ['',[Validators.email, Validators.required]],
        password: ['', [Validators.required, Validators.minLength(8)]]
      });
    }

    onSubmit(){
      if(this.loginForm.invalid){
        Object.keys(this.loginForm.controls).forEach(key => {
          this.loginForm.get(key)?.markAsTouched();
        });
        return;
      }

      this.loading = true;
      this.errorMessage = '';

      this.authService.login(this.loginForm.value).subscribe({
        next: (res) => {
          localStorage.removeItem('userId');
          localStorage.removeItem('userName');
          localStorage.setItem('userId', res.id);
          localStorage.setItem('userName', res.fullName);
          this.router.navigate(['/dashboard']);
        },
        error: (err) => {
          this.errorMessage = err.error?.message || 'An error occurred during login.';
          this.loading = false;
        }
      });
    }

    get email(){
      return this.loginForm.get('email');
    }
    get password(){
      return this.loginForm.get('password');
    }
}
