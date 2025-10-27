import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { ProductStatus } from '../classes/ProductStatus';

@Injectable({
  providedIn: 'root'
})
export class ProductStatusService {

  constructor(public http: HttpClient) { }
  getAll(): Observable<Array<ProductStatus>> {
    return this.http.get<Array<ProductStatus>>(`https://localhost:7177/api/ProductStatus`)
  }
  getById(id: number): Observable<ProductStatus> {
    return this.http.get<ProductStatus>(`https://localhost:7177/api/ProductStatus/${id}`)
  }
}
