import { Injectable } from '@angular/core';
import { HttpClient, HttpHeaders, HttpResponse } from '@angular/common/http';
import { Observable } from 'rxjs';
import { ECSPrimengTableHttpService } from '@eternalcodestudio/primeng-table';
import { environment } from '../../../../environments/environment';

/**
 * Implementación del servicio HTTP que la tabla ECS PrimeNG necesita.
 *
 * La librería no sabe cómo haces tú las peticiones HTTP, por eso define
 * una clase abstracta `ECSPrimengTableHttpService` que debes implementar.
 *
 * CLAVE: los métodos deben devolver `Observable<HttpResponse<T>>` con
 * `observe: 'response'`. La tabla lee el `body` y el `status` de la
 * respuesta completa.
 */
@Injectable({ providedIn: 'root' })
export class TableHttpService extends ECSPrimengTableHttpService {
  constructor(private http: HttpClient) {
    super();
  }

  handleHttpGetRequest<T>(
    servicePoint: string,
    responseType: 'json' | 'blob' = 'json'
  ): Observable<HttpResponse<T>> {
    return this.http.get<T>(`${environment.apiUrl}${servicePoint}`, {
      observe: 'response',
      responseType: responseType as any,
    });
  }

  handleHttpPostRequest<T>(
    servicePoint: string,
    data: any,
    httpOptions: HttpHeaders | null = null,
    responseType: 'json' | 'blob' = 'json'
  ): Observable<HttpResponse<T>> {
    return this.http.post<T>(`${environment.apiUrl}${servicePoint}`, data, {
      observe: 'response',
      responseType: responseType as any,
      ...(httpOptions ? { headers: httpOptions } : {}),
    });
  }
}
