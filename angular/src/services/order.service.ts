import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Order } from '../classes/Order';
import { Observable } from 'rxjs';
import { OrderItem } from '../classes/OrderItem';

@Injectable({
  providedIn: 'root'
})
export class OrderService {

  private readonly baseUrl = 'https://localhost:7177/api'

  constructor(public http: HttpClient) { }

  getAll(): Observable<Array<Order>> {
    return this.http.get<Array<Order>>(`${this.baseUrl}/Order`)
  }

  create(order: Order): Observable<Order> {
    const token = localStorage.getItem('authToken') || ''
    const headers = new HttpHeaders({
      'Authorization': `Bearer ${token}`
    });
    return this.http.post<Order>(`${this.baseUrl}/Order`, order, { headers })
  }

  createItem(orderItem: OrderItem): Observable<OrderItem> {
    const token = localStorage.getItem('authToken') || ''
    const headers = new HttpHeaders({
      'Authorization': `Bearer ${token}`
    });
    return this.http.post<OrderItem>(`${this.baseUrl}/OrderItem`, orderItem, { headers })
  }
}
