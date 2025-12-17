import { Component, EventEmitter, OnInit, Output } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { AttributeService } from '../../core/services/attribute.service';
import { UpdateAttributeRequest } from '../../core/models/requests/attribute_requests/update.attribute.request';
import { GetAttributeResponse } from '../../core/models/responses/attribute_responses/get.attribute.response';

@Component({
  selector: 'app-update-attribute',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './update-attribute.component.html',
  styleUrls: ['./update-attribute.component.scss']
})
export class UpdateAttributeComponent implements OnInit {
  updateForm: FormGroup;
  @Output() formSubmit = new EventEmitter<void>();
  @Output() cancel = new EventEmitter<void>();

  alertMessage: string = '';
  alertType: 'success' | 'error' = 'success';

  accessModifiers = ['public', 'private', 'protected'];
  attributes: GetAttributeResponse[] = [];

  constructor(private fb: FormBuilder, private attributeService: AttributeService) {
    this.updateForm = this.fb.group({
      attributeId: ['', Validators.required],
      name: [''],
      type: [''],
      instance: [''],
      accessModifier: ['']
    });
  }

  ngOnInit(): void {
    this.loadAttributes();
    this.updateForm.get('attributeId')?.valueChanges.subscribe((id: string) => {
      if (typeof id === 'string') {
        const attr = this.attributes.find(a => a.id === id);
        if (attr) {
          this.updateForm.patchValue({
            name: attr.name,
            type: attr.type,
            accessModifier: attr.accessModifier
          });
        }
      }
    });
  }

  private loadAttributes(): void {
    this.attributeService.getAllAttributes().subscribe({
      next: (data) => {
        this.attributes = data.sort((a, b) => a.name.localeCompare(b.name));
      },
      error: (err) => {
        console.error('Error fetching attributes:', err);
      }
    });
  }

  private showAlert(message: string, type: 'success' | 'error') {
    this.alertMessage = message;
    this.alertType = type;
    setTimeout(() => {
      this.alertMessage = '';
    }, 5000);
  }

  onSubmit(): void {
    if (this.updateForm.valid) {
      const formData = this.updateForm.value;
      const updateRequest: UpdateAttributeRequest = {
        name: formData.name || undefined,
        type: formData.type || undefined,
        instance: formData.instance || undefined,
        accessModifier: formData.accessModifier || undefined
      };
      const attributeId = formData.attributeId;
      this.attributeService.updateAttribute(attributeId, updateRequest).subscribe({
        next: () => {
          this.showAlert('Atributo modificado correctamente.', 'success');
          setTimeout(() => {
            this.formSubmit.emit();
          }, 1000);
          this.updateForm.reset();
        },
        error: (err) => {
          const errorMessage = err.error?.message || 'Error al modificar el atributo.';
          this.showAlert(errorMessage, 'error');
        }
      });
    }
  }

  onCancel(): void {
    this.cancel.emit();
    this.updateForm.reset();
  }

  onAttributeSelect(event: Event): void {
    const select = event.target as HTMLSelectElement;
    const attributeId = select.value;
    if (!attributeId) {
      this.updateForm.patchValue({ name: '', type: '', accessModifier: '' });
      return;
    }

    const attr = this.attributes.find(a => a.id === attributeId);
    if (attr) {
      this.updateForm.patchValue({
        name: attr.name,
        type: attr.type,
        accessModifier: attr.accessModifier
      });
    } else {
      this.attributeService.getAttributeById(attributeId).subscribe({
        next: (data) => {
          this.updateForm.patchValue({
            name: data.name,
            type: data.type,
            accessModifier: data.accessModifier
          });
        },
        error: (err) => console.error('Error fetching attribute:', err)
      });
    }
  }
}
