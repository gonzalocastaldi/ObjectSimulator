import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { VariableService } from '../../../core/services/variable.service';
import { VisualizeAllComponent } from '../../../components/visualize_all/visualize-all.component';
import { VisualizeByIdComponent } from '../../../components/visualize_by_id/visualize-by-id.component';
import { GetVariableResponse } from '../../../core/models/responses/variable_responses/get.variable.response';
import { HttpErrorResponse } from '@angular/common/http';

@Component({
  selector: 'app-variable-page',
  standalone: true,
  imports: [CommonModule, VisualizeAllComponent, VisualizeByIdComponent],
  templateUrl: './variable-page.component.html',
  styleUrl: './variable-page.component.css'
})
export class VariablePageComponent {
  variables: GetVariableResponse[] = [];
  showAll: boolean = false;
  showById: boolean = false;

  constructor(private variableService: VariableService) {}

  onVisualizarTodos(): void {
    this.variableService.getAllVariables().subscribe({
      next: (vars: GetVariableResponse[]) => {
        this.variables = vars;
        this.showAll = true;
        this.showById = false;
      },
      error: (error: HttpErrorResponse) => {
        console.error('Error al obtener variables:', error);
        this.variables = [];
      }
    });
  }

  onVisualizarPorId(): void { 
    this.showAll = false;
    this.showById = true;
  }

  getVariableById = (id: string) => {
    return this.variableService.getVariableById(id);
  }
}