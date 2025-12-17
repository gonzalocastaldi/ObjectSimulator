import { Component } from '@angular/core';
import { InterfaceService } from '../../../core/services/interface.service';
import { GetInterfaceResponse } from '../../../core/models/responses/interface_responses/get.interface.response';
import { VisualizeAllComponent } from '../../../components/visualize_all/visualize-all.component';
import { VisualizeByIdComponent } from '../../../components/visualize_by_id/visualize-by-id.component';
import { CreateInterfaceComponent } from '../../../components/create_object/create-interface/create-interface.component';
import { DeleteByIdComponent } from '../../../components/delete-by-id/delete-by-id.component';
import { CommonModule } from '@angular/common';
import { CreateInterfaceRequest } from '../../../core/models/requests/interface_requests/create.interface.request';
import { map } from 'rxjs/operators';

@Component({
  selector: 'app-interface-page',
  standalone: true,
  imports: [CommonModule, VisualizeAllComponent, VisualizeByIdComponent, CreateInterfaceComponent, DeleteByIdComponent],
  templateUrl: './interface-page.component.html',
  styleUrl: './interface-page.component.css'
})
export class InterfacePageComponent {
  interfaces: GetInterfaceResponse[] = [];
  hasSearched: boolean = false;
  showVisualizeByIdInput: boolean = false;
  showCreateInterfaceForm: boolean = false;
  showDeleteByIdInput: boolean = false;

  constructor(public interfaceService: InterfaceService) { }

  onVisualizarTodos() {
    this.hasSearched = true;
    this.showVisualizeByIdInput = false;
    this.showCreateInterfaceForm = false;
    this.showDeleteByIdInput = false;
    this.interfaceService.getAllInterfaces().subscribe({
      next: (data: GetInterfaceResponse[]) => {
        this.interfaces = data;
      },
      error: (err: any) => {
        console.error('Error al obtener interfaces:', err);
        this.interfaces = [];
      }
    });
  }

  onVisualizarPorId() {
    this.showVisualizeByIdInput = true;
    this.showCreateInterfaceForm = false;
    this.showDeleteByIdInput = false;
    this.interfaces = [];
  }

  onCrear() {
    this.showCreateInterfaceForm = true;
    this.showVisualizeByIdInput = false;
    this.showDeleteByIdInput = false;
    this.interfaces = [];
  }

  onInterfaceCreated(_data: CreateInterfaceRequest) {
    this.showCreateInterfaceForm = false;
    this.onVisualizarTodos();
  }

  closeCreateInterfaceForm() {
    this.showCreateInterfaceForm = false;
  }

  onEliminar() {
    this.showDeleteByIdInput = true;
    this.showCreateInterfaceForm = false;
    this.showVisualizeByIdInput = false;
    this.interfaces = [];
  }

  closeDeleteByIdInput() {
    this.showDeleteByIdInput = false;
  }

  onInterfaceDeleted() {
    setTimeout(() => {
      this.onVisualizarTodos();
      this.showDeleteByIdInput = false;
    }, 4000);
  }

  deleteInterfaceVoid(id: string) {
    return this.interfaceService.deleteInterface(id).pipe(map(() => undefined));
  }
}
