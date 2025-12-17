import { CommonModule } from '@angular/common';
import { Component, OnInit, Output, EventEmitter } from '@angular/core';
import { FormBuilder, FormGroup, FormsModule, ReactiveFormsModule, Validators } from '@angular/forms';
import { CreateNamespaceRequest } from '../../../core/models/requests/namespace_requests/create.namespace.request';
import { NamespaceService } from '../../../core/services/namespace.service';

@Component({
  selector: 'app-create-namespace',
  standalone: true,
  imports: [CommonModule, FormsModule, ReactiveFormsModule],
  templateUrl: './create-namespace.component.html',
  styleUrls: ['./create-namespace.component.scss']
})
export class CreateNamespaceComponent implements OnInit {
  namespaceForm: FormGroup;
  @Output() formSubmit = new EventEmitter<CreateNamespaceRequest>();
  @Output() cancel = new EventEmitter<void>();

  showSuccessAlert = false;
  showErrorAlert = false;
  errorMessage = '';

  constructor(
    private fb: FormBuilder,
    private namespaceService: NamespaceService
  ) {
    this.namespaceForm = this.fb.group({
      name: ['', Validators.required],
      parent: ['']
    });
  }

  ngOnInit(): void {}

  onSubmit(): void {
    if (this.namespaceForm.valid) {
      const namespaceData: CreateNamespaceRequest = this.namespaceForm.value;

      if (namespaceData.parent === '') {
        namespaceData.parent = null;
      }

      this.namespaceService.createNamespace(namespaceData).subscribe({
        next: (response) => {
          this.showSuccessAlert = true;
          this.showErrorAlert = false;
          this.formSubmit.emit(namespaceData);
          this.resetForm();
          setTimeout(() => {
            this.showSuccessAlert = false;
          }, 5000);
        },
        error: (err) => {
          this.showErrorAlert = true;
          this.showSuccessAlert = false;
          this.errorMessage = err.error?.message || err.message || 'Error al crear el namespace';
        }
      });
    }
  }

  onCancel(): void {
    this.cancel.emit();
    this.resetForm();
  }

  private resetForm(): void {
    this.namespaceForm.reset();
    this.showSuccessAlert = false;
    this.showErrorAlert = false;
  }
} 