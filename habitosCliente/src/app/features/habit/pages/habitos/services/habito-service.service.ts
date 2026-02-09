import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from 'src/environments/environment';
import { ListaHabitos } from 'src/app/core/models/habit.model';
import { HabitoModelo } from '../../../models/habito-modelo';

@Injectable({
  providedIn: 'root'
})
export class HabitoService {
  private baseUrl = `${environment.apiUrl}/HabitoControlador`;

  constructor(
    private http: HttpClient
  ) { }

  public listarHabitos(): Observable<ListaHabitos[]> {
    return this.http.get<ListaHabitos[]>(`${this.baseUrl}/ListarHabitos`);
  }

  public crearHabito(modelo: HabitoModelo): Observable<Response> {
    return this.http.post<Response>(`${this.baseUrl}/CrearHabito`,modelo);
  }

  public editarHabito(id: number, modelo: HabitoModelo): Observable<Response> {
    return this.http.put<Response>(`${this.baseUrl}/ActualizarHabito/${id}`, modelo);
  }

  public obtenerHabitoPorId(id: number): Observable<Response> {
    return this.http.get<Response>(`${this.baseUrl}/ObtenerHabitoPorId`, {params: {id}});
  }

  public eliminarHabito(idHabito: number): Observable<Response> {
    return this.http.delete<Response>(`${this.baseUrl}/EliminarHabito`, {params: {idHabito}});
  }

}
