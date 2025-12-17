import { Injectable } from '@angular/core';
import { HttpClient, HttpResponse } from '@angular/common/http';
import { Observable } from 'rxjs';
import { GetClassResponse } from '../models/responses/class_responses/get.class.response';
import { CreateClassRequest } from '../models/requests/class_requests/create.class.request';
import { CreateClassResponse } from '../models/responses/class_responses/create.class.response';
import { environment } from '../../../environments/environment';
import { UpdateClassRequest } from '../models/requests/class_requests/update.class.request';

@Injectable({
    providedIn: 'root'
})

export class ClassService {
    private apiUrl = environment.API_URL;

    constructor(private _http: HttpClient) {}

    public getAllClasses(): Observable<GetClassResponse[]> {
        return this._http.get<GetClassResponse[]>(`${this.apiUrl}/classes`);
    }

    public getClassById(id: string): Observable<GetClassResponse> {
        return this._http.get<GetClassResponse>(`${this.apiUrl}/classes/${id}`);
    }
    
    public deleteClassById(id: string): Observable<HttpResponse<void>> {
        return this._http.delete<void>(`${this.apiUrl}/classes/${id}`, { 
            observe: 'response',
            headers: { 'Accept': 'application/json' }
        });
    }

    public createClass(request: CreateClassRequest): Observable<CreateClassResponse> {
        return this._http.post<CreateClassResponse>(`${this.apiUrl}/classes`, request);
    }

    public updateClass(classId: string, updatedClass: UpdateClassRequest): Observable<HttpResponse<void>> {
        return this._http.put<void>(`${this.apiUrl}/classes/${classId}`, updatedClass, { 
            observe: 'response',
            headers: { 'Accept': 'application/json' }
        });
    }

    public deleteClass(classId: string): Observable<void> {
        return this._http.delete<void>(`${this.apiUrl}/classes/${classId}`);
    }
}