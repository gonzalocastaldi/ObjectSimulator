import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { GetVariableResponse } from '../models/responses/variable_responses/get.variable.response';
import { environment } from '../../../environments/environment';

@Injectable({
    providedIn: 'root'
})

export class VariableService {
    private apiUrl = environment.API_URL;

    constructor(private _http: HttpClient) {}

    public getAllVariables(): Observable<GetVariableResponse[]> {
        return this._http.get<GetVariableResponse[]>(`${this.apiUrl}/variables`);
    }

    public getVariableById(id: string): Observable<GetVariableResponse> {
        return this._http.get<GetVariableResponse>(`${this.apiUrl}/variables/${id}`);
    }
}