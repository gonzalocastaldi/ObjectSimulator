import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { GetParameterResponse } from '../models/responses/parameter_responses/get.parameter.response';
import { environment } from '../../../environments/environment';

@Injectable({
    providedIn: 'root'
})

export class parameterService {
    private apiUrl = environment.API_URL;

    constructor(private _http: HttpClient) {}

    public getAllParameters(): Observable<GetParameterResponse[]> {
        return this._http.get<GetParameterResponse[]>(`${this.apiUrl}/parameters`);
    }

    public getParameterById(id: string): Observable<GetParameterResponse> {
        return this._http.get<GetParameterResponse>(`${this.apiUrl}/parameters/${id}`);
    }
}