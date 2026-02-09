import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';

import { FrequencyRoutingModule } from './frequency-routing.module';
import { FrecuenciaComponent } from './pages/frecuencia/frecuencia.component';
import { SharedModule } from 'src/app/shared/modules/shared.module';
import { MatSnackBarModule } from '@angular/material/snack-bar';
import { CrearEditarFrecuenciaDialogoComponent } from './components/crear-editar-frecuencia-dialogo/crear-editar-frecuencia-dialogo.component';


@NgModule({
  declarations: [
    FrecuenciaComponent,
    CrearEditarFrecuenciaDialogoComponent
  ],
  imports: [
    CommonModule,
    FrequencyRoutingModule,
    SharedModule,
    MatSnackBarModule
  ]
})
export class FrequencyModule { }
