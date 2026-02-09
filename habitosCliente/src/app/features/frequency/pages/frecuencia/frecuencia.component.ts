import { Component, OnInit, ViewChild } from '@angular/core';
import { FrecuenciaService } from '../services/frecuencia-service.service';
import { MatPaginator } from '@angular/material/paginator';
import { MatTableDataSource } from '@angular/material/table';
import { ListaFrecuencias } from 'src/app/core/models/habit.model';
import { AfterViewInit } from '@angular/core';
import { Router } from '@angular/router';
import { MatDialog } from '@angular/material/dialog';
import { MatSnackBar } from '@angular/material/snack-bar';
import { CrearEditarFrecuenciaDialogoComponent } from '../../components/crear-editar-frecuencia-dialogo/crear-editar-frecuencia-dialogo.component';
import { FrecuencyModel } from '../../models/frecuency-model';
import { ConfirmarDialogoComponent } from 'src/app/shared/components/confirmar-dialogo/confirmar-dialogo.component';

@Component({
  selector: 'app-frecuencia',
  templateUrl: './frecuencia.component.html',
  styleUrls: ['./frecuencia.component.scss']
})
export class FrecuenciaComponent implements OnInit, AfterViewInit {

  @ViewChild(MatPaginator) paginator!: MatPaginator
  displayedColumns: string[] = [
    'nombre',
    'descripcion',
    'fechaRegistro',
    'activo',
    'acciones'
  ];
  dataSource = new MatTableDataSource<ListaFrecuencias>();
  public cargando: boolean = false;

  constructor(
    private _frecuenciaService: FrecuenciaService,
    private router: Router,
    private snackBar: MatSnackBar,
    public dialog: MatDialog
  ) { }

  ngOnInit(): void {
    this.obtenerFrecuencias();
  }

  ngAfterViewInit(): void {
    this.dataSource.paginator = this.paginator;
  }

  public obtenerFrecuencias(): void {
    this._frecuenciaService.listarFrecuencias().subscribe({
      next: (data) => {
        this.cargando = false;
        this.dataSource.data = data;
      },
      error: (err) => {
        this.snackBar.open('Hubo un problema al obtener las frecuencias', 'Error', { duration: 3000 });
        this.cargando = true;
        console.error(err);
      }
    });
  }

  public abrirDialogo(data?: FrecuencyModel): void {
    const dialogRef = this.dialog.open(CrearEditarFrecuenciaDialogoComponent, {
      width: '450px',
      disableClose: true,
      data: data
    });

    dialogRef.afterClosed().subscribe((resultado) => {
      if (resultado) {
        this.obtenerFrecuencias();
      }
    });
  }

  public eliminarFrecuencia(frecuencia: FrecuencyModel): void {
    const dialogRef = this.dialog.open(ConfirmarDialogoComponent, {
      data: {
        titulo: 'Eliminar frecuencia',
        mensaje: `¿Estás seguro de que deseas eliminar "${frecuencia.nombre}"? Esta acción no se puede deshacer.`
      }
    });

    dialogRef.afterClosed().subscribe((confirmado) => {
      if (confirmado) {
        this._frecuenciaService.eliminarFrecuencia(frecuencia.idFrecuencia ?? 0).subscribe(() => {
          this.obtenerFrecuencias();
        })
      }
    });
  }

}
