import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';

import { HabitRoutingModule } from './habit-routing.module';
import { HabitosComponent } from './pages/habitos/habitos.component';
import { SharedModule } from 'src/app/shared/modules/shared.module';
import { MatSnackBarModule } from '@angular/material/snack-bar';
import { CrearEditarHabitoDialogoComponent } from './components/crear-editar-habito-dialogo/crear-editar-habito-dialogo.component';


@NgModule({
  declarations: [
    HabitosComponent,
    CrearEditarHabitoDialogoComponent
  ],
  imports: [
    CommonModule,
    HabitRoutingModule,
    SharedModule,
    MatSnackBarModule
  ]
})
export class HabitModule { }
