export interface Pedido {
  id: string;
  clienteNome: string;
  valorTotal: number;
  statusId: number;
  statusNome: string;
  status: string; // Mapeado no TS para o CSS
  criadoEm: string;
}

export interface StatusOpcao {
  id: number;
  descricao: string;
}

export interface EtapaTimelineDTO {
  descricao: string;
  status: string;
  horario: string;
  concluido: boolean;
}

export interface EntregaDetalhadaDTO {
  pedidoId: string;
  cliente: string;
  valorTotal: number;
  statusAtual: string;
  timeline: EtapaTimelineDTO[];
}

export interface PedidoFiltroParams {
  id?: string;
  clienteNome?: string;
  statusId?: string | number;
  dataInicio?: string;
  dataFim?: string;
}
