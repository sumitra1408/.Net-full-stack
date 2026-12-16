
import { Admin } from "./models/Admin.js";
import { Customer } from "./models/Customer.js";
import { Product } from "./models/Product.js";
import { Order } from "./models/Order.js";
import { Storage } from "./generics/Storage.js";

// Create Admin

const admin = new Admin(
    1,
    "Sumitra",
    "admin@gmail.com"
);

console.log("\n========== ADMIN DETAILS ==========");

admin.login();
admin.displayRole();

// Create Products

const product1 = new Product(101, "Laptop", 50000);
const product2 = new Product(102, "Mobile", 20000);
const product3 = new Product(103, "Headphones", 2000);

// Admin adds products

console.log("\n========== PRODUCT MANAGEMENT ==========");

admin.addProduct(product1);
admin.addProduct(product2);
admin.addProduct(product3);

// Update product

admin.updateProduct(102, "Samsung Mobile", 22000);

// Display products

const products = admin.getProducts();

console.log("\n========== AVAILABLE PRODUCTS ==========");

products.forEach(product => {
    product.displayProduct();
});

// Create Customer

const customer = new Customer(
    2,
    "Rahul",
    "rahul@gmail.com"
);

console.log("\n========== CUSTOMER DETAILS ==========");

customer.login();
customer.displayRole();

// Customer views products

customer.viewProducts(products);

// Place orders using method overloading

console.log("\n========== CUSTOMER ORDERS ==========");

customer.placeOrder("Laptop");

customer.placeOrder("Samsung Mobile", 2);

customer.placeOrder("Headphones", 3, "SAVE10");

// Delete product

console.log("\n========== DELETE PRODUCT ==========");

admin.deleteProduct(103);

// Generic Storage

console.log("\n========== GENERIC STORAGE ==========");

const productStorage = new Storage<Product>();
const customerStorage = new Storage<Customer>();
const orderStorage = new Storage<Order>();

// Store Products

productStorage.addItem(product1);
productStorage.addItem(product2);

// Store Customer

customerStorage.addItem(customer);

// Store Orders

customer.getOrders().forEach(order => {
    orderStorage.addItem(order);
});

// Display stored data

console.log("\nStored Products:");
productStorage.getAllItems().forEach(product => {
    product.displayProduct();
});

console.log("\nStored Customers:");
customerStorage.getAllItems().forEach(c => {
    console.log(c.name);
});

console.log("\nStored Orders:");
orderStorage.getAllItems().forEach(order => {
    console.log(order);
});

console.log("\n========== APPLICATION COMPLETED ==========");
