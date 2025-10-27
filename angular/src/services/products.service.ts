import { Injectable } from '@angular/core';
import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Product } from '../classes/Product';

@Injectable({
  providedIn: 'root'
})
export class ProductsService {
  private apiUrl = 'https://localhost:7177/api/Product'

  constructor(public http:HttpClient) { }
  getAll():Observable<Array<Product>>
  {
    return this.http.get<Array<Product>>(this.apiUrl)
  }
  getById(id: number): Observable<Product> {
    return this.http.get<Product>(this.apiUrl+"/"+id)
  }
  getByCategory(id: number): Observable<Array<Product>> {
    return this.http.get<Array<Product>>(this.apiUrl+"/ByCategory/"+id)
  }
  getByFilter(minPrice:number,maxPrice:number,productStatusId:number,manufacturerId:number): Observable<Array<Product>> {
    return this.http.get<Array<Product>>(`${this.apiUrl}/filter?minPrice=${minPrice}&maxPrice=${maxPrice}&productStatusId=${productStatusId}&manufacturerId=${manufacturerId}`)
  }
  addProduct(product: Product): Observable<number> {
    const token = localStorage.getItem('authToken') || ''
    const headers = new HttpHeaders({
      'Authorization': `Bearer ${token}`
    })
    return this.http.post<number>(this.apiUrl, product, { headers })
  }
    addProductWithImage(product: Product, imageFile: File | null): Observable<number> {
    const formData = new FormData()
  
    formData.append('id', product.id.toString())
    formData.append('name', product.name)
    formData.append('price', product.price.toString())
    formData.append('Description', product.description || '')
    formData.append('categoryId', product.categoryId ? product.categoryId.toString() : '')
    formData.append('manufacturerId', product.manufacturerId ? product.manufacturerId.toString() : '')
    formData.append('productStatusId', product.productStatusId ? product.productStatusId.toString() : '')
      if (imageFile) {
      formData.append('image', imageFile);
    }
  
    return this.http.post<number>(`${this.apiUrl}/add-with-image`, formData)
  }
  
}
