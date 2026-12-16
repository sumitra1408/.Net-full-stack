
export class Product {

    private productId: number;
    private productName: string;
    private price: number;

    constructor(productId: number, productName: string, price: number) {
        this.productId = productId;
        this.productName = productName;
        this.price = price;
    }

    // Getter methods

    getProductId(): number {
        return this.productId;
    }

    getProductName(): string {
        return this.productName;
    }

    getPrice(): number {
        return this.price;
    }

    // Setter methods

    setProductName(productName: string): void {
        this.productName = productName;
    }

    setPrice(price: number): void {
        if (price < 0) {
            console.log("Price cannot be negative!");
            return;
        }

        this.price = price;
    }

    displayProduct(): void {
        console.log("Product ID:", this.productId);
        console.log("Product Name:", this.productName);
        console.log("Price: ₹", this.price);
    }
}
