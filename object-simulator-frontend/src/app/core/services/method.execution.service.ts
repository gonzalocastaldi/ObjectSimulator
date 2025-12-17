import { Injectable } from '@angular/core';
import { HttpClient, HttpHeaders, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { ExecutionRequest } from '../models/requests/method_execution_requests/method.execution.request';
import { environment } from '../../../environments/environment';

@Injectable({
  providedIn: 'root'
})
export class MethodExecutionService {
  private apiUrl = environment.API_URL;

  constructor(private _http: HttpClient) { }

  public runExecution(request: ExecutionRequest, format: string = 'text/plain', apiKey?: string): Observable<string> {
    let headers = new HttpHeaders({'Content-Type': 'application/json'});
    if (apiKey) {
      headers = headers.set('ApiKey', apiKey);
    }

    let params = new HttpParams().set('format', format);

    return this._http.post(`${this.apiUrl}/executions`, request, { headers, params, responseType: 'text' });
  }

  public getAvailableFormats(): Observable<string[]> {
    return this._http.get<string[]>(`${this.apiUrl}/executions/formats`);
  }
}
