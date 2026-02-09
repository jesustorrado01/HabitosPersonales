import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { DashboardComponent } from './pages/dashboard/dashboard.component';
import { RegistroDiarioComponent } from './pages/registro-diario/registro-diario.component';

const routes: Routes = [
  {
    path: '',
    component: DashboardComponent
  },
  { path: 'registrar/:idHabito', component: RegistroDiarioComponent }
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule]
})
export class DashboardRoutingModule { }
