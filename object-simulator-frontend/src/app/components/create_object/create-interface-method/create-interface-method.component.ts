import { CommonModule } from '@angular/common';
import { Component, OnInit, Output, EventEmitter } from '@angular/core';
import { FormBuilder, FormGroup, FormsModule, ReactiveFormsModule, Validators } from '@angular/forms';
import { CreateParameterRequest } from '../../../core/models/requests/parameter_requests/create.parameter.request';
import { CreateInterfaceMethodRequest } from '../../../core/models/requests/method_requests/create.interface.method.request';
import { CreateParameterComponent } from '../create_parameter/create-parameter.component';

@Component({
  selector: 'app-create-interface-method',
  standalone: true,
  imports: [CommonModule, FormsModule, ReactiveFormsModule, CreateParameterComponent],
  templateUrl: './create-interface-method.component.html',
  styleUrls: ['./create-interface-method.component.scss']
})
export class CreateInterfaceMethodComponent implements OnInit {
  methodForm: FormGroup;
  parameters: CreateParameterRequest[] = [];
  showParameterModal = false;
  @Output() formSubmit = new EventEmitter<CreateInterfaceMethodRequest>();
  @Output() cancel = new EventEmitter<void>();

  constructor(private fb: FormBuilder) {
    this.methodForm = this.fb.group({
      name: ['', Validators.required],
      returnType: ['', Validators.required]
    });
  }

  ngOnInit(): void {}

  onSubmit(): void {
    if (this.methodForm.valid) {
      const methodData: CreateInterfaceMethodRequest = {
        ...this.methodForm.value,
        parameters: this.parameters
      };
      this.formSubmit.emit(methodData);
      this.resetForm();
    }
  }

  onCancel(): void {
    this.cancel.emit();
    this.resetForm();
  }

  private resetForm(): void {
    this.methodForm.reset();
    this.parameters = [];
    this.showParameterModal = false;
  }

  openParameterModal(): void {
    this.showParameterModal = true;
  }

  closeParameterModal(): void {
    this.showParameterModal = false;
  }

  addParameter(parameter: CreateParameterRequest): void {
    if (typeof parameter.instance !== 'string') {
      parameter.instance = '';
    }
    this.parameters.push(parameter);
    this.closeParameterModal();
  }

  removeParameter(index: number): void {
    this.parameters.splice(index, 1);
  }
}
