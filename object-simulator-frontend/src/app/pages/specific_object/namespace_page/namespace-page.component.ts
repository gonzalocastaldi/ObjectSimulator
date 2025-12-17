import { Component } from '@angular/core';
import { NamespaceService } from '../../../core/services/namespace.service';
import { GetNamespaceResponse } from '../../../core/models/responses/namespace_responses/get.namespace.response';
import { VisualizeAllComponent } from '../../../components/visualize_all/visualize-all.component';
import { VisualizeByIdComponent } from '../../../components/visualize_by_id/visualize-by-id.component';
import { CommonModule } from '@angular/common';
import { CreateNamespaceComponent } from '../../../components/create_object/create_namespace/create-namespace.component';
import { CreateNamespaceRequest } from '../../../core/models/requests/namespace_requests/create.namespace.request';

@Component({
  selector: 'app-namespace-page',
  standalone: true,
  imports: [CommonModule, VisualizeAllComponent, VisualizeByIdComponent, CreateNamespaceComponent],
  templateUrl: './namespace-page.component.html',
  styleUrl: './namespace-page.component.css'
})
export class NamespacePageComponent {
  namespaces: GetNamespaceResponse[] = [];
  hasSearched: boolean = false;
  showVisualizeByIdInput: boolean = false;
  showCreateNamespaceForm: boolean = false;

  constructor(public namespaceService: NamespaceService) { }

  onVisualizarTodos() {
    this.hasSearched = true;
    this.showVisualizeByIdInput = false;
    this.showCreateNamespaceForm = false;
    this.namespaces = []; // Limpiar para que la lista se actualice desde el servicio

    this.namespaceService.getAllNamespaces().subscribe({
      next: (data: GetNamespaceResponse[]) => {
        this.namespaces = data;
        console.log('Namespaces obtenidos:', this.namespaces);
      },
      error: (err: any) => {
        console.error('Error al obtener namespaces:', err);
        alert('Error al obtener namespaces.');
        this.namespaces = [];
      }
    });
  }

  onVisualizarPorId() {
    this.showVisualizeByIdInput = true;
    this.hasSearched = false;
    this.showCreateNamespaceForm = false;
    this.namespaces = [];
  }

  onCrear() {
    this.showCreateNamespaceForm = true;
    this.hasSearched = false;
    this.showVisualizeByIdInput = false;
    this.namespaces = [];
  }

  onNamespaceCreated(namespaceData: CreateNamespaceRequest): void {
    // Aquí puedes añadir lógica si necesitas hacer algo con el namespace creado en el componente padre
    this.showCreateNamespaceForm = false;
    this.onVisualizarTodos(); // Recargar la lista de namespaces
  }

  closeCreateNamespaceForm(): void {
    this.showCreateNamespaceForm = false;
  }
} 