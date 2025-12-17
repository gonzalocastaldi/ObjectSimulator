import { Component, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { MethodExecutionService } from '../../core/services/method.execution.service';
import { ExecutionRequest } from '../../core/models/requests/method_execution_requests/method.execution.request';
import { DomSanitizer, SafeHtml } from '@angular/platform-browser';

@Component({
  selector: 'app-execute-method',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './execute-method.component.html',
  styleUrls: ['./execute-method.component.scss']
})
export class ExecuteMethodComponent implements OnInit {
  executionForm: FormGroup;
  executionResult: string | SafeHtml = '';
  showSuccessAlert = false;
  showErrorAlert = false;
  errorMessage = '';
  resultIsHtml = false;
  availableFormats: string[] = [];

  constructor(
    private fb: FormBuilder,
    private methodExecutionService: MethodExecutionService,
    private sanitizer: DomSanitizer,
  ) {
    this.executionForm = this.fb.group({
      referenceType: ['', Validators.required],
      objectToCreateType: ['', Validators.required],
      referenceMethodToExecute: ['', Validators.required],
      format: ['text/plain', Validators.required],
      apiKey: ['']
    });
  }

  ngOnInit(): void {
    this.loadAvailableFormats();
  }

  loadAvailableFormats(): void {
    this.methodExecutionService.getAvailableFormats().subscribe({
      next: (formats) => {
        this.availableFormats = formats;
        if (!this.availableFormats.includes(this.executionForm.value.format) && this.availableFormats.length > 0) {
          this.executionForm.get('format')?.setValue(this.availableFormats[0]);
        }
      },
      error: (err) => {
        console.error('Error al obtener formatos disponibles:', err);
        this.showAlert('Error al cargar formatos. Revise su backend.', 'error');
      }
    });
  }

  onExecute(): void {
    this.showSuccessAlert = false;
    this.showErrorAlert = false;
    this.errorMessage = '';
    this.executionResult = '';
    this.resultIsHtml = false;

    if (this.executionForm.invalid) {
      this.showAlert('Por favor, completa todos los campos requeridos.', 'error');
      return;
    }

    if (!this.executionForm.value.apiKey || this.executionForm.value.apiKey.trim() === '') {
      this.showAlert('Debe ingresar una API Key para ejecutar el método.', 'error');
      return;
    }

    const selectedFormat = this.executionForm.value.format;
    if (!this.availableFormats.includes(selectedFormat)) {
      this.showAlert('Se debe agregar el .dll correspondiente para el formato seleccionado.', 'error');
      return;
    }

    const request: ExecutionRequest = {
      referenceType: this.executionForm.value.referenceType,
      objectToCreateType: this.executionForm.value.objectToCreateType,
      referenceMethodToExecute: this.executionForm.value.referenceMethodToExecute,
    };
    const format = selectedFormat;
    const apiKey = this.executionForm.value.apiKey;

    this.methodExecutionService.runExecution(request, format, apiKey).subscribe({
      next: (response: string) => {
        this.showAlert('Simulación exitosa.', 'success');
        if (format === 'text/html') {
          this.executionResult = this.sanitizer.bypassSecurityTrustHtml(response);
          this.resultIsHtml = true;
        } else {
          this.executionResult = response;
          this.resultIsHtml = false;
        }
      },
      error: (err: any) => {
        console.error('Error en la ejecución:', err);
        const backendMsg = err.error?.message?.toLowerCase() || err.message?.toLowerCase() || '';
        if (err.status === 401 || err.status === 403 || backendMsg.includes('api key') || backendMsg.includes('unauthorized')) {
          this.showAlert('La API Key es inválida.', 'error');
        } else {
          this.showAlert(err.error?.message || err.message || 'Error desconocido en la ejecución.', 'error');
        }
        this.executionResult = '';
      }
    });
  }

  private showAlert(message: string, type: 'success' | 'error'): void {
    if (type === 'success') {
      this.showSuccessAlert = true;
      this.showErrorAlert = false;
    } else {
      this.showErrorAlert = true;
      this.showSuccessAlert = false;
    }
    this.errorMessage = message;
    setTimeout(() => {
      this.showSuccessAlert = false;
      this.showErrorAlert = false;
      this.errorMessage = '';
    }, 5000);
  }

  public getDisplayNameForFormat(format: string): string {
    switch (format) {
      case 'text/plain':
        return 'Texto Plano';
      case 'text/html':
        return 'HTML';
      default:
        return format;
    }
  }
} 