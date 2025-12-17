import { Component, EventEmitter, Input, Output, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Observable } from 'rxjs';
import { HttpErrorResponse } from '@angular/common/http';

interface DisplayableObject {
  id: string;
  name?: string;
  title?: string;
  [key: string]: unknown;
}

@Component({
  selector: 'app-delete-by-id',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './delete-by-id.component.html',
  styleUrls: ['./delete-by-id.component.css']
})
export class DeleteByIdComponent implements OnInit {
  @Input() deleteObjectById!: (id: string) => Observable<void>;
  @Input() fetchObjects?: () => Observable<DisplayableObject[]>;
  @Input() objectName: string = 'objeto';
  @Output() deleted = new EventEmitter<void>();
  @Output() cancel = new EventEmitter<void>();

  objects: DisplayableObject[] = [];
  objectId: string = '';
  deletedObject: DisplayableObject | null = null;
  hasDeleted: boolean = false;
  alertMessage: string = '';
  alertType: 'success' | 'error' = 'success';

  constructor() { }

  ngOnInit(): void {
    if (this.fetchObjects) {
      this.fetchObjects().subscribe({
        next: (data) => {
          this.objects = data;
        },
        error: (err: HttpErrorResponse) => {
          console.error('Error fetching objects:', err);
        }
      });
    }
  }

  private showAlert(message: string, type: 'success' | 'error'): void {
    this.alertMessage = message;
    this.alertType = type;
    setTimeout(() => {
      this.alertMessage = '';
    }, 5000);
  }

  onDeleteObject(): void {
    this.alertMessage = '';
    this.deletedObject = null;
    this.hasDeleted = false;

    if (!this.objectId) {
      this.showAlert('Por favor, ingresa un ID para eliminar.', 'error');
      return;
    }

    this.deleteObjectById(this.objectId).subscribe({
      next: () => {
        this.showAlert(`${this.capitalize(this.objectName)} eliminado exitosamente.`, 'success');
        this.deletedObject = { id: this.objectId };
        this.hasDeleted = true;
        this.objectId = ''; 
        this.deleted.emit();
      },
      error: (err: HttpErrorResponse) => {
        console.error('Error al eliminar el objeto:', err);
        let errorMessage = `Error al eliminar el ${this.objectName}.`;

        if (err.status === 404) {
          errorMessage = `No se encontró el ${this.objectName} con el ID ingresado.`;
        } else if (err.error?.message) {
          errorMessage = err.error.message;
        } else if (err.message) {
          errorMessage = err.message;
        }
        this.showAlert(errorMessage, 'error');
        this.hasDeleted = false;
      }
    });
  }

  onCancel(): void {
    this.cancel.emit();
    this.objectId = '';
    this.alertMessage = '';
    this.deletedObject = null;
    this.hasDeleted = false;
  }

  getDisplayName(item: DisplayableObject): string {
    return item.name || item.title || item.id || 'Objeto sin nombre';
  }

  private capitalize(word: string): string {
    if (!word) { return word; }
    return word.charAt(0).toUpperCase() + word.slice(1);
  }
}
