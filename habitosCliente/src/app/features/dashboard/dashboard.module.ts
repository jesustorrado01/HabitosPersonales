import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';

import { DashboardRoutingModule } from './dashboard-routing.module';
import { DashboardComponent } from './pages/dashboard/dashboard.component';
import { SharedModule } from 'src/app/shared/modules/shared.module';
import { MatSnackBarModule } from '@angular/material/snack-bar';
import { RegistroDiarioComponent } from './pages/registro-diario/registro-diario.component';


@NgModule({
  declarations: [
    DashboardComponent,
    RegistroDiarioComponent
  ],
  imports: [
    CommonModule,
    DashboardRoutingModule,
    SharedModule,
    MatSnackBarModule
  ]
})
export class DashboardModule { }
