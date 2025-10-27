import { Component, OnInit } from '@angular/core';
import { CartService } from '../../services/cart.service';
import { CartItem } from '../../classes/CartItem';
import { CommonModule } from '@angular/common';
import { Order } from '../../classes/Order';
import { OrderService } from '../../services/order.service';
import { OrderItem } from '../../classes/OrderItem';
import { Router } from '@angular/router';

@Component({
  selector: 'app-cart',
  imports: [CommonModule],
  templateUrl: './cart.component.html',
  styleUrl: './cart.component.css'
})
export class CartComponent implements OnInit {
  cartItems: CartItem[] = [];

  constructor(public cartService: CartService, public orderService: OrderService,private router: Router) { }

  ngOnInit(): void {
    this.cartItems = this.cartService.getItems();
  }

  getTotal(): number {
    return this.cartItems.reduce((sum, item) => sum + item.quantity * item.price, 0);
  }

  removeItem(item: CartItem): void {
    this.cartService.removeItem(item.productId);
    this.cartItems = this.cartService.getItems();
  }

  pay(): void {
    const order: Order = {
      id: 0,
      userId: 1, // להציב את ה־userId האמיתי אם יש לך JWT decode
      orderDate: new Date(new Date().getTime() - new Date().getTimezoneOffset() * 60000),
      totalAmount: this.getTotal()
    };
  
    this.orderService.create(order).subscribe({
      next: createdOrder => {
        const orderId = createdOrder.id;
  
        this.cartItems.forEach(item => {
          const orderItem: OrderItem = {
            id: 0,
            orderId: orderId,
            productId: item.productId,
            quantity: item.quantity,
            unitPrice: item.price
          };
  
          this.orderService.createItem(orderItem).subscribe({
            next: () => {
              console.log(`פריט ${item.productId} נוסף להזמנה`);
            },
            error: err => {
              console.error(`שגיאה בהוספת פריט ${item.productId}:`, err);
            }
          });
        });
  
        alert('ההזמנה נוצרה בהצלחה');
        this.cartService.clearCart();
        this.cartItems = [];
      },
      error: err => {
        if (err.status === 401) {
          alert('אתה לא מחובר עדיין. נא התחבר למערכת כדי לבצע הזמנה.');
          this.router.navigate(['/login']); // ← ניתוב לדף התחברות
        } else {
          console.error('שגיאה ביצירת ההזמנה:', err);
          alert('אירעה שגיאה ביצירת ההזמנה');
        }
      }
    });
  }
  
}