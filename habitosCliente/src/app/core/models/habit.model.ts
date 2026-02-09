export interface ListaHabitos {
  idHabito: number;
  idUsuario?: number | null;
  idFrecuencia: number;
  nombreFrecuencia: string;
  nombre: string;
  descripcion: string;
  objetivoNumerico: number;
  activo: boolean;

  diasSinPracticar: number;
  estaAbandonado: boolean;
  rachaActual?: number;
}

export interface ListaFrecuencias {
  idFrecuencia: number;
  nombre: string;
  descripcion: string;
  fechaRegistro: Date;
  activo: boolean;
}

export interface ListaReportes {
  etiqueta: string;
  porcentajeCumplimiento: number;
  porcentajeAnimo: number;
  totalCumplido: number;
}
