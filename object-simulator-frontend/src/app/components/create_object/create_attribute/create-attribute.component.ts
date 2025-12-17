import { Component, OnInit, Output, EventEmitter, Input } from '@angular/core';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { CreateAttributeRequest } from '../../../core/models/requests/attribute_requests/create.attribute.request';
import { ClassService } from '../../../core/services/class.service';
import { AttributeService } from '../../../core/services/attribute.service';
import { GetClassResponse } from '../../../core/models/responses/class_responses/get.class.response';
import { HttpErrorResponse } from '@angular/common/http';

@Component({
  selector: 'app-create-attribute',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './create-attribute.component.html',
  styleUrls: ['./create-attribute.component.scss']
})
export class CreateAttributeComponent implements OnInit {
  attributeForm!: FormGroup;
  @Input() embedded = false;
  @Output() formSubmit = new EventEmitter<CreateAttributeRequest>();
  @Output() cancel = new EventEmitter<void>();

  accessModifiers: Array<'public' | 'private' | 'protected'> = ['public', 'private', 'protected'];
  classes: GetClassResponse[] = [];
  loading = false;
  
  alertMessage: string = '';
  alertType: 'success' | 'error' | 'danger' = 'success';
  cancelCreation: any;

  constructor(
    private fb: FormBuilder,
    private classService: ClassService,
    private attributeService: AttributeService
  ) { }

  ngOnInit(): void {
    this.attributeForm = this.fb.group({
      ...(this.embedded ? {} : {
        classId: ['', [
          Validators.required,
          Validators.pattern(/^[0-9a-f]{8}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{12}$/i)
        ]]
      }),
      name: ['', Validators.required],
      type: ['', Validators.required],
      instance: ['', Validators.required],
      accessModifier: ['public', Validators.required]
    });
    if (!this.embedded) {
      this.loadClasses();
    }
  }

  private showAlert(message: string, type: 'success' | 'error' | 'danger'): void {
    this.alertMessage = message;
    this.alertType = type;
    setTimeout(() => {
      this.alertMessage = '';
    }, 5000);
  }

  loadClasses(): void {
    this.loading = true;
    this.classService.getAllClasses().subscribe({
      next: (data: GetClassResponse[]) => {
        this.classes = data;
        this.loading = false;
      },
      error: (error: HttpErrorResponse) => {
        console.error('Error fetching classes:', error);
        this.loading = false;
      }
    });
  }

  onSubmit(): void {
    if (this.attributeForm.valid) {
      if (this.embedded) {
        const attributeData: CreateAttributeRequest = this.attributeForm.value;
        this.formSubmit.emit(attributeData);
        this.attributeForm.reset({ accessModifier: 'public' });
      } else {
        this.showAlert('Creando atributo...', 'success');
        const { classId, ...formData } = this.attributeForm.value;
        const attributeData: CreateAttributeRequest = formData;

        this.attributeService.createAttribute(classId, attributeData).subscribe({
          next: (response) => {
            console.log('Atributo creado:', response);
            this.showAlert('Atributo creado exitosamente.', 'success');
            this.attributeForm.reset({ accessModifier: 'public' });
            this.formSubmit.emit(attributeData);
          },
          error: (err: HttpErrorResponse) => {
            console.error('Error al crear el atributo:', err);
            const errorMessage = err.error?.message || 'Error al crear el atributo.';
            this.showAlert(errorMessage, 'error');
          }
        });
      }
    }
  }

  onCancel(): void {
    this.cancel.emit();
    this.attributeForm.reset();
    this.attributeForm.get('classId')?.setValue('');
    this.attributeForm.get('accessModifier')?.setValue('public');
  }

  hideAlertAfterDelay(): void {
    setTimeout(() => {
      this.alertMessage = '';
    }, 5000);
  }
}
