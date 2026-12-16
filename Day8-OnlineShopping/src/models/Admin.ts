
import { User } from "./User.js";
import { Product } from "./Product.js";
import { ProductOperations } from "../interfaces/ProductOperations.js";

export class Admin extends User implements ProductOperations {

    private products: Product[] = [];

    constructor(userId: number, name: string, email: string) {
        super(userId, name, email);
    }

    displayRole(): void {
        console.log(this.name + " is an Admin.");
    }

    addProduct(product: Product): void {
        this.products.push(product);
        console.log("Product added successfully!");
    }

    updateProduct(
        productId: number,
        productName: string,
        price: number
    ): void {

        const product = this.products.find(
            p => p.getProductId() === productId
        );

        if (product) {
            product.setProductName(productName);
            product.setPrice(price);
            console.log("Product updated successfully!");
        } else {
            console.log("Product not found!");
        }
    }

    deleteProduct(productId: number): void {

        const index = this.products.findIndex(
            p => p.getProductId() === productId
        );

        if (index !== -1) {
            this.products.splice(index, 1);
            console.log("Product deleted successfully!");
        } else {
            console.log("Product not found!");
        }
    }

    getProducts(): Product[] {
        return [...this.products];
    }
}
