import { Component, Input } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Observable } from 'rxjs';
import { HttpErrorResponse } from '@angular/common/http';

interface DisplayableItem {
  id?: string;
  name?: string;
  title?: string;
  [key: string]: unknown;
}

@Component({
  selector: 'app-visualize-by-id',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './visualize-by-id.component.html',
  styleUrls: ['./visualize-by-id.component.css']
})
export class VisualizeByIdComponent {
  @Input() fetchObjectById!: (id: string) => Observable<DisplayableItem>;
  objectId: string = '';
  foundObject: DisplayableItem | null = null;
  hasSearched: boolean = false;
  showErrorAlert: boolean = false;
  errorMessage: string = '';

  constructor() { }

  onSearchClass(): void {
    this.hasSearched = true;
    this.showErrorAlert = false;
    this.errorMessage = '';

    if (!this.objectId) {
      alert('Por favor, ingresa un ID para buscar.');
      this.foundObject = null;
      return;
    }

    this.fetchObjectById(this.objectId).subscribe({
      next: (data: DisplayableItem) => {
        this.foundObject = data;
        console.log('Objeto encontrado:', this.foundObject);
      },
      error: (err: HttpErrorResponse) => {
        console.error('Error al obtener objeto por ID:', err);
        this.foundObject = null;
        this.showErrorAlert = true;
        this.errorMessage = err.error?.message || err.message || 'Error desconocido al buscar el objeto por ID.';
      }
    });
  }

  getDisplayName(item: DisplayableItem): string {
    return item.name || item.title || item.id || 'Objeto sin nombre';
  }

  formatFieldValue(key: string, value: unknown): string {
    if (key === 'interfaceMethods' && Array.isArray(value)) {
      return (value as Array<{name: string; returnType: string}>)
        .map(v => `${v['name']}(): ${v['returnType']}`)
        .join(', ');
    }
    if (Array.isArray(value) && value.length === 0) {
      return '[ ]';
    }
    if (this.isObject(value) && Object.keys(value).length === 0) {
      return '[ ]';
    }
    if (this.isObject(value) && 'name' in value) {
      return value['name'] as string;
    }
    if (Array.isArray(value)) {
      return value.map(v => {
        if (this.isObject(v) && 'name' in v) {
          return (v as { name: string })['name'];
        }
        return JSON.stringify(v);
      }).join(', ');
    }
    return String(value);
  }

  private isObject(value: unknown): value is Record<string, unknown> {
    return typeof value === 'object' && value !== null;
  }
}
