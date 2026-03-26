import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import {
  Pedido,
  EntregaDetalhadaDTO,
  StatusOpcao,
  PedidoFiltroParams,
} from '../models/pedido.model';

@Injectable({ providedIn: 'root' })
export class PedidoService {
  private readonly API_URL = 'http://localhost:5097/api/web';

  constructor(private http: HttpClient) {}

  getPedidos(filtros?: PedidoFiltroParams): Observable<Pedido[]> {
    let params = new HttpParams();
    if (filtros) {
      if (filtros.id) params = params.set('id', filtros.id);
      if (filtros.clienteNome)
        params = params.set('clienteNome', filtros.clienteNome);
      if (filtros.statusId)
        params = params.set('statusId', filtros.statusId.toString());
      if (filtros.dataInicio)
        params = params.set('dataInicio', filtros.dataInicio);
      if (filtros.dataFim) params = params.set('dataFim', filtros.dataFim);
    }
    return this.http.get<Pedido[]>(`${this.API_URL}/pedidos`, { params });
  }

  getDetalhes(id: string): Observable<EntregaDetalhadaDTO> {
    return this.http.get<EntregaDetalhadaDTO>(
      `${this.API_URL}/dashboard/${id}`,
    );
  }

  getStatusDisponiveis(): Observable<StatusOpcao[]> {
    return this.http.get<StatusOpcao[]>(
      `${this.API_URL}/pedidos/status-disponiveis`,
    );
  }

  iniciarCozinha(id: string): Observable<void> {
    return this.http.post<void>(`${this.API_URL}/cozinha/iniciar/${id}`, {});
  }

  finalizarCozinha(id: string): Observable<void> {
    return this.http.post<void>(`${this.API_URL}/cozinha/finalizar/${id}`, {});
  }

  coletarPedido(id: string): Observable<void> {
    return this.http.post<void>(
      `${this.API_URL}/logistica/pedido/${id}/coletar`,
      {},
    );
  }

  confirmarEntrega(id: string): Observable<void> {
    return this.http.post<void>(
      `${this.API_URL}/logistica/pedido/${id}/confirmar`,
      {},
    );
  }
}
