import { Injectable } from '@angular/core';
import { ECSPrimengTableNotificationService } from '@eternalcodestudio/primeng-table';
import { MessageService } from 'primeng/api';

/**
 * Implementación del servicio de notificaciones que la tabla ECS PrimeNG necesita.
 *
 * La librería no sabe cómo muestras tú los toasts, por eso define una clase
 * abstracta `ECSPrimengTableNotificationService` que debes implementar.
 */
@Injectable({ providedIn: 'root' })
export class TableNotificationService extends ECSPrimengTableNotificationService {
  constructor(private messageService: MessageService) {
    super();
  }

  showToast(severity: string, title: string, message: string): void {
    this.messageService.add({
      severity, // 'success' | 'info' | 'warn' | 'error'
      summary: title,
      detail: message,
      life: 5000,
    });
  }

  clearToasts(): void {
    this.messageService.clear();
  }
}
