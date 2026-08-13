import { ApplicationConfig, provideZoneChangeDetection } from '@angular/core';
import { provideRouter } from '@angular/router';
import { provideHttpClient } from '@angular/common/http';
import { provideAnimationsAsync } from '@angular/platform-browser/animations/async';
import { providePrimeNG } from 'primeng/config';
import Aura from '@primeng/themes/aura';
import { MessageService } from 'primeng/api';

import { DatePipe, registerLocaleData } from '@angular/common';
import es from '@angular/common/locales/es';

import {
  ECSPrimengTableHttpService,
  ECSPrimengTableNotificationService,
} from '@eternalcodestudio/primeng-table';

import { routes } from './app.routes';
import { TableHttpService } from './core/services/table-http.service';
import { TableNotificationService } from './core/services/table-notification.service';

// OBLIGATORIO: la tabla usa DatePipe de Angular para pintar las celdas de fecha.
registerLocaleData(es); // usa 'es' o el locale de tu aplicación

export const appConfig: ApplicationConfig = {
  providers: [
    provideZoneChangeDetection({ eventCoalescing: true }),
    provideRouter(routes),
    provideHttpClient(),
    provideAnimationsAsync(),
    providePrimeNG({ theme: { preset: Aura }, ripple: true }),
    MessageService,
    DatePipe,
    // Aquí conectas la tabla ECS PrimeNG con tus implementaciones:
    { provide: ECSPrimengTableHttpService, useClass: TableHttpService },
    { provide: ECSPrimengTableNotificationService, useClass: TableNotificationService },
  ],
};
