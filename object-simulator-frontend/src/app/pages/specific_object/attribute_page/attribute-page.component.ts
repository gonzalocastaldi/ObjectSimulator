import { Component } from '@angular/core';
import { GetAttributeResponse } from '../../../core/models/responses/attribute_responses/get.attribute.response';
import { AttributeService } from '../../../core/services/attribute.service';
import { CommonModule } from '@angular/common';
import { CreateAttributeComponent } from '../../../components/create_object/create_attribute/create-attribute.component';
import { DeleteByIdComponent } from '../../../components/delete-by-id/delete-by-id.component';
import { VisualizeAllComponent } from '../../../components/visualize_all/visualize-all.component';
import { VisualizeByIdComponent } from '../../../components/visualize_by_id/visualize-by-id.component';
import { CreateAttributeRequest } from '../../../core/models/requests/attribute_requests/create.attribute.request';
import { UpdateAttributeComponent } from '../../../components/update-attribute/update-attribute.component';
import { map } from 'rxjs/operators';

@Component({
  selector: 'app-attribute-page',
  standalone: true,
  imports: [
    CommonModule, CreateAttributeComponent, DeleteByIdComponent, VisualizeAllComponent, VisualizeByIdComponent, UpdateAttributeComponent],
  templateUrl: './attribute-page.component.html',
  styleUrl: './attribute-page.component.css'
})
export class AttributePageComponent {
  attributes: GetAttributeResponse[] = [];
  hasSearched: boolean = false;
  showVisualizeByIdInput: boolean = false;
  showCreateAttributeForm: boolean = false;
  showDeleteByIdInput: boolean = false;
  showUpdateAttributeForm: boolean = false;

  constructor(public attributeService: AttributeService) { }
  
  onVisualizarTodos() {
        this.hasSearched = true;
        this.showVisualizeByIdInput = false;
        this.showCreateAttributeForm = false;
        this.showDeleteByIdInput = false;
        this.showUpdateAttributeForm = false;
        this.attributeService.getAllAttributes().subscribe({
          next: (data: GetAttributeResponse[]) => {
            this.attributes = data;
            console.log('Atributos obtenidos:', this.attributes);
          },
          error: (err: any) => {
            console.error('Error al obtener atributos:', err);
            this.attributes = [];
          }
        });
  }
  onVisualizarPorId() {
    this.showVisualizeByIdInput = true;
    this.showCreateAttributeForm = false;
    this.showDeleteByIdInput = false;
    this.showUpdateAttributeForm = false;
    this.attributes = [];
  }

  onCrear() {
    this.showCreateAttributeForm = true;
    this.showVisualizeByIdInput = false;
    this.attributes = [];
    this.showDeleteByIdInput = false;
    this.showUpdateAttributeForm = false;
  }

    onAttributeCreated(classData: CreateAttributeRequest) {
      this.showCreateAttributeForm = false;
      this.onVisualizarTodos();
    }

    closeCreateAttributeForm() {
      this.showCreateAttributeForm = false;
    }

    onModificar() {
      this.showUpdateAttributeForm = true;
      this.showCreateAttributeForm = false;
      this.showVisualizeByIdInput = false;
      this.showDeleteByIdInput = false;
      this.attributes = [];
    }
  
    onAttributeUpdated() {
      this.showUpdateAttributeForm = false;
      this.onVisualizarTodos();
    }
  
    closeUpdateAttributeForm() {
      this.showUpdateAttributeForm = false;
    }
  
    onEliminar() {
      this.showDeleteByIdInput = true;
      this.showCreateAttributeForm = false;
      this.showVisualizeByIdInput = false;
      this.showUpdateAttributeForm = false;
      this.attributes = [];
    }
  
    closeDeleteByIdInput() {
      this.showDeleteByIdInput = false;
    }
  
    onAttributeDeleted() {
      setTimeout(() => {
        this.onVisualizarTodos();
        this.showDeleteByIdInput = false;
      }, 4000); 
    }

    deleteAttributeVoid(id: string) {
      return this.attributeService.deleteAttribute(id).pipe(map(() => undefined));
    }
}
