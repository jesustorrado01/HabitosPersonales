import { Component, OnInit, ViewChild } from '@angular/core';
import { HabitoService } from './services/habito-service.service';
import { MatPaginator } from '@angular/material/paginator';
import { MatTableDataSource } from '@angular/material/table';
import { ListaHabitos } from 'src/app/core/models/habit.model';
import { AfterViewInit } from '@angular/core';
import { Router } from '@angular/router';
import { MatDialog } from '@angular/material/dialog';
import { MatSnackBar } from '@angular/material/snack-bar';
import { HabitoModelo } from '../../models/habito-modelo';
import { ConfirmarDialogoComponent } from 'src/app/shared/components/confirmar-dialogo/confirmar-dialogo.component';
import { CrearEditarHabitoDialogoComponent } from '../../components/crear-editar-habito-dialogo/crear-editar-habito-dialogo.component';


@Component({
  selector: 'app-habitos',
  templateUrl: './habitos.component.html',
  styleUrls: ['./habitos.component.scss']
})
export class HabitosComponent implements OnInit, AfterViewInit {

  @ViewChild(MatPaginator) paginator!: MatPaginator
  displayedColumns: string[] = [
    'nombre',
    'descripcion',
    'nombreFrecuencia',
    'objetivoNumerico',
    'abandonado',
    'acciones'
  ];
  dataSource = new MatTableDataSource<ListaHabitos>();

  public cargando: boolean = false;

  constructor(
    private _habitosService: HabitoService,
    private router: Router,
    private snackBar: MatSnackBar,
    public dialog: MatDialog
  ) { }

  ngOnInit(): void {
    this.obtenerHabitos();
  }

  ngAfterViewInit(): void {
    this.dataSource.paginator = this.paginator;
  }

  public obtenerHabitos(): void {
    this._habitosService.listarHabitos().subscribe({
      next: (data) => {
        this.cargando = false;
        this.dataSource.data = data;
      },
      error: (err) => {
        this.snackBar.open('Hubo un problema al obtener los hábitos', 'Error', { duration: 3000 });
        this.cargando = true;
        console.error(err);
      }
    });
  }

  public abrirDialogo(data?: HabitoModelo): void {
    const dialogRef = this.dialog.open(CrearEditarHabitoDialogoComponent, {
      width: '450px',
      disableClose: true,
      data: data
    });

    dialogRef.afterClosed().subscribe((resultado) => {
      if (resultado) {
        this.obtenerHabitos();
      }
    });
  }

  public eliminarHabito(habito: HabitoModelo): void {
    const dialogRef = this.dialog.open(ConfirmarDialogoComponent, {
      data: {
        titulo: 'Eliminar habito',
        mensaje: `¿Estás seguro de que deseas eliminar "${habito.nombre}"? Esta acción no se puede deshacer.`
      }
    });

    dialogRef.afterClosed().subscribe((confirmado) => {
      if (confirmado) {
        this._habitosService.eliminarHabito(habito.idHabito ?? 0).subscribe(() => {
          this.obtenerHabitos();
        })
      }
    });
  }

}
