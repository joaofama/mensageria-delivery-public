import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Observable } from 'rxjs';
import { PedidoService } from '../../services/pedido.service';
import {
  Pedido,
  EntregaDetalhadaDTO,
  StatusOpcao,
} from '../../models/pedido.model';

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './dashboard.component.html',
})
export class DashboardComponent implements OnInit {
  pedidos: Pedido[] = [];
  selectedPedido: Pedido | null = null;
  detalhes: EntregaDetalhadaDTO | null = null;
  statusOpcoes: StatusOpcao[] = [];

  // Objeto de Filtros sincronizado com o HTML
  filtros = {
    id: '',
    cliente: '',
    statusId: '',
    dataInicio: this.getTodayFormat(),
    dataFim: this.getTodayFormat(),
  };

  paginaAtual: number = 1;
  itensPorPagina: number = 4;

  constructor(private pedidoService: PedidoService) {}

  ngOnInit(): void {
    this.carregar(); // Carrega os dados iniciais (hoje)
    this.carregarStatus(); // Carrega as opções do dropdown
  }

  /**
   * Retorna a data atual no formato YYYY-MM-DD para os inputs
   */
  private getTodayFormat(): string {
    return new Date().toISOString().split('T')[0];
  }

  // --- CARREGAMENTO DE DADOS (SERVER-SIDE FILTERING) ---

  /**
   * Acionado pelo botão "Pesquisar"
   */
  carregar(): void {
    // Formata os parâmetros enviando o tempo completo para o Backend C#
    const params = {
      id: this.filtros.id,
      clienteNome: this.filtros.cliente,
      statusId: this.filtros.statusId,
      // Se houver data, enviamos do início do dia (00:00) até o último segundo (23:59)
      dataInicio: this.filtros.dataInicio
        ? `${this.filtros.dataInicio}T00:00:00`
        : '',
      dataFim: this.filtros.dataFim ? `${this.filtros.dataFim}T23:59:59` : '',
    };

    this.pedidoService.getPedidos(params).subscribe({
      next: (res) => {
        // Mapeia o statusNome da API para a propriedade status usada no CSS
        this.pedidos = res.map((p) => ({
          ...p,
          status: p.statusNome || p.status,
        }));

        this.paginaAtual = 1; // Volta para a página 1 em cada nova pesquisa
      },
      error: (err) =>
        console.error('Erro ao pesquisar pedidos no servidor:', err),
    });
  }

  carregarStatus(): void {
    this.pedidoService.getStatusDisponiveis().subscribe({
      next: (res) => (this.statusOpcoes = res),
      error: (err) => console.error('Erro ao carregar lista de status:', err),
    });
  }

  selecionarPedido(p: Pedido): void {
    this.selectedPedido = p;
    this.pedidoService.getDetalhes(p.id).subscribe({
      next: (res) => {
        this.detalhes = res;
        if (this.selectedPedido && res.statusAtual) {
          this.selectedPedido.status = res.statusAtual;
        }
      },
    });
  }

  // --- AÇÕES DO DASHBOARD (COZINHA E LOGÍSTICA) ---

  private processarAcao(obs: Observable<any>): void {
    obs.subscribe({
      next: () => {
        this.carregar(); // Recarrega a lista mantendo os mesmos filtros de data/nome
        if (this.selectedPedido) this.selecionarPedido(this.selectedPedido);
      },
    });
  }

  acaoIniciar(): void {
    if (!this.podeIniciar || !this.selectedPedido) return;
    const obs = this.isStatusLogistica(this.selectedPedido.status)
      ? this.pedidoService.coletarPedido(this.selectedPedido.id)
      : this.pedidoService.iniciarCozinha(this.selectedPedido.id);
    this.processarAcao(obs);
  }

  acaoFinalizar(): void {
    if (!this.podeFinalizar || !this.selectedPedido) return;
    const obs = this.isStatusLogistica(this.selectedPedido.status)
      ? this.pedidoService.confirmarEntrega(this.selectedPedido.id)
      : this.pedidoService.finalizarCozinha(this.selectedPedido.id);
    this.processarAcao(obs);
  }

  // --- REGRAS DE NEGÓCIO E AUXILIARES ---

  get podeIniciar(): boolean {
    if (!this.selectedPedido) return false;
    const s = this.selectedPedido.status.toUpperCase();
    return s === 'PAGO' || s.includes('PRONTO') || s.includes('AGUARDANDO');
  }

  get podeFinalizar(): boolean {
    if (!this.selectedPedido) return false;
    const s = this.selectedPedido.status.toUpperCase();
    return (
      s.includes('PREPARO') || s.includes('COLETADO') || s.includes('CAMINHO')
    );
  }

  isStatusCozinha(status: string): boolean {
    if (!status) return false;
    const s = status.toUpperCase();
    return s.includes('PAGO') || s.includes('PREPARO');
  }

  isStatusLogistica(status: string): boolean {
    if (!status) return false;
    const s = status.toUpperCase();
    return (
      s.includes('PRONTO') ||
      s.includes('ENTREGADOR') ||
      s.includes('COLETADO') ||
      s.includes('CAMINHO')
    );
  }

  // Estatísticas baseadas nos resultados atuais da tabela
  get totalAtivos() {
    return this.pedidos.length;
  }
  get naCozinha() {
    return this.pedidos.filter((p) => this.isStatusCozinha(p.status)).length;
  }
  get aguardandoEntregador() {
    return this.pedidos.filter((p) => this.isStatusLogistica(p.status)).length;
  }
  get totalVendas() {
    return this.pedidos.reduce((acc, p) => acc + p.valorTotal, 0);
  }

  // --- PAGINAÇÃO ---

  get pedidosExibidos() {
    const inicio = (this.paginaAtual - 1) * this.itensPorPagina;
    return this.pedidos.slice(inicio, inicio + this.itensPorPagina);
  }

  get totalPaginas() {
    return Math.ceil(this.pedidos.length / this.itensPorPagina) || 1;
  }

  mudarPagina(p: number): void {
    this.paginaAtual = p;
  }
}
