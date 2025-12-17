import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { GetInterfaceResponse } from '../models/responses/interface_responses/get.interface.response';
import { CreateInterfaceRequest } from '../models/requests/interface_requests/create.interface.request';
import { CreateInterfaceResponse } from '../models/responses/interface_responses/create.interface.response';
import { environment } from '../../../environments/environment';


@Injectable({
    providedIn: 'root'
})

export class InterfaceService {
    private apiUrl = environment.API_URL;

    constructor(private _http: HttpClient) {}

    public getAllInterfaces(): Observable<GetInterfaceResponse[]> {
        return this._http.get<GetInterfaceResponse[]>(`${this.apiUrl}/interfaces`);
    }

    public getInterfaceById(id: string): Observable<GetInterfaceResponse> {
        return this._http.get<GetInterfaceResponse>(`${this.apiUrl}/interfaces/${id}`);
    }

    public createInterface(request: CreateInterfaceRequest): Observable<CreateInterfaceResponse> {
        return this._http.post<CreateInterfaceResponse>(`${this.apiUrl}/interfaces`, request);
    }

    public deleteInterface(interfaceToDeleteId: string): Observable<string> {
        return this._http.delete(`${this.apiUrl}/interfaces/${interfaceToDeleteId}`, {
            responseType: 'text'
        });
    }
}
