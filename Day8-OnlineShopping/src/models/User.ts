
export abstract class User {

    protected userId: number;
    public name: string;
    public email: string;
    private isLoggedIn: boolean = false;

    constructor(userId: number, name: string, email: string) {
        this.userId = userId;
        this.name = name;
        this.email = email;
    }

    abstract displayRole(): void;

    login(): void {
        this.isLoggedIn = true;
        console.log(this.name + " logged in successfully.");
    }

    getUserId(): number {
        return this.userId;
    }

    getLoginStatus(): boolean {
        return this.isLoggedIn;
    }
}
