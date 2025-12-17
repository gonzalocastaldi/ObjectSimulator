import { Injectable } from '@angular/core';
import { HttpClient, HttpResponse } from '@angular/common/http';
import { Observable } from 'rxjs';
import { GetMethodResponse } from '../models/responses/method_responses/get.method.response';
import { CreateMethodRequest } from '../models/requests/method_requests/create.method.request';
import { CreateMethodResponse } from '../models/responses/method_responses/create.method.response';
import { environment } from '../../../environments/environment';
import { map } from 'rxjs/operators';

@Injectable({
    providedIn: 'root'
})

export class MethodService {
    private apiUrl = environment.API_URL;

    constructor(private _http: HttpClient) {}

    public getAllMethods(): Observable<GetMethodResponse[]> {
        return this._http.get<GetMethodResponse[]>(`${this.apiUrl}/methods`);
    }

    public getMethodById(id: string): Observable<GetMethodResponse> {
        return this._http.get<GetMethodResponse>(`${this.apiUrl}/methods/${id}`);
    }

    public createMethod(classId: string, request: CreateMethodRequest): Observable<CreateMethodResponse> {
        return this._http.post<CreateMethodResponse>(`${this.apiUrl}/methods/${classId}`, request);
    }

    public deleteMethod(methodId: string): Observable<void> {
        return this._http.delete<void>(`${this.apiUrl}/methods/${methodId}`, { 
            observe: 'response',
            headers: { 'Accept': 'application/json' }
        }).pipe(
            map(() => {})
        );
    }
}