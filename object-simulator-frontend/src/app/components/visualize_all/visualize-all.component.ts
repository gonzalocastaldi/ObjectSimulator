import { Component, Input } from '@angular/core';
import { CommonModule } from '@angular/common';

interface DisplayableItem {
  id?: string;
  name?: string;
  title?: string;
  [key: string]: unknown; 
}

@Component({
  selector: 'app-visualize-all',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './visualize-all.component.html',
  styleUrl: './visualize-all.component.css'
})
export class VisualizeAllComponent {
  @Input() items: DisplayableItem[] = [];
  @Input() hideId: boolean = false;

  getDisplayName(item: DisplayableItem): string {
    return item.name || item.title || item.id || 'Objeto sin nombre';
  }

  formatFieldValue(key: string, value: unknown): string {
    if (key === 'interfaceMethods') {
      if (Array.isArray(value)) {
        return (value as Array<{name: string; returnType: string}>)
          .map(v => `${v.name}(): ${v.returnType}`)
          .join(', ');
      }
      return String(value);
    }

    if (['methods', 'interfaces', 'localVariables', 'parameters', 'invokedMethods', 'attributes', 'parentClass', 'classes'].includes(key)) {
      if (Array.isArray(value) && value.length === 0) {
        return '[ ]';
      }
      if (this.isObject(value) && Object.keys(value).length === 0) {
        return '[ ]';
      }
      if (this.isObject(value) && 'name' in value) {
        return (value as { name: string }).name;
      }
      if (Array.isArray(value)) {
        return value.map(v => {
          if (this.isObject(v) && 'name' in v) {
            return (v as { name: string }).name;
          }
          return JSON.stringify(v);
        }).join(', ');
      }
    }
    return String(value);
  }

  private isObject(value: unknown): value is Record<string, unknown> {
    return typeof value === 'object' && value !== null;
  }
}
