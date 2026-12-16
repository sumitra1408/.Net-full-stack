import { User } from "./User.js";
import { ShoppingUtils } from "../utils/ShoppingUtils.js";
export class Customer extends User {
    availableProducts = [];
    orders = [];
    constructor(userId, name, email) {
        super(userId, name, email);
    }
    displayRole() {
        console.log(this.name + " is a Customer.");
    }
    viewProducts(products) {
        this.availableProducts = [...products];
        console.log("\nAvailable Products:");
        this.availableProducts.forEach(product => {
            product.displayProduct();
        });
    }
    // Method implementation
    placeOrder(productName, quantity = 1, couponCode) {
        const product = this.availableProducts.find(p => p.getProductName().toLowerCase() ===
            productName.toLowerCase());
        if (!product) {
            console.log("Product not found!");
            return undefined;
        }
        if (!Number.isInteger(quantity) || quantity <= 0) {
            console.log("Quantity must be a positive integer!");
            return undefined;
        }
        let discountPercentage = 0;
        if (couponCode === "SAVE10") {
            discountPercentage = 10;
        }
        const totalAmount = ShoppingUtils.calculateTotal(product.getPrice(), quantity, discountPercentage);
        const order = {
            orderId: ShoppingUtils.generateOrderId(),
            customerId: this.getUserId(),
            productName: productName,
            quantity: quantity,
            totalAmount: totalAmount
        };
        this.orders.push(order);
        console.log("\nOrder placed successfully!");
        console.log("Order ID:", order.orderId);
        console.log("Product:", order.productName);
        console.log("Quantity:", order.quantity);
        console.log("Discount:", discountPercentage + "%");
        console.log("Total Amount: ₹", order.totalAmount);
        return order;
    }
    getOrders() {
        return [...this.orders];
    }
}
