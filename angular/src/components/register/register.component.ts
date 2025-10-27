import { Component } from '@angular/core';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { UserService } from '../../services/user.service';
import { Router } from '@angular/router';

@Component({
  selector: 'app-register',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './register.component.html',
  styleUrl: './register.component.css',
}) 
export class RegisterComponent {
  form: FormGroup
  submitted = false

  constructor(
    private fb: FormBuilder,
    private userService: UserService,
    private router: Router
  ) {
    this.form = this.fb.group({
      fullName: ['', [Validators.required, Validators.minLength(3)]],
      email: ['', [Validators.required, Validators.email]],
      passwordHash: ['', [Validators.required, Validators.minLength(6)]]
    });
  }

  get fullName() {
    return this.form.get('fullName')
  }

  get email() {
    return this.form.get('email')
  }

  get passwordHash() {
    return this.form.get('passwordHash')
  }

  onSubmit(): void {
    this.submitted = true
    if (this.form.invalid) return
  
    this.userService.register(this.form.value).subscribe({
      next: () => {
        alert('נרשמת בהצלחה!')
        this.router.navigate(['/login'])
      },
      error: (error) => {
        console.error('שגיאה בהרשמה:', error)
        alert('שגיאה בהרשמה')
      }
    })
  }
}  