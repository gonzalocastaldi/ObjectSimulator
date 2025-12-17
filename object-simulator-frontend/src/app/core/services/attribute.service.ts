import { Injectable } from '@angular/core';
import { HttpClient, HttpResponse } from '@angular/common/http';
import { Observable } from 'rxjs';
import { GetAttributeResponse } from '../models/responses/attribute_responses/get.attribute.response';
import { CreateAttributeRequest } from '../models/requests/attribute_requests/create.attribute.request';
import { UpdateAttributeRequest } from '../models/requests/attribute_requests/update.attribute.request';
import { CreateAttributeResponse } from '../models/responses/attribute_responses/create.attribute.response';
import { environment } from '../../../environments/environment';


@Injectable({
    providedIn: 'root'
})

export class AttributeService {
    private apiUrl = environment.API_URL;
    
    constructor(private _http: HttpClient) {}

    public getAllAttributes(): Observable<GetAttributeResponse[]> {
        return this._http.get<GetAttributeResponse[]>(`${this.apiUrl}/attributes`);
    }

    public getAttributeById(id: string): Observable<GetAttributeResponse> {
        return this._http.get<GetAttributeResponse>(`${this.apiUrl}/attributes/${id}`);
    }

    public createAttribute(classId: string, request: CreateAttributeRequest): Observable<CreateAttributeResponse> {
        return this._http.post<CreateAttributeResponse>(`${this.apiUrl}/attributes/${classId}`, request);
    }

    public updateAttribute(attributeId: string, updatedAttribute: UpdateAttributeRequest): Observable<string> {
        return this._http.put(`${this.apiUrl}/attributes/${attributeId}`, updatedAttribute, {
            responseType: 'text'
        });
    }

    public deleteAttribute(attributeId: string): Observable<HttpResponse<void>> {
        return this._http.delete<void>(`${this.apiUrl}/attributes/${attributeId}`, { 
            observe: 'response',
            headers: { 'Accept': 'application/json' }
        });
    }
}
