export class Order {
    constructor(
        public id: number,
        public userId: number,
        public totalAmount: number,
        public orderDate?: Date
    ) { }
}