import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from 'src/environments/environment';
import { ListaReportes } from 'src/app/core/models/habit.model';

@Injectable({
  providedIn: 'root'
})
export class ReporteService {
  private baseUrl = `${environment.apiUrl}/ReporteControlador`;
  constructor( private http: HttpClient ) { }

  public listarReportes(): Observable<ListaReportes[]> {
    return this.http.get<ListaReportes[]>(`${this.baseUrl}/resumenMensual`);
  }
}
