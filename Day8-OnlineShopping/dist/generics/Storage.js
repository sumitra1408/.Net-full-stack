export class Storage {
    items = [];
    addItem(item) {
        this.items.push(item);
        console.log("Item added successfully!");
    }
    getItem(index) {
        if (index < 0 || index >= this.items.length) {
            throw new Error("Invalid item index!");
        }
        return this.items[index];
    }
    getAllItems() {
        return [...this.items];
    }
}
