import { Service, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Stock } from '../model';

@Service()
export class Api {
    private http = inject(HttpClient);
    private baseUrl = 'http://localhost:5098/api';

    getStocks() {
        return this.http.get<Stock[]>(`${this.baseUrl}/stocks`);
    }
}
