import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { Category } from '../classes/Category';

@Injectable({
  providedIn: 'root'
})
export class CategoryService {

  constructor(public http: HttpClient) { }
  getAll(): Observable<Array<Category>> {
    return this.http.get<Array<Category>>(`https://localhost:7177/api/Category`)
  }
  getById(id: number): Observable<Category> {
    return this.http.get<Category>(`https://localhost:7177/api/Categry/${id}`)
  }
}
