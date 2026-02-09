import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, tap } from 'rxjs';
import { environment } from 'src/environments/environment';
import { MarcarHabito, registroDiario } from '../../models/trazabilidad-habito';
import { miDia, RachaResponse } from 'src/app/core/models/racha-response';

@Injectable({
  providedIn: 'root'
})
export class DashboardService {

  private baseUrl = `${environment.apiUrl}/TrazabilidadControaldor`;

  constructor( private http: HttpClient ) { }

  public marcarHabito(modelo: MarcarHabito): Observable<Response> {
    return this.http.post<Response>(`${this.baseUrl}/marcarHabito`, modelo);
  }

  public registrarDiario(modelo: registroDiario): Observable<Response> {
    return this.http.post<Response>(`${this.baseUrl}/registroDiario`, modelo);
  }

  public obtenerRacha(idHabito: number): Observable<RachaResponse> {
    return this.http.get<RachaResponse>(`${this.baseUrl}/rachas/${idHabito}`);
  }

  public obtenerMiDia(): Observable<miDia> {
    return this.http.get<miDia>(`${this.baseUrl}/miDia`);
  }

}
