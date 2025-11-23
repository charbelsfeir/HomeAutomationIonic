import { Component, OnInit } from '@angular/core';
import {
  FormBuilder,
  FormControl,
  FormGroup,
  FormsModule,
  ReactiveFormsModule,
  Validators,
} from '@angular/forms';
import { AuthService } from 'src/app/services/auth.service';
import { IonItem, IonInput } from '@ionic/angular/standalone';
import { Router } from '@angular/router';

@Component({
  selector: 'app-signup',
  templateUrl: './signup.component.html',
  styleUrls: ['./signup.component.scss'],
  standalone: true,
  imports: [IonItem, IonInput, ReactiveFormsModule, FormsModule],
})
export class SignupComponent implements OnInit {
  formGrp = new FormGroup({
    email: new FormControl('', [Validators.required, Validators.email]),
    password: new FormControl('', [Validators.required]),
  });

  constructor(
    private readonly _authService: AuthService,
    private readonly _router: Router
  ) {}

  ngOnInit() {}

  signUp(): void {
    if (this.formGrp.valid) {
      this._authService
        .signUp({
          email: this.formGrp.get('email')!.value!,
          password: this.formGrp.get('password')!.value!,
        })
        .then((response) => {
          if (response) {
            this._router.navigateByUrl('/home');
          } else {
            alert('Unable to sign up user');
          }
        });
    }
  }

  goToSignIn(): void {
    this._router.navigateByUrl('/auth/signin');
  }
}
