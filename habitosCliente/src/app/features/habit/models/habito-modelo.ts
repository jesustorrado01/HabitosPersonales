export interface HabitoModelo {
  idHabito?: number;
  idFrecuencia: number;
  nombre: string;
  descripcion: string;
  objetivoNumerico: number;
  fechaRegistro?: Date;
  activo: boolean;
}
