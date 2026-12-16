export class User {
    userId;
    name;
    email;
    isLoggedIn = false;
    constructor(userId, name, email) {
        this.userId = userId;
        this.name = name;
        this.email = email;
    }
    login() {
        this.isLoggedIn = true;
        console.log(this.name + " logged in successfully.");
    }
    getUserId() {
        return this.userId;
    }
    getLoginStatus() {
        return this.isLoggedIn;
    }
}
