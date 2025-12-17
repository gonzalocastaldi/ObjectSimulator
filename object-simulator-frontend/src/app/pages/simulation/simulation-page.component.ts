import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ExecuteMethodComponent } from '../../components/execute_method/execute-method.component';

@Component({
  selector: 'app-simulation-page',
  standalone: true,
  imports: [CommonModule, ExecuteMethodComponent],
  templateUrl: './simulation-page.component.html',
  styleUrls: ['./simulation-page.component.css']
})
export class SimulationPageComponent implements OnInit {
  ngOnInit(): void {
  }
} 