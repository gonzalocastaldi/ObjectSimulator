import { Component } from '@angular/core';
import { CreateClassRequest } from '../../core/models/requests/class_requests/create.class.request';
import { UpdateClassRequest } from '../../core/models/requests/class_requests/update.class.request';

@Component({
  selector: 'app-class',
  templateUrl: './class.component.html',
  styleUrls: ['./class.component.scss']
})
export class ClassComponent {
  showCreateClassForm = false;
  showUpdateClassForm = false;
  selectedClassIdForUpdate: string | null = null;        

  toggleCreateClassForm(): void {
    this.showCreateClassForm = !this.showCreateClassForm;
    this.showUpdateClassForm = false;
  }

  toggleUpdateClassForm(): void {
    this.showUpdateClassForm = !this.showUpdateClassForm;
    this.showCreateClassForm = false;
    this.selectedClassIdForUpdate = 'CLASE_ID_EJEMPLO_PARA_MODIFICAR';
  }

  onClassCreated(classData: CreateClassRequest): void {
    console.log('Clase creada:', classData);
    this.toggleCreateClassForm();
  }

  onClassUpdated(classData: UpdateClassRequest): void {
    console.log('Clase actualizada:', classData);
    this.toggleUpdateClassForm();
  }
} 