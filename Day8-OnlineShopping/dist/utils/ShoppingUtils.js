export var ShoppingUtils;
(function (ShoppingUtils) {
    function calculateDiscount(amount, discountPercentage) {
        return amount * discountPercentage / 100;
    }
    ShoppingUtils.calculateDiscount = calculateDiscount;
    function calculateTotal(price, quantity, discountPercentage = 0) {
        const subtotal = price * quantity;
        const discount = calculateDiscount(subtotal, discountPercentage);
        return subtotal - discount;
    }
    ShoppingUtils.calculateTotal = calculateTotal;
    function generateOrderId() {
        return "ORD" + Date.now();
    }
    ShoppingUtils.generateOrderId = generateOrderId;
})(ShoppingUtils || (ShoppingUtils = {}));
