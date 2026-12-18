import { Service, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Order, PlaceOrderRequest, Stock, PortfolioDto } from '../models';

@Service()
export class Api {
    private http = inject(HttpClient);
    private baseUrl = 'http://localhost:5098/api';

    getStocks() {
        return this.http.get<Stock[]>(`${this.baseUrl}/stocks`);
    }

    getPortfolio(){
        return this.http.get<PortfolioDto>(`${this.baseUrl}/portfolio`);
    }

    placeOrder(request: PlaceOrderRequest, idempotencyKey: string) {
        return  this.http.post<Order>(`${this.baseUrl}/orders`, request, {
                    headers: { 'Idempotency-Key': idempotencyKey }
        })
    }
        
}
