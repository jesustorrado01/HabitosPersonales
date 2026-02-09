import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from 'src/environments/environment';
import { ListaFrecuencias } from 'src/app/core/models/habit.model';
import { FrecuencyModel } from '../../models/frecuency-model';

@Injectable({
  providedIn: 'root'
})
export class FrecuenciaService {
  private baseUrl = `${environment.apiUrl}/FrecuenciaControlador`;

  constructor( private http: HttpClient ) { }

  public listarFrecuencias(): Observable<ListaFrecuencias[]> {
    return this.http.get<ListaFrecuencias[]>(`${this.baseUrl}/ListarFrecuencias`);
  }

  public crearFrecuencia(modelo: FrecuencyModel): Observable<Response> {
    return this.http.post<Response>(`${this.baseUrl}/CrearFrecuencia`,modelo);
  }

  public editarFrecuencia(id: number, modelo: FrecuencyModel): Observable<Response> {
    return this.http.put<Response>(`${this.baseUrl}/ActualizarFrecuencia/${id}`, modelo);
  }

  public obtenerFrecuenciaId(idFrecuencia: number): Observable<Response> {
    return this.http.get<Response>(`${this.baseUrl}/ObtenerFrecuenciaPorId`, {params: {idFrecuencia}});
  }

  public eliminarFrecuencia(idFrecuencia: number): Observable<Response> {
    return this.http.delete<Response>(`${this.baseUrl}/EliminarFrecuencia`, {params: {idFrecuencia}});
  }

}
