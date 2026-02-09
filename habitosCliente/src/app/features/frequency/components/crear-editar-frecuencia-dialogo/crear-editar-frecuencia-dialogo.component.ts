import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { Component, OnInit, Inject } from '@angular/core';
import { MatDialogRef, MAT_DIALOG_DATA } from '@angular/material/dialog';
import { MatSnackBar } from '@angular/material/snack-bar';
import { FrecuenciaService } from '../../pages/services/frecuencia-service.service';
import { FrecuencyModel } from '../../models/frecuency-model';

@Component({
  selector: 'app-crear-editar-frecuencia-dialogo',
  templateUrl: './crear-editar-frecuencia-dialogo.component.html',
  styleUrls: ['./crear-editar-frecuencia-dialogo.component.scss']
})
export class CrearEditarFrecuenciaDialogoComponent implements OnInit {

  frecuenciaForm: FormGroup;
  public tituloAccion: string = 'Nueva frecuencia';
  public botonAccion: string = 'Crear';
  public cargando: boolean = false;

  constructor(
    private fb: FormBuilder,
    private _frecuenciaServicio: FrecuenciaService,
    private snackBar: MatSnackBar,
    public dialogRef: MatDialogRef<CrearEditarFrecuenciaDialogoComponent>,
    @Inject(MAT_DIALOG_DATA) public data: FrecuencyModel
  ) {
    this.frecuenciaForm = this.fb.group({
    idFrecuencia: [null],
    nombre: ['', [Validators.required, Validators.maxLength(50)]],
    descripcion: ['', [Validators.maxLength(255)]]
    });
  }

  ngOnInit(): void {
    if (this.data?.idFrecuencia) {
      this.tituloAccion = 'Editar Frecuencia';
      this.botonAccion = 'Actualizar';

      this.frecuenciaForm.patchValue({
        idFrecuencia: this.data.idFrecuencia,
        nombre: this.data.nombre,
        descripcion: this.data.descripcion
      });
    }
  }

  public guardarDatos(): void {
    if (this.frecuenciaForm.invalid) return;

    this.cargando = true;
    const modelo: FrecuencyModel = this.frecuenciaForm.value;

    if (modelo.idFrecuencia) {
      this._frecuenciaServicio.editarFrecuencia(modelo.idFrecuencia, modelo).subscribe({
        next: () => {
          this.cargando = false;
          this.dialogRef.close(true);
        },
        error: (err) => {
          this.manejarError('editar', err);
        }
      });
    } else {
      this._frecuenciaServicio.crearFrecuencia(modelo).subscribe({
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

  private manejarError(accion: string, err: any) {
    this.snackBar.open(`Hubo un problema al ${accion} la frecuencia`, 'Error', { duration: 3000 });
    this.cargando = false;
    console.error(err);
  }

}
