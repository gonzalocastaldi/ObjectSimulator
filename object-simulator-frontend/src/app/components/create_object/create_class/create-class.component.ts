import { CommonModule } from '@angular/common';
import { Component, OnInit, Output, EventEmitter } from '@angular/core';
import { FormsModule, ReactiveFormsModule, FormBuilder, FormGroup, Validators } from '@angular/forms';
import { CreateAttributeRequest } from '../../../core/models/requests/attribute_requests/create.attribute.request';
import { CreateMethodRequest } from '../../../core/models/requests/method_requests/create.method.request';
import { CreateAttributeComponent } from '../create_attribute/create-attribute.component';
import { CreateMethodComponent } from '../create_method/create-method.component';
import { CreateClassRequest } from '../../../core/models/requests/class_requests/create.class.request';
import { ClassService } from '../../../core/services/class.service';

@Component({
  selector: 'app-create-class',
  standalone: true,
  imports: [CommonModule, FormsModule, ReactiveFormsModule, CreateAttributeComponent, CreateMethodComponent],
  templateUrl: './create-class.component.html',
  styleUrls: ['./create-class.component.scss']
})
export class CreateClassComponent implements OnInit {
  classForm: FormGroup;
  @Output() formSubmit = new EventEmitter<CreateClassRequest>();
  @Output() cancel = new EventEmitter<void>();

  attributes: CreateAttributeRequest[] = [];
  methods: CreateMethodRequest[] = [];
  interfaces: string[] = [];
  newInterface: string = '';

  showAttributeModal = false;
  showMethodModal = false;

  alertMessage: string = '';
  alertType: 'success' | 'error' = 'success';

  constructor(
    private fb: FormBuilder,
    private classService: ClassService
  ) {
    this.classForm = this.fb.group({
      name: ['', Validators.required],
      namespace: ['', Validators.required],
      parentClass: [''],
      isAbstract: [false],
      isSealed: [false]
    });
  }

  ngOnInit(): void {}

  private showAlert(message: string, type: 'success' | 'error') {
    this.alertMessage = message;
    this.alertType = type;
    // Ocultar la alerta después de 5 segundos
    setTimeout(() => {
      this.alertMessage = '';
    }, 5000);
  }

  onSubmit(): void {
    if (this.classForm.valid) {
      const classData: CreateClassRequest = {
        ...this.classForm.value,
        attributes: this.attributes,
        methods: this.methods,
        interfaces: this.interfaces
      };

      // Si el campo 'parentClass' está vacío, establecerlo a null
      if (classData.parentClass === '') {
        classData.parentClass = null;
      }

      this.classService.createClass(classData).subscribe({
        next: (response) => {
          console.log('Clase creada:', response);
          this.showAlert('Clase creada exitosamente.', 'success');
          this.classForm.reset();
          this.attributes = [];
          this.methods = [];
          this.interfaces = [];
        },
        error: (err) => {
          console.error('Error al crear la clase:', err);
          const errorMessage = err.error?.message || 'Error al crear la clase.';
          this.showAlert(errorMessage, 'error');
        }
      });
    }
  }

  onCancel(): void {
    this.cancel.emit();
  }

  openAttributeModal(): void {
    this.showAttributeModal = true;
  }

  closeAttributeModal(): void {
    this.showAttributeModal = false;
  }

  openMethodModal(): void {
    this.showMethodModal = true;
  }

  closeMethodModal(): void {
    this.showMethodModal = false;
  }

  addAttribute(attribute: CreateAttributeRequest): void {
    this.attributes.push(attribute);
    this.closeAttributeModal();
  }

  removeAttribute(index: number): void {
    this.attributes.splice(index, 1);
  }

  addMethod(method: CreateMethodRequest): void {
    this.methods.push(method);
    this.closeMethodModal();
  }

  removeMethod(index: number): void {
    this.methods.splice(index, 1);
  }

  addInterface(): void {
    if (this.newInterface && !this.interfaces.includes(this.newInterface)) {
      this.interfaces.push(this.newInterface);
      this.newInterface = '';
    }
  }

  removeInterface(index: number): void {
    this.interfaces.splice(index, 1);
  }
}