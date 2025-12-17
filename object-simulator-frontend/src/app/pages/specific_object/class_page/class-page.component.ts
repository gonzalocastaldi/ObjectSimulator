import { Component } from '@angular/core';
import { ClassService } from '../../../core/services/class.service';
import { GetClassResponse } from '../../../core/models/responses/class_responses/get.class.response';
import { VisualizeAllComponent } from '../../../components/visualize_all/visualize-all.component';
import { VisualizeByIdComponent } from '../../../components/visualize_by_id/visualize-by-id.component';
import { CommonModule } from '@angular/common';
import { CreateClassComponent } from '../../../components/create_object/create_class/create-class.component';
import { CreateClassRequest } from '../../../core/models/requests/class_requests/create.class.request';
import { DeleteByIdComponent } from '../../../components/delete-by-id/delete-by-id.component';
import { UpdateClassComponent } from '../../../components/update_class/update_class/update-class.component';
import { map } from 'rxjs/operators';

@Component({
  selector: 'app-class-page',
  standalone: true,
  imports: [CommonModule, VisualizeAllComponent, VisualizeByIdComponent, CreateClassComponent, DeleteByIdComponent, UpdateClassComponent],
  templateUrl: './class-page.component.html',
  styleUrl: './class-page.component.css'
})

export class ClassPageComponent {
  classes: GetClassResponse[] = [];
  hasSearched: boolean = false;
  showVisualizeByIdInput: boolean = false;
  showCreateClassForm: boolean = false;
  showDeleteByIdInput: boolean = false;
  showUpdateClassForm: boolean = false;
  classIdToUpdate: string | null = null;

  constructor(public classService: ClassService) { }

  onVisualizarTodos() {
    this.hasSearched = true;
    this.showVisualizeByIdInput = false;
    this.showCreateClassForm = false;
    this.showDeleteByIdInput = false;
    this.showUpdateClassForm = false;
    this.classIdToUpdate = null;
    this.classService.getAllClasses().subscribe({
      next: (data: GetClassResponse[]) => {
        this.classes = data;
        console.log('Clases obtenidas:', this.classes);
      },
      error: (err: any) => {
        console.error('Error al obtener clases:', err);
        this.classes = [];
      }
    });
  }

  onVisualizarPorId() {
    this.showVisualizeByIdInput = true;
    this.showCreateClassForm = false;
    this.showDeleteByIdInput = false;
    this.showUpdateClassForm = false;
    this.classIdToUpdate = null;
    this.classes = [];
  }

  onCrear() {
    this.showCreateClassForm = true;
    this.showVisualizeByIdInput = false;
    this.classes = [];
    this.showDeleteByIdInput = false;
    this.showUpdateClassForm = false;
    this.classIdToUpdate = null;
  }

  onClassCreated(classData: CreateClassRequest) {
    // Ya no necesitamos hacer nada aquí, el componente hijo maneja la creación
    this.showCreateClassForm = false; // Cerrar formulario de creación al completar
    this.onVisualizarTodos(); // Opcional: recargar lista después de crear
  }

  closeCreateClassForm() {
    this.showCreateClassForm = false;
  }

  onEliminar() {
    this.showDeleteByIdInput = true;
    this.showCreateClassForm = false;
    this.showVisualizeByIdInput = false;
    this.showUpdateClassForm = false;
    this.classIdToUpdate = null;
    this.classes = [];
  }

  closeDeleteByIdInput() {
    this.showDeleteByIdInput = false;
  }

  onModificar() {
    this.showUpdateClassForm = true;
    this.showCreateClassForm = false;
    this.showDeleteByIdInput = false;
    this.showVisualizeByIdInput = false;
    // Selecciona el primer id de la lista si hay clases
    this.classIdToUpdate = this.classes.length > 0 ? this.classes[0].id : null;
  }

  closeUpdateClassForm() {
    this.showUpdateClassForm = false;
    this.classIdToUpdate = null;
  }

  onClassDeleted() {
    setTimeout(() => {
      this.onVisualizarTodos();
      this.showDeleteByIdInput = false;
    }, 4000); 
  }

  deleteClassByIdVoid(id: string) {
    return this.classService.deleteClassById(id).pipe(map(() => undefined));
  }
}
