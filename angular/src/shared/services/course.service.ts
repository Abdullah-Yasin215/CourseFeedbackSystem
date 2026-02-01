import { Injectable, Inject, Optional } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { API_BASE_URL } from '@shared/service-proxies/service-proxies';

@Injectable({
    providedIn: 'root'
})
export class CourseServiceProxy {
    private baseUrl: string;

    constructor(
        private http: HttpClient, 
        @Optional() @Inject(API_BASE_URL) baseUrl?: string
    ) {
        this.baseUrl = baseUrl ? baseUrl : "";
    }

    getAll(params: any): Observable<any> {
        return this.http.get(this.baseUrl + '/api/services/app/Course/GetAll', { params });
    }

    create(body: any): Observable<any> {
        return this.http.post(this.baseUrl + '/api/services/app/Course/Create', body);
    }
    
    update(body: any): Observable<any> {
        return this.http.put(this.baseUrl + '/api/services/app/Course/Update', body);
    }

    delete(id: string): Observable<void> {
        return this.http.delete<void>(this.baseUrl + '/api/services/app/Course/Delete', { params: { Id: id } });
    }
}
