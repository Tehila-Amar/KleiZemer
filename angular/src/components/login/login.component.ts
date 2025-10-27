import { Component } from '@angular/core';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { UserService } from '../../services/user.service'; 
import { RouterModule } from '@angular/router';

@Component({
  selector: 'app-login',
  standalone: true,
  templateUrl: './login.component.html',
  styleUrls: ['./login.component.css'],
  imports:[ReactiveFormsModule,RouterModule]
})
export class LoginComponent {
  form: FormGroup;
  submitted = false;
  errorMessage = '';

  constructor(private fb: FormBuilder, private userService: UserService) {
    this.form = this.fb.group({
      email: ['', [Validators.required, Validators.email]],
      password: ['', [Validators.required, Validators.minLength(6)]],
    });
  }

  get f() {
    return this.form.controls;
  }

  onSubmit(): void {
    this.submitted = true;
    this.errorMessage = '';

    if (this.form.invalid) return;

    const { email, password } = this.form.value;

    this.userService.login(email, password).subscribe({
      next: () => {
        alert('התחברות בוצעה בהצלחה!');
        // כאן אפשר להפנות לדף אחר או לעדכן state גלובלי
      },
      error: () => {
        this.errorMessage = 'התחברות נכשלה. בדוק אימייל וסיסמה.';
      },
    });
  }
}
