import { Injectable, Inject, Optional } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { API_BASE_URL } from '@shared/service-proxies/service-proxies';

@Injectable({
    providedIn: 'root'
})
export class FeedbackServiceProxy {
    private baseUrl: string;

    constructor(
        private http: HttpClient,
        @Optional() @Inject(API_BASE_URL) baseUrl?: string
    ) {
        this.baseUrl = baseUrl ? baseUrl : "";
    }

    getAll(params: any): Observable<any> {
        return this.http.get(this.baseUrl + '/api/services/app/Feedback/GetAll', { params });
    }

    create(body: any): Observable<any> {
        return this.http.post(this.baseUrl + '/api/services/app/Feedback/Create', body);
    }

    getDashboardStats(): Observable<any> {
        return this.http.get(this.baseUrl + '/api/services/app/Feedback/GetDashboardStats');
    }

    update(body: any): Observable<any> {
        return this.http.put(this.baseUrl + '/api/services/app/Feedback/Update', body);
    }

    delete(id: any): Observable<any> {
        return this.http.delete(this.baseUrl + '/api/services/app/Feedback/Delete', { params: { Id: id } });
    }
}
