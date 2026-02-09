import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { Component, OnInit, Inject } from '@angular/core';
import { MatDialogRef, MAT_DIALOG_DATA } from '@angular/material/dialog';
import { MatSnackBar } from '@angular/material/snack-bar';
import { HabitoService } from '../../pages/habitos/services/habito-service.service';
import { HabitoModelo } from '../../models/habito-modelo';
import { FrecuenciaService } from 'src/app/features/frequency/pages/services/frecuencia-service.service';
import { ListaFrecuencias } from 'src/app/core/models/habit.model';

@Component({
  selector: 'app-crear-editar-habito-dialogo',
  templateUrl: './crear-editar-habito-dialogo.component.html',
  styleUrls: ['./crear-editar-habito-dialogo.component.scss']
})
export class CrearEditarHabitoDialogoComponent implements OnInit {

  habitoForm: FormGroup;
  public tituloAccion: string = 'Nuevo habito';
  public botonAccion: string = 'Crear';
  public cargando: boolean = false;

  public listaFrecuencias: ListaFrecuencias[] = [];

  constructor(
    private fb: FormBuilder,
    private _habitoServicio: HabitoService,
    private _frecuenciaServicio: FrecuenciaService,
    private snackBar: MatSnackBar,
    public dialogRef: MatDialogRef<CrearEditarHabitoDialogoComponent>,
    @Inject(MAT_DIALOG_DATA) public data: HabitoModelo
  ) {
    this.habitoForm = fb.group({
      idHabito: [null],
      idFrecuencia: [null, [Validators.required]],
      nombre: ['', [Validators.required, Validators.maxLength(50)]],
      descripcion: ['', [Validators.maxLength(255)]],
      objetivoNumerico: ['', Validators.required]
    });
  }

  ngOnInit(): void {
    this.cargarFrecuencias();

    if (this.data && this.data.idHabito) {
      this.tituloAccion = 'Editar Hábito';
      this.botonAccion = 'Actualizar';

      this.habitoForm.patchValue({
        idHabito: this.data.idHabito,
        idFrecuencia: this.data.idFrecuencia,
        nombre: this.data.nombre,
        descripcion: this.data.descripcion,
        objetivoNumerico: this.data.objetivoNumerico
      });
    }
  }

  public guardarDatos(): void {
    if (this.habitoForm.invalid) return;

    this.cargando = true;
    const modelo: HabitoModelo = this.habitoForm.value;

    if (modelo.idHabito) {
      this._habitoServicio.editarHabito(modelo.idHabito, modelo).subscribe({
        next: () => {
          this.cargando = false;
          this.dialogRef.close(true);
        },
        error: (err) => {
          this.manejarError('editar', err);
        }
      });
    } else {
      this._habitoServicio.crearHabito(modelo).subscribe({
        next: () => {
          this.cargando = false;
          this.dialogRef.close(true);
        },
        error: (err) => {
          this.manejarError('crear', err);
        }
      });
    }
  }

  public cargarFrecuencias(): void {
    this._frecuenciaServicio.listarFrecuencias().subscribe({
      next: (data) => {
        this.listaFrecuencias = data;
      },
      error: (err) => {
        console.error('Error al cargar frecuencias', err);
        this.snackBar.open('Error cargando listas', 'Cerrar');
      }
    });
  }

  private manejarError(accion: string, err: any) {
    this.snackBar.open(`Hubo un problema al ${accion} el habito`, 'Error', { duration: 3000 });
    this.cargando = false;
    console.error(err);
  }

}
