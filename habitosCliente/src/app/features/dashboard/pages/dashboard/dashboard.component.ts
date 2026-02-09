import { Component, OnInit } from '@angular/core';
import { MatSnackBar } from '@angular/material/snack-bar';
import { Router } from '@angular/router';
import { ListaHabitos } from 'src/app/core/models/habit.model';
import { HabitoService } from 'src/app/features/habit/pages/habitos/services/habito-service.service';
import { DashboardService } from './services/dashboard.service';

@Component({
  selector: 'app-dashboard',
  templateUrl: './dashboard.component.html',
  styleUrls: ['./dashboard.component.scss']
})
export class DashboardComponent implements OnInit {

  public cargando: boolean = true;
  public listaHabitos: ListaHabitos[] = [];
  public fechaHoy: Date = new Date();

  constructor(
    private _habitosService: HabitoService,
    private _dashboardService: DashboardService,
    private snackBar: MatSnackBar,
    private router: Router
  ) { }

  ngOnInit(): void {
    this.obtenerHabitos();
  }

  public obtenerHabitos(): void {
    this.cargando = true;

    this._habitosService.listarHabitos().subscribe({
      next: (data) => {
        this.listaHabitos = data;
        this.cargando = false;

        this.cargarRachas();
      },
      error: (err) => {
        this.snackBar.open('Error al cargar hábitos', 'Cerrar');
        this.cargando = false;
      }
    });
  }

  private cargarRachas(): void {
    this.listaHabitos.forEach(habito => {
      this._dashboardService.obtenerRacha(habito.idHabito).subscribe({
        next: (racha) => {
          habito.rachaActual = racha.rachaActual;
        }
      });
    });
  }

  public irAlSeguimiento(idHabito: number): void {
    this.router.navigate(['/dashboard/registrar', idHabito]);
  }
}
