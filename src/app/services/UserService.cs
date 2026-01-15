// src/app/services/auth.service.ts - AJOUTEZ CES MÉTHODES

@Injectable({
  providedIn: 'root'
})
export class AuthService {
  private apiUrl = 'http://localhost:5242/api';
  private currentUserSubject = new BehaviorSubject<User | null>(null);
  currentUser$ = this.currentUserSubject.asObservable();

  // ... (le reste de votre code existant) ...

  // AJOUTEZ CES MÉTHODES :
  isLoggedIn(): boolean {
    return !!this.getToken();
  }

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

  getCurrentUser(): User | null {
    return this.currentUserSubject.value;
  }

  getToken(): string | null {
    return localStorage.getItem('token');
  }
}