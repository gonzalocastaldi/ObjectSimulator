import { Component, OnInit, Output, EventEmitter, Input, OnChanges, SimpleChanges } from '@angular/core';
import { FormBuilder, FormGroup, Validators, FormArray, FormControl } from '@angular/forms';
import { HttpErrorResponse, HttpResponse } from '@angular/common/http';
import { of } from 'rxjs';
import { catchError } from 'rxjs/operators';
import { UpdateClassRequest } from '../../../core/models/requests/class_requests/update.class.request';
import { ClassService } from '../../../core/services/class.service';
import { GetClassResponse } from '../../../core/models/responses/class_responses/get.class.response';
import { CreateAttributeRequest } from '../../../core/models/requests/attribute_requests/create.attribute.request';
import { CreateMethodRequest } from '../../../core/models/requests/method_requests/create.method.request';
import { CommonModule } from '@angular/common';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { CreateAttributeComponent } from '../../create_object/create_attribute/create-attribute.component';
import { CreateMethodComponent } from '../../create_object/create_method/create-method.component';

@Component({
  selector: 'app-update-class',
  standalone: true,
  imports: [CommonModule, FormsModule, ReactiveFormsModule, CreateAttributeComponent, CreateMethodComponent],
  templateUrl: './update-class.component.html',
  styleUrls: ['./update-class.component.scss']
})
export class UpdateClassComponent implements OnInit, OnChanges {
  @Input() classIdToUpdate: string | null = null;
  @Output() formSubmit = new EventEmitter<UpdateClassRequest>();
  @Output() cancel = new EventEmitter<void>();

  updateClassForm: FormGroup;
  showAlert: boolean = false;
  alertMessage: string = '';
  alertType: 'success' | 'error' = 'success';
  showAddAttributeModal: boolean = false;
  showAddMethodModal: boolean = false;
  newInterface: string = '';

  allClasses: GetClassResponse[] = [];
  selectedClassId: string | null = null;

  attributes: CreateAttributeRequest[] = [];
  methods: CreateMethodRequest[] = [];
  interfaces: string[] = [];

  constructor(
    private fb: FormBuilder,
    private classService: ClassService
  ) {
    this.updateClassForm = this.fb.group({
      name: ['', Validators.required],
      namespace: ['', Validators.required],
      parentClass: [''],
      isAbstract: [false],
      isSealed: [false]
    });
  }

  ngOnInit(): void {
    this.classService.getAllClasses().subscribe(classes => {
      this.allClasses = classes;
    });
    if (this.classIdToUpdate) {
      this.selectedClassId = this.classIdToUpdate;
      this.loadClassData(this.classIdToUpdate);
    }
  }

  ngOnChanges(changes: SimpleChanges): void {
    if (changes['classIdToUpdate'] && changes['classIdToUpdate'].currentValue !== changes['classIdToUpdate'].previousValue && this.classIdToUpdate) {
      this.loadClassData(this.classIdToUpdate);
    } else if (changes['classIdToUpdate'] && !changes['classIdToUpdate'].currentValue) {
      this.updateClassForm.reset();
      this.attributes = [];
      this.methods = [];
      this.interfaces = [];
      this.showAlert = false;
    }
  }

  loadClassData(classId: string): void {
    this.classService.getClassById(classId).subscribe({
      next: (response: GetClassResponse) => {
        this.updateClassForm.patchValue({
          name: response.name,
          isAbstract: response.isAbstract,
          isSealed: response.isSealed,
          parentClass: response.parentClass,
          namespace: response.namespace
        });
        this.interfaces = response.interfaces || [];
        this.attributes = (response.attributes || []).map((attr: import('../../../core/models/responses/attribute_responses/get.attribute.response').GetAttributeResponse) => ({
          name: attr.name,
          type: attr.type,
          accessModifier: attr.accessModifier || 'public',
          instance: attr.instance || ''
        }));
        this.methods = (response.methods || []).map((method: import('../../../core/models/responses/method_responses/get.method.response').GetMethodResponse) => ({
          name: method.name,
          returnType: method.returnType,
          isAbstract: method.isAbstract || false,
          isSealed: method.isSealed || false,
          isStatic: method.isStatic || false,
          isVirtual: method.isVirtual || false,
          isOverride: method.isOverride || false,
          accessModifier: method.accessModifier || 'public',
          parameters: (method.parameters || []).map((p: import('../../../core/models/responses/parameter_responses/get.parameter.response').GetParameterResponse) => ({
            name: p.name,
            type: p.type,
            instance: p.instance || ''
          })),
          localVariables: (method.localVariables || []).map((lv: import('../../../core/models/responses/variable_responses/get.variable.response').GetVariableResponse) => ({
            name: lv.name,
            type: lv.type,
            accessModifier: 'public',
            instance: lv.instance || ''
          })),
          invokedMethods: (method.invokedMethods || []).filter((im): im is string => typeof im === 'string')
        }));
        this.showAlert = false;
      },
      error: (error: HttpErrorResponse) => {
        console.error('Error al cargar la clase:', error);
        this.alertMessage = `Error al cargar la clase: ${error.error?.message || error.message || 'Error desconocido'}`;
        this.alertType = 'error';
        this.showAlert = true;
      }
    });
  }


  openAttributeModal(): void { this.showAddAttributeModal = true; }
  closeAttributeModal(): void { this.showAddAttributeModal = false; }
  openMethodModal(): void { this.showAddMethodModal = true; }
  closeMethodModal(): void { this.showAddMethodModal = false; }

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

  onClassSelect(event: Event): void {
    const id = (event.target as HTMLSelectElement).value;
    this.selectedClassId = id;
    this.classIdToUpdate = id;
    if (id) {
      this.loadClassData(id);
    }
  }

  onUpdateClassSubmit(): void {
    if (this.updateClassForm.valid && this.selectedClassId) {
      const formValue = this.updateClassForm.value;
      const request: UpdateClassRequest = {
        name: formValue.name,
        isAbstract: formValue.isAbstract,
        isSealed: formValue.isSealed,
        parentClass: formValue.parentClass || null,
        namespace: formValue.namespace,
        interfaces: this.interfaces,
        attributes: this.attributes,
        methods: this.methods
      };
      this.classService.updateClass(this.selectedClassId, request).pipe(
        catchError((error: HttpErrorResponse) => {
          console.error('Error al actualizar la clase:', error);
          this.alertMessage = `Error al actualizar la clase: ${error.error?.message || error.message || 'Error desconocido'}`;
          this.alertType = 'error';
          this.showAlert = true;
          return of(null);
        })
      ).subscribe((response: HttpResponse<void> | null) => {
        if (response && response.ok) {
          this.alertMessage = 'Clase actualizada exitosamente.';
          this.alertType = 'success';
          this.showAlert = true;
          this.formSubmit.emit(request);
        }
      });
    } else {
      this.alertMessage = 'Por favor, complete todos los campos requeridos y asegúrese de que el formulario es válido.';
      this.alertType = 'error';
      this.showAlert = true;
      this.updateClassForm.markAllAsTouched();
    }
  }

  onCancel(): void {
    this.cancel.emit();
    this.showAlert = false;
  }

  get attributesArray() {
    return this.attributes;
  }
  get methodsArray() {
    return this.methods;
  }
  get interfacesArray() {
    return this.interfaces;
  }
  get showAttributeModal() {
    return this.showAddAttributeModal;
  }
  get showMethodModal() {
    return this.showAddMethodModal;
  }
}