import { Component, OnInit } from '@angular/core';
import { TokenService } from '../services/token.service';

@Component({
  selector: 'app-test-token',
  template: `
    <div class="container mt-5">
      <h2>Test Token Service</h2>
      
      <div class="card mt-3">
        <div class="card-body">
          <h5>État d'authentification :</h5>
          <p>Authentifié : {{ isAuthenticated }}</p>
          <p>Token : {{ token }}</p>
          <p>Token expiré : {{ isTokenExpired }}</p>
          <p>Rôle : {{ userRole }}</p>
          <p>ID Utilisateur : {{ userId }}</p>
          <p>Utilisateur : {{ user | json }}</p>
        </div>
      </div>
      
      <div class="mt-3">
        <button class="btn btn-primary me-2" (click)="testSaveToken()">
          Sauvegarder un token test
        </button>
        <button class="btn btn-danger" (click)="testClearTokens()">
          Supprimer les tokens
        </button>
      </div>
    </div>
  `
})
export class TestTokenComponent implements OnInit {
  isAuthenticated: boolean = false;
  token: string | null = null;
  isTokenExpired: boolean = false;
  userRole: string | null = null;
  userId: number | null = null;
  user: any = null;

  constructor(private tokenService: TokenService) {}

  ngOnInit(): void {
    this.loadTokenInfo();
  }

  loadTokenInfo(): void {
    this.isAuthenticated = this.tokenService.isAuthenticated();
    this.token = this.tokenService.getToken();
    this.isTokenExpired = this.tokenService.isTokenExpired();
    this.userRole = this.tokenService.getUserRole();
    this.userId = this.tokenService.getUserId();
    this.user = this.tokenService.getUser();
  }

  testSaveToken(): void {
    // Simuler un token JWT (ne fonctionnera pas réellement)
    const testToken = 'eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJ1c2VySWQiOjEsInJvbGUiOiJzdHVkZW50IiwiZW1haWwiOiJ0ZXN0QGVtYWlsLmNvbSIsImV4cCI6MTk5OTk5OTk5OX0.fake-token-for-testing';
    
    this.tokenService.saveToken(testToken);
    this.tokenService.saveUser({
      id: 1,
      email: 'test@email.com',
      role: 'student',
      firstName: 'John',
      lastName: 'Doe'
    });
    
    this.loadTokenInfo();
  }

  testClearTokens(): void {
    this.tokenService.logout();
    this.loadTokenInfo();
  }
}