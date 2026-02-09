import { Injectable } from "@angular/core";
import { HttpClient } from "@angular/common/http";
import { Observable, tap } from "rxjs";
import { environment } from "src/environments/environment";
import { TokenService } from "../token-service.service";
import { UsuarioRegistro } from "../../models/user.model";
import { LoginResponse, LoginRequisito } from "../../models/auth.model";

@Injectable({
  providedIn: 'root'
})
export class AuthService {
  private baseUrl = environment.apiUrl;

  constructor(
    private http: HttpClient,
    private _tokenService: TokenService
  ) { }

  public registroUsuario(modelo: UsuarioRegistro): Observable<any> {
    return this.http.post(`${this.baseUrl}/Usuario/registrar`, modelo);
  }

  public iniciarSesion(modelo: LoginRequisito): Observable<LoginResponse> {
    return this.http.post<LoginResponse>(`${this.baseUrl}/Login/Auth`, modelo)
      .pipe(
        tap(response => {
          if (response && response.token) {
            this._tokenService.setToken(response.token);
          }
        })
      );
  }

  public logout(): void {
    this._tokenService.clearToken();
  }
}
