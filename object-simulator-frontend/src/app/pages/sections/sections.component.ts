import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { CardComponent } from '../../components/card/card.component';
import { Router } from '@angular/router';

interface SectionObject {
  title: string;
  icon: string;
  description: string;
  route: string[];
}

@Component({
  selector: 'app-sections',
  standalone: true,
  imports: [CommonModule, CardComponent],
  templateUrl: './sections.component.html',
  styleUrl: './sections.component.css'
})
export class SectionsComponent {
  objects: SectionObject[] = [
    {
      title: 'Clase',
      icon: '',
      description: 'Crea, edita, elimina y visualiza clases',
      route: ['/clase']
    },
    {
      title: 'Método',
      icon: '',
      description: 'Crea, edita, elimina y visualiza métodos.',
      route: ['/metodo']
    },
    {
      title: 'Atributo',
      icon: '',
      description: 'Crea, elimina y visualiza atributos.',
      route: ['/atributo']
    },
    {
      title: 'Interfaz',
      icon: '',
      description: 'Crea, elimina y visualiza interfaces.',
      route: ['/interfaz']
    },
    {
      title: 'Namespace',
      icon: '',
      description: 'Crea, elimina y visualiza namespaces.',
      route: ['/namespace']
    },
    {
      title: 'Variable',
      icon: '',
      description: 'Visualiza las variables.',
      route: ['/variable']
    },
    {
      title: 'Parámetro',
      icon: '',
      description: 'Visualiza los parámetros.',
      route: ['/parametro']
    },
  ];

  constructor(private router: Router) {}

  onCardButtonClick(obj: SectionObject) {
    this.router.navigate(obj.route);
  }
} 