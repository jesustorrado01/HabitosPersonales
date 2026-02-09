export interface LoginResponse {
  token: string;
  usuario: string;
  expiracion: string;
}

export interface LoginRequisito {
  identificador: string;
  contrasena: string;
}
