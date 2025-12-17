import { Component } from '@angular/core';
import { MethodService } from '../../../core/services/method.service';
import { GetMethodResponse } from '../../../core/models/responses/method_responses/get.method.response';
import { VisualizeAllComponent } from '../../../components/visualize_all/visualize-all.component';
import { VisualizeByIdComponent } from '../../../components/visualize_by_id/visualize-by-id.component';
import { CreateMethodComponent } from '../../../components/create_object/create_method/create-method.component';
import { DeleteByIdComponent } from '../../../components/delete-by-id/delete-by-id.component';
import { CommonModule } from '@angular/common';
import { CreateMethodRequest } from '../../../core/models/requests/method_requests/create.method.request';

@Component({
  selector: 'app-method-page',
  standalone: true,
  imports: [CommonModule, VisualizeAllComponent, VisualizeByIdComponent, CreateMethodComponent, DeleteByIdComponent],
  templateUrl: './method-page.component.html',
  styleUrl: './method-page.component.css'
})
export class MethodPageComponent {
  methods: GetMethodResponse[] = [];
  hasSearched: boolean = false;
  showVisualizeByIdInput: boolean = false;
  showCreateMethodForm: boolean = false;
  showDeleteByIdInput: boolean = false;

  constructor(
    public methodService: MethodService,
  ) { }

  onVisualizarTodos() {
    this.hasSearched = true;
    this.showVisualizeByIdInput = false;
    this.showCreateMethodForm = false;
    this.showDeleteByIdInput = false;
    this.methods = [];

    this.methodService.getAllMethods().subscribe({
      next: (data: GetMethodResponse[]) => {
        this.methods = data;
        console.log('Métodos obtenidos:', this.methods);
      },
      error: (err: any) => {
        console.error('Error al obtener métodos:', err);
        alert('Error al obtener métodos.');
        this.methods = [];
      }
    });
  }

  onVisualizarPorId() {
    this.showVisualizeByIdInput = true;
    this.hasSearched = false;
    this.showCreateMethodForm = false;
    this.showDeleteByIdInput = false;
    this.methods = [];
  }

  onCrear() {
    this.showCreateMethodForm = true;
    this.hasSearched = false;
    this.showVisualizeByIdInput = false;
    this.showDeleteByIdInput = false;
    this.methods = [];
  }

  onMethodCreated(methodData: CreateMethodRequest): void {
    this.showCreateMethodForm = false;
  }

  closeCreateMethodForm(): void {
    this.showCreateMethodForm = false;
  }

  onEliminar() {
    this.showDeleteByIdInput = true;
    this.hasSearched = false;
    this.showVisualizeByIdInput = false;
    this.showCreateMethodForm = false;
    this.methods = [];
  }

  closeDeleteByIdInput(): void {
    setTimeout(() => {
      this.onVisualizarTodos();
      this.showDeleteByIdInput = false;
    }, 4000); 
  }
}
