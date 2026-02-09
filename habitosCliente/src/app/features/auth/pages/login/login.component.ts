import { Component, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { AuthService } from 'src/app/core/services/auth/auth-service.service';
import { MatSnackBar } from '@angular/material/snack-bar';
import { LoginRequisito } from 'src/app/core/models/auth.model';

@Component({
  selector: 'app-login',
  templateUrl: './login.component.html',
  styleUrls: ['./login.component.scss']
})
export class LoginComponent implements OnInit {
  loginForm: FormGroup;
  cargando = false;

  constructor(
    private fb: FormBuilder,
    private _authService: AuthService,
    private reouter: Router,
    private snackBar: MatSnackBar
  ) {
    this.loginForm = this.fb.group({
      identificador: ['', Validators.required],
      contrasena: ['', Validators.required]
    });
  }

  ngOnInit(): void {
  }

  onSubmit(): void {
    if (this.loginForm.invalid) return;

    this.cargando = true;

    const modelo: LoginRequisito = {
      identificador: this.loginForm.value.identificador,
      contrasena: this.loginForm.value.contrasena
    }

    this._authService.iniciarSesion(modelo).subscribe({
      next: (resp) => {
        this.cargando = false;
        this.reouter.navigate(['/dashboard']);
      },
      error: (err) => {
        this.cargando = false;
        this.snackBar.open('Credenciales incorrectas', 'Cerrar', { duration: 3000 })
      }
    });

  }

  public registroUsuario(): void {
    this.reouter.navigate(['/registro']);
  }


}
