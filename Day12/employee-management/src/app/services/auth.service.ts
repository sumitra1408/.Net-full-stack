import { Injectable } from '@angular/core';
import { User } from '../models/user.model';

@Injectable({
  providedIn: 'root'
})
export class AuthService {

  private users: (User & { password: string })[] = [
    {
      email: 'admin@gmail.com',
      password: 'Admin@123',
      role: 'ADMIN',
      name: 'Admin'
    },
    {
      email: 'employee@gmail.com',
      password: 'Employee@123',
      role: 'EMPLOYEE',
      name: 'John Employee'
    }
  ];

  login(email: string, password: string): User | null {

    const foundUser = this.users.find(
      user => user.email === email && user.password === password
    );

    if (!foundUser) {
      return null;
    }

    const loggedUser: User = {
      email: foundUser.email,
      role: foundUser.role,
      name: foundUser.name
    };

    localStorage.setItem('loggedUser', JSON.stringify(loggedUser));

    return loggedUser;
  }

  getCurrentUser(): User | null {
    const storedUser = localStorage.getItem('loggedUser');

    return storedUser
      ? JSON.parse(storedUser) as User
      : null;
  }

  isLoggedIn(): boolean {
    return this.getCurrentUser() !== null;
  }

  logout(): void {
    localStorage.removeItem('loggedUser');
  }
}