import { User } from "./User.js";
export class Admin extends User {
    products = [];
    constructor(userId, name, email) {
        super(userId, name, email);
    }
    displayRole() {
        console.log(this.name + " is an Admin.");
    }
    addProduct(product) {
        this.products.push(product);
        console.log("Product added successfully!");
    }
    updateProduct(productId, productName, price) {
        const product = this.products.find(p => p.getProductId() === productId);
        if (product) {
            product.setProductName(productName);
            product.setPrice(price);
            console.log("Product updated successfully!");
        }
        else {
            console.log("Product not found!");
        }
    }
    deleteProduct(productId) {
        const index = this.products.findIndex(p => p.getProductId() === productId);
        if (index !== -1) {
            this.products.splice(index, 1);
            console.log("Product deleted successfully!");
        }
        else {
            console.log("Product not found!");
        }
    }
    getProducts() {
        return [...this.products];
    }
}
