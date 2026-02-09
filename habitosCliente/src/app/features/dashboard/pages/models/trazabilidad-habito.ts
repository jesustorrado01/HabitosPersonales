export interface MarcarHabito {
  idRegistroHabito?: number;
  idRegistroDiario?: number;
  idHabito: number;
  cumplido: boolean;
}

export interface registroDiario {
  idRegistroDiario?: number;
  idUsuario: number;
  animo: number;
  fecha?: Date;
  nota?: string;
}
