import { CommonModule } from '@angular/common';
import { Component, OnInit, Output, EventEmitter } from '@angular/core';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { CreateInterfaceMethodRequest } from '../../../core/models/requests/method_requests/create.interface.method.request';
import { CreateInterfaceRequest } from '../../../core/models/requests/interface_requests/create.interface.request';
import { InterfaceService } from '../../../core/services/interface.service';
import { CreateInterfaceMethodComponent } from '../create-interface-method/create-interface-method.component';

@Component({
  selector: 'app-create-interface',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, CreateInterfaceMethodComponent],
  templateUrl: './create-interface.component.html',
  styleUrls: ['./create-interface.component.scss']
})
export class CreateInterfaceComponent implements OnInit {
  interfaceForm: FormGroup;
  methods: CreateInterfaceMethodRequest[] = [];
  showMethodModal = false;
  @Output() formSubmit = new EventEmitter<CreateInterfaceRequest>();
  @Output() cancel = new EventEmitter<void>();

  alertMessage: string = '';
  alertType: 'success' | 'error' = 'success';

  constructor(private fb: FormBuilder, private interfaceService: InterfaceService) {
    this.interfaceForm = this.fb.group({
      name: ['', Validators.required],
      namespace: ['', Validators.required]
    });
  }

  ngOnInit(): void {}

  private showAlert(message: string, type: 'success' | 'error') {
    this.alertMessage = message;
    this.alertType = type;
    setTimeout(() => {
      this.alertMessage = '';
    }, 5000);
  }

  onSubmit(): void {
    if (this.interfaceForm.valid && this.methods.length > 0) {
      const interfaceData: CreateInterfaceRequest = {
        ...this.interfaceForm.value,
        interfaceMethods: this.methods
      };

      this.interfaceService.createInterface(interfaceData).subscribe({
        next: () => {
          this.showAlert('Interfaz creada exitosamente.', 'success');
          this.formSubmit.emit(interfaceData);
          this.resetForm();
        },
        error: (err) => {
          console.error('Error al crear la interfaz:', err);
          const errorMessage = err.error?.message || err.error?.Message || 'Error al crear la interfaz.';
          this.showAlert(errorMessage, 'error');
        }
      });
    }
  }

  onCancel(): void {
    this.cancel.emit();
    this.resetForm();
  }

  private resetForm(): void {
    this.interfaceForm.reset();
    this.methods = [];
    this.showMethodModal = false;
  }

  openMethodModal(): void {
    this.showMethodModal = true;
  }

  closeMethodModal(): void {
    this.showMethodModal = false;
  }

  addMethod(method: CreateInterfaceMethodRequest): void {
    this.methods.push(method);
    this.closeMethodModal();
  }

  removeMethod(index: number): void {
    this.methods.splice(index, 1);
  }
}
