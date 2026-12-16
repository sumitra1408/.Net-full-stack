export class Product {
    productId;
    productName;
    price;
    constructor(productId, productName, price) {
        this.productId = productId;
        this.productName = productName;
        this.price = price;
    }
    // Getter methods
    getProductId() {
        return this.productId;
    }
    getProductName() {
        return this.productName;
    }
    getPrice() {
        return this.price;
    }
    // Setter methods
    setProductName(productName) {
        this.productName = productName;
    }
    setPrice(price) {
        if (price < 0) {
            console.log("Price cannot be negative!");
            return;
        }
        this.price = price;
    }
    displayProduct() {
        console.log("Product ID:", this.productId);
        console.log("Product Name:", this.productName);
        console.log("Price: ₹", this.price);
    }
}
