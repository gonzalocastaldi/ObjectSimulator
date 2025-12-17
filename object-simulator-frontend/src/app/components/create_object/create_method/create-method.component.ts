import { CommonModule } from '@angular/common';
import { Component, OnInit, Output, EventEmitter, Input } from '@angular/core';
import { FormBuilder, FormGroup, FormsModule, ReactiveFormsModule, Validators } from '@angular/forms';
import { CreateParameterRequest } from '../../../core/models/requests/parameter_requests/create.parameter.request';
import { CreateVariableRequest } from '../../../core/models/requests/variable_requests/create.variable.request';
import { CreateParameterComponent } from '../create_parameter/create-parameter.component';
import { CreateVariableComponent } from '../create_variable/create-variable.component';
import { CreateMethodRequest } from '../../../core/models/requests/method_requests/create.method.request';
import { MethodService } from '../../../core/services/method.service';

@Component({
  selector: 'app-create-method',
  standalone: true,
  imports: [CommonModule, FormsModule, ReactiveFormsModule, CreateParameterComponent, CreateVariableComponent],
  templateUrl: './create-method.component.html',
  styleUrls: ['./create-method.component.scss']
})
export class CreateMethodComponent implements OnInit {
  methodForm!: FormGroup;
  @Input() standalone: boolean = true;
  @Output() formSubmit = new EventEmitter<CreateMethodRequest>();
  @Output() cancel = new EventEmitter<void>();

  accessModifiers = ['public', 'private', 'protected'];
  parameters: CreateParameterRequest[] = [];
  localVariables: CreateVariableRequest[] = [];
  invokedMethods: string[] = [];
  newInvokeMethod: string = '';

  showParameterModal = false;
  showVariableModal = false;
  showSuccessAlert = false;
  showErrorAlert = false;
  errorMessage = '';

  constructor(
    private fb: FormBuilder,
    private methodService: MethodService
    ) {}

    ngOnInit(): void {
    const formConfig: { [key: string]: any } = {
      name: ['', Validators.required],
      returnType: ['', Validators.required],
      isAbstract: [false],
      isSealed: [false],
      isStatic: [false],
      isVirtual: [false],
      isOverride: [false],
      accessModifier: ['public', Validators.required]
    };

    if (this.standalone) {
      formConfig['classId'] = ['', Validators.required];
    }

    this.methodForm = this.fb.group(formConfig);
  }

  onSubmit(): void {
    if (this.methodForm.valid) {
      const baseData = this.methodForm.value;
      const methodData: CreateMethodRequest = {
        ...baseData,
        parameters: this.parameters,
        localVariables: this.localVariables,
        invokedMethods: this.invokedMethods
      };

      if (this.standalone) {
        const classId = baseData.classId;
        const { classId: _, ...requestData } = methodData as any;

        this.methodService.createMethod(classId, requestData).subscribe({
          next: () => {
            this.showSuccessAlert = true;
            this.showErrorAlert = false;
            this.formSubmit.emit(requestData);
            this.resetForm();
            setTimeout(() => {
              this.showSuccessAlert = false;
            }, 5000);
          },
          error: (err) => {
            this.showErrorAlert = true;
            this.showSuccessAlert = false;
            this.errorMessage = err.error?.message || err.message || 'Error al crear el método';
          }
        });
      } else {
        this.formSubmit.emit(methodData);
        this.resetForm();
      }
    }
  }

  onCancel(): void {
    this.cancel.emit();
    this.resetForm();
  }

  private resetForm(): void {
    this.methodForm.reset();
    this.parameters = [];
    this.localVariables = [];
    this.invokedMethods = [];
    this.showParameterModal = false;
    this.showVariableModal = false;
    this.showSuccessAlert = false;
    this.showErrorAlert = false;
  }

  openParameterModal(): void {
    this.showParameterModal = true;
  }

  openVariableModal(): void {
    this.showVariableModal = true;
  }

  closeParameterModal(): void {
    this.showParameterModal = false;
  }

  closeVariableModal(): void {
    this.showVariableModal = false;
  }

  addParameter(parameter: CreateParameterRequest): void {
    if (typeof parameter.instance !== 'string') {
      parameter.instance = '';
    }
    this.parameters.push(parameter);
    this.closeParameterModal();
  }

  addVariable(variable: CreateVariableRequest): void {
    if (typeof variable.instance !== 'string') {
      variable.instance = '';
    }
    this.localVariables.push(variable);
    this.closeVariableModal();
  }

  addInvokeMethod(): void {
    if (this.newInvokeMethod.trim()) {
      this.invokedMethods.push(this.newInvokeMethod.trim());
      this.newInvokeMethod = '';
    }
  }

  removeParameter(index: number): void {
    this.parameters.splice(index, 1);
  }

  removeVariable(index: number): void {
    this.localVariables.splice(index, 1);
  }

  removeInvokeMethod(index: number): void {
    this.invokedMethods.splice(index, 1);
  }
}
