import { Component, OnInit } from '@angular/core';
import { HttpErrorResponse } from '@angular/common/http';
import { DeleteByIdService } from '../../services/delete-by-id.service';

@Component({
  selector: 'app-delete-by-id',
  templateUrl: './delete-by-id.component.html',
  styleUrls: ['./delete-by-id.component.css']
})
export class DeleteByIdComponent implements OnInit {
  hasDeleted = false;

  constructor(private deleteByIdService: DeleteByIdService) {}

  ngOnInit(): void {}

  deleteById(id: string) {
    this.deleteByIdService.deleteById(id).subscribe(
      response => {
        this.showAlert('Objeto eliminado exitosamente', 'success');
        this.hasDeleted = true;
      },
      error: (err: HttpErrorResponse) => {
        console.error('Error al eliminar el objeto:', err);
        let errorMessage = 'Error al eliminar el objeto.';

        if (err.status === 404) {
          errorMessage = 'No se encontró la clase con el ID ingresado.';
        } else if (err.error?.message) {
          errorMessage = err.error.message;
        } else if (err.message) {
          errorMessage = err.message;
        }
        this.showAlert(errorMessage, 'error');
        this.hasDeleted = false;
      }
    );
  }

  showAlert(message: string, type: string) {
    // Implementa la lógica para mostrar una alerta al usuario
  }
} 