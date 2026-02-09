import { Component, OnInit } from '@angular/core';
import { ReporteService } from './services/reporte.service';
import { ListaReportes } from 'src/app/core/models/habit.model';
import { MatSnackBar } from '@angular/material/snack-bar';

@Component({
  selector: 'app-reportes',
  templateUrl: './reportes.component.html',
  styleUrls: ['./reportes.component.scss']
})
export class ReportesComponent implements OnInit {

  public cargando: boolean = true;
  public listaReporte: ListaReportes[] = [];

  constructor(
    private _reporteService: ReporteService,
    private snackBar: MatSnackBar
  ) { }

  ngOnInit(): void {
    this.obtenerReporte();
  }

  public obtenerReporte(): void {
    this.cargando = true;

    this._reporteService.listarReportes().subscribe({
      next: (data) => {
        this.listaReporte = data;
        this.cargando = false;

      },
      error: (err) => {
        this.snackBar.open('Error al cargar reportes', 'Cerrar');
        this.cargando = false;
        console.error(err);
      }
    });
  }

}
