import { Component, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { MatSnackBar } from '@angular/material/snack-bar';
import { forkJoin } from 'rxjs';
import { DashboardService } from '../dashboard/services/dashboard.service';
import { MarcarHabito, registroDiario } from '../models/trazabilidad-habito';

@Component({
  selector: 'app-registro-diario',
  templateUrl: './registro-diario.component.html',
  styleUrls: ['./registro-diario.component.scss']
})
export class RegistroDiarioComponent implements OnInit {

public formRegistro: FormGroup;
  public idHabito: number = 0;
  public cargando: boolean = false;

  constructor(
    private fb: FormBuilder,
    private _dashboardService: DashboardService,
    private route: ActivatedRoute,
    private router: Router,
    private snackBar: MatSnackBar
  ) {
    this.formRegistro = this.fb.group({
      animo: [null, [Validators.required]], // Obligatorio (1-5)
      nota: [''],
      cumplido: [true]
    });
  }

  ngOnInit(): void {
    this.idHabito = Number(this.route.snapshot.paramMap.get('idHabito'));

    if (!this.idHabito) {
      this.mostrarNotificacion('Hábito no identificado', 'error');
      this.cancelar();
      return;
    }

    this.cargarDatosDelDia();
  }

  private cargarDatosDelDia(): void {
    this.cargando = true;

    this._dashboardService.obtenerMiDia().subscribe({
      next: (data) => {
        this.cargando = false;
        if (data) {
          this.formRegistro.patchValue({
            animo: data.animo,
            nota: data.nota
          });
        }
      },
      error: (err) => {
        this.cargando = false;
        console.error('Error al cargar datos del día', err);
      }
    });
  }

  public guardarProgreso(): void {
    if (this.formRegistro.invalid) {
      this.formRegistro.markAllAsTouched();
      return;
    }

    this.cargando = true;
    const form = this.formRegistro.value;


    const modeloHabito: MarcarHabito = {
      idHabito: this.idHabito,
      cumplido: form.cumplido,
      idRegistroDiario: 0,
      idRegistroHabito: 0
    };

    const modeloDiario: registroDiario = {
      idUsuario: 0,
      idRegistroDiario: 0,
      animo: form.animo,
      nota: form.nota
    };


    const reqHabito = this._dashboardService.marcarHabito(modeloHabito);
    const reqDiario = this._dashboardService.registrarDiario(modeloDiario);

    forkJoin([reqHabito, reqDiario]).subscribe({
      next: () => {
        this.cargando = false;
        this.mostrarNotificacion('¡Progreso registrado con éxito! 🎉', 'success');
        this.router.navigate(['/dashboard']);
      },
      error: (err) => {
        this.cargando = false;
        console.error(err);
        this.mostrarNotificacion('Ocurrió un error al guardar los datos', 'error');
      }
    });
  }

  public cancelar(): void {
    this.router.navigate(['/dashboard']);
  }

  private mostrarNotificacion(mensaje: string, tipo: 'success' | 'error') {
    this.snackBar.open(mensaje, 'Cerrar', {
      duration: 3000,
      panelClass: tipo === 'error' ? ['mat-toolbar', 'mat-warn'] : undefined
    });
  }

}
