import { Injectable } from '@angular/core';
import { CartItem } from '../classes/CartItem';

@Injectable({
  providedIn: 'root'
})
export class CartService {
  private cartItems: CartItem[] = []
  private localStorageKey = 'cart'

  constructor() {
    const data = localStorage.getItem(this.localStorageKey)
    if (data) {
      this.cartItems = JSON.parse(data)
    }
  }

  getItems(): CartItem[] {
    return this.cartItems
  }

  addItem(item: CartItem): void {
    const existing = this.cartItems.find(i => i.productId === item.productId)
    if (existing != null) {
      existing.quantity += item.quantity
    } else {
      this.cartItems.push(item)
    }
    this.saveToStorage()
  }

  removeItem(productId: number): void {
    this.cartItems = this.cartItems.filter(i => i.productId !== productId)
    this.saveToStorage()
  }

  clearCart(): void {
    this.cartItems = []
    localStorage.removeItem(this.localStorageKey)
  }

  updateQuantity(productId: number, quantity: number): void {
    const item = this.cartItems.find(i => i.productId === productId)
    if (item) {
      item.quantity = quantity > 0 ? quantity : 1
      this.saveToStorage();
    }
  }

  private saveToStorage(): void {
    localStorage.setItem(this.localStorageKey, JSON.stringify(this.cartItems))
  }
}
