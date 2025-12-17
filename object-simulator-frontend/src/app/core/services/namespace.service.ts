import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { GetNamespaceResponse } from '../models/responses/namespace_responses/get.namespace.response';
import { CreateNamespaceRequest } from '../models/requests/namespace_requests/create.namespace.request';
import { CreateNamespaceResponse } from '../models/responses/namespace_responses/create.namespace.response';
import { environment } from '../../../environments/environment';


@Injectable({
    providedIn: 'root'
})

export class NamespaceService {
    private apiUrl = environment.API_URL;

    constructor(private _http: HttpClient) {}

    public getAllNamespaces(): Observable<GetNamespaceResponse[]> {
        return this._http.get<GetNamespaceResponse[]>(`${this.apiUrl}/namespaces`);
    }

    public getNamespaceById(id: string): Observable<GetNamespaceResponse> {
        return this._http.get<GetNamespaceResponse>(`${this.apiUrl}/namespaces/${id}`);
    }

    public createNamespace(request: CreateNamespaceRequest): Observable<CreateNamespaceResponse> {
        return this._http.post<CreateNamespaceResponse>(`${this.apiUrl}/namespaces`, request);
    }
}