export class CartItem {
    constructor(
      public productId: number,
      public name: string,
      public price: number,
      public quantity: number = 1,
      public imagePath?: string
    ) {}
  }
  