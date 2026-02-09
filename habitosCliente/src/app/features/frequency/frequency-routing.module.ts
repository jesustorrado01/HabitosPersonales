import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { FrecuenciaComponent } from './pages/frecuencia/frecuencia.component';

const routes: Routes = [
  {
    path: '',
    component: FrecuenciaComponent
  }
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule]
})
export class FrequencyRoutingModule { }
