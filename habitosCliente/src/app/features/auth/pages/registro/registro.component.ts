import { AuthService } from './../../../../core/services/auth/auth-service.service';
import { Component, OnInit } from '@angular/core';
import { MatSnackBar } from '@angular/material/snack-bar';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { UsuarioRegistro } from 'src/app/core/models/user.model';
import { Router } from '@angular/router';

@Component({
  selector: 'app-registro',
  templateUrl: './registro.component.html',
  styleUrls: ['./registro.component.scss']
})
export class RegistroComponent implements OnInit {

  registroForm: FormGroup;
  public cargando: boolean = false;

  constructor(
    private _authService: AuthService,
    private fb: FormBuilder,
    private snackBar: MatSnackBar,
    private router: Router
  ) {
    this.registroForm = this.fb.group({
      nombre: ['', [Validators.required, Validators.minLength(3)]],
      correoElectronico: ['', [Validators.required, Validators.email]],
      contrasena: ['', [Validators.required, Validators.minLength(6)]]
    });
  }

  ngOnInit(): void {
  }

  public guardarUsuario(): void {
    if (this.registroForm.invalid) {
      this.registroForm.markAllAsTouched();
      return;
    }

    this.cargando = true;

    const modelo: UsuarioRegistro = this.registroForm.value;

    this._authService.registroUsuario(modelo).subscribe({
      next: () => {
        this.cargando = false;
        this.snackBar.open('¡Registro exitoso! Por favor inicia sesión.', 'Entendido', {
          duration: 4000,
          panelClass: ['success-snackbar']
        });

        this.router.navigate(['/auth/login']);
      },
      error: (err) => {
        this.manejarError('registrar', err);
      }
    });
  }

  private manejarError(accion: string, err: any) {
    this.cargando = false;

    const mensajeError = err.error?.mensaje || `Hubo un problema al ${accion} el usuario`;

    this.snackBar.open(mensajeError, 'Error', { duration: 3000 });
    console.error(err);
  }
}
