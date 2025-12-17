import { CommonModule } from '@angular/common';
import { Component, OnInit, Output, EventEmitter } from '@angular/core';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';

interface ParameterData {
  name: string;
  type: string;
  instance: string;
}

@Component({
  selector: 'app-create-parameter',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './create-parameter.component.html',
  styleUrls: ['./create-parameter.component.scss']
})
export class CreateParameterComponent implements OnInit {
  parameterForm: FormGroup;
  @Output() formSubmit = new EventEmitter<ParameterData>();
  @Output() cancel = new EventEmitter<void>();

  constructor(private fb: FormBuilder) {
    this.parameterForm = this.fb.group({
      name: ['', Validators.required],
      type: ['', Validators.required],
      instance: ['']
    });
  }

  ngOnInit(): void {}

  onSubmit(): void {
    if (this.parameterForm.valid) {
      this.formSubmit.emit(this.parameterForm.value as ParameterData);
      this.parameterForm.reset();
    }
  }

  onCancel(): void {
    this.cancel.emit();
  }
}