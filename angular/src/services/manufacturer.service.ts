import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { Manufacturer } from '../classes/Manufacturer';

@Injectable({
  providedIn: 'root'
})
export class ManufacturerService {

  constructor(public http: HttpClient) { }
  getAll(): Observable<Array<Manufacturer>> {
    return this.http.get<Array<Manufacturer>>(`https://localhost:7177/api/Manufacter`)
  }
  getById(id: number): Observable<Manufacturer> {
    return this.http.get<Manufacturer>(`https://localhost:7177/api/Manufacter/${id}`)
  }}
