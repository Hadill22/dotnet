import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, BehaviorSubject } from 'rxjs';
import { tap } from 'rxjs/operators';
import { TokenService } from './token.service';

export interface LoginRequest {
  email: string;
  password: string;
}

export interface RegisterRequest {
  firstName: string;
  lastName: string;
  email: string;
  password: string;
  accountType: string;
}

export interface User {
  id: number;
  email: string;
  role: string;
  firstName: string;
  lastName: string;
  isApproved: boolean;
}

export interface AuthResponse {
  token: string;
  user: User;
}

@Injectable({
  providedIn: 'root'
})
export class AuthService {
  private apiUrl = 'http://localhost:5242/api/auth';
  private currentUserSubject = new BehaviorSubject<User | null>(null);
  public currentUser$ = this.currentUserSubject.asObservable();

  constructor(
    private http: HttpClient,
    private tokenService: TokenService
  ) {
    // Charger l'utilisateur au démarrage
    this.loadCurrentUser();
  }

  private loadCurrentUser(): void {
    const user = this.tokenService.getUser();
    if (user) {
      this.currentUserSubject.next(user);
    }
  }

  login(credentials: LoginRequest): Observable<AuthResponse> {
    console.log("🌐 Envoi LOGIN à:", this.apiUrl + '/login');
    
    return this.http.post<AuthResponse>(`${this.apiUrl}/login`, credentials).pipe(
      tap((response: AuthResponse) => {
        console.log("✅ Réponse login:", response);
        if (response.token) {
          this.tokenService.saveToken(response.token);
          if (response.user) {
            this.tokenService.saveUser(response.user);
            this.currentUserSubject.next(response.user);
          }
        }
      })
    );
  }

  register(userData: RegisterRequest): Observable<AuthResponse> {
    console.log("🌐 Envoi REGISTER à:", this.apiUrl + '/register');
    
    return this.http.post<AuthResponse>(`${this.apiUrl}/register`, userData).pipe(
      tap((response: AuthResponse) => {
        console.log("✅ Réponse register:", response);
        if (response.token) {
          this.tokenService.saveToken(response.token);
          if (response.user) {
            this.tokenService.saveUser(response.user);
            this.currentUserSubject.next(response.user);
          }
        }
      })
    );
  }

  createAdmin(adminData: any): Observable<AuthResponse> {
    return this.http.post<AuthResponse>(`${this.apiUrl}/create-admin`, adminData);
  }

  logout(): void {
    this.tokenService.logout();
    this.currentUserSubject.next(null);
  }

  isLoggedIn(): boolean {
    return this.tokenService.isAuthenticated();
  }

  getCurrentUser(): User | null {
    return this.currentUserSubject.value;
  }

  getUserRole(): string | null {
    const user = this.getCurrentUser();
    return user ? user.role : null;
  }

  getUserId(): number | null {
    const user = this.getCurrentUser();
    return user ? user.id : null;
  }

  getToken(): string | null {
    return this.tokenService.getToken();
  }

  // AJOUTEZ CES MÉTHODES :
  isAdmin(): boolean {
    const user = this.getCurrentUser();
    return user?.role === 'Admin';
  }

  isCoach(): boolean {
    const user = this.getCurrentUser();
    return user?.role === 'Coach';
  }

  isUser(): boolean {
    const user = this.getCurrentUser();
    return user?.role === 'User';
  }

  // Vérifie si le coach est approuvé
  isCoachApproved(): boolean {
    const user = this.getCurrentUser();
    return user?.role === 'Coach' && user?.isApproved === true;
  }

  // Récupère les informations utilisateur complètes
  getUserInfo(): { id: number, email: string, role: string, isApproved: boolean } | null {
    const user = this.getCurrentUser();
    if (!user) return null;
    
    return {
      id: user.id,
      email: user.email,
      role: user.role,
      isApproved: user.isApproved
    };
  }
}