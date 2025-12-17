import { CommonModule } from '@angular/common';
import { Component, OnInit, Output, EventEmitter } from '@angular/core';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';

interface VariableData {
  name: string;
  type: string;
  accessModifier: 'public' | 'private' | 'protected';
  instance: string;
}

@Component({
  selector: 'app-create-variable',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './create-variable.component.html',
  styleUrls: ['./create-variable.component.scss']
})
export class CreateVariableComponent implements OnInit {
  variableForm: FormGroup;
  @Output() formSubmit = new EventEmitter<VariableData>();
  @Output() cancel = new EventEmitter<void>();

  constructor(private fb: FormBuilder) {
    this.variableForm = this.fb.group({
      name: ['', Validators.required],
      type: ['', Validators.required],
      accessModifier: ['public'],
      instance: ['']
    });
  }

  ngOnInit(): void {}

  onSubmit(): void {
    if (this.variableForm.valid) {
      this.formSubmit.emit(this.variableForm.value as VariableData);
      this.variableForm.reset({ accessModifier: 'public', instance: '' });
    }
  }

  onCancel(): void {
    this.cancel.emit();
  }
}