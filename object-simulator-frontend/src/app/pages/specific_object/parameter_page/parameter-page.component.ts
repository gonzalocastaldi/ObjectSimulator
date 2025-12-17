import { Component } from '@angular/core';
import { parameterService } from '../../../core/services/parameter.service';
import { GetParameterResponse } from '../../../core/models/responses/parameter_responses/get.parameter.response';
import { VisualizeAllComponent } from '../../../components/visualize_all/visualize-all.component';
import { VisualizeByIdComponent } from '../../../components/visualize_by_id/visualize-by-id.component';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-parameter-page',
  standalone: true,
  imports: [CommonModule, VisualizeAllComponent, VisualizeByIdComponent],
  templateUrl: './parameter-page.component.html',
  styleUrl: './parameter-page.component.css'
})
export class ParameterPageComponent {
  parameters: GetParameterResponse[] = [];
  hasSearched: boolean = false;
  showVisualizeByIdInput: boolean = false;

  constructor(public parameterService: parameterService) { }

  onVisualizarTodos() {
    this.hasSearched = true;
    this.showVisualizeByIdInput = false;
    this.parameters = [];
    this.parameterService.getAllParameters().subscribe({
      next: (data: GetParameterResponse[]) => {
        this.parameters = data;
        console.log('Parámetros obtenidos:', this.parameters);
      },
      error: (err: any) => {
        console.error('Error al obtener parámetros:', err);
        alert('Error al obtener parámetros.');
        this.parameters = [];
      }
    });
  }

  onVisualizarPorId() {
    this.showVisualizeByIdInput = true;
    this.hasSearched = false;
    this.parameters = [];
  }
} 