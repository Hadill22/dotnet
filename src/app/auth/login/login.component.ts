import { Component } from '@angular/core';
import { Router } from '@angular/router'; // AJOUTER
import { AuthService } from '../../services/auth.service';

@Component({
  selector: 'app-login',
  templateUrl: './login.component.html'
})
export class LoginComponent {
  email: string = '';
  password: string = '';
  isLoading: boolean = false; // AJOUTER
  errorMessage: string = ''; // AJOUTER

  // AJOUTER Router dans le constructor
  constructor(
    private authService: AuthService,
    private router: Router
  ) {}

  login() {
    // Reset des messages d'erreur
    this.errorMessage = '';
    
    // Validation basique
    if (!this.email || !this.password) {
      this.errorMessage = 'Veuillez remplir tous les champs';
      return;
    }

    this.isLoading = true;

    const loginData = {
      email: this.email,
      password: this.password
    };

    this.authService.login(loginData).subscribe({
      next: (response: any) => {
        console.log('Login réussi:', response);
        this.isLoading = false;
        
        // Redirection selon le rôle
        const role = this.authService.getUserRole();
        if (role === 'coach') {
          this.router.navigate(['/coach/dashboard']);
        } else if (role === 'student') {
          this.router.navigate(['/user/dashboard']);
        } else {
          this.router.navigate(['/dashboard']);
        }
      },
      error: (error: any) => {
        console.error('Erreur de login:', error);
        this.isLoading = false;
        
        // Messages d'erreur personnalisés
        if (error.status === 401) {
          this.errorMessage = 'Email ou mot de passe incorrect';
        } else if (error.status === 0) {
          this.errorMessage = 'Impossible de contacter le serveur. Vérifiez votre connexion.';
        } else {
          this.errorMessage = 'Une erreur est survenue. Veuillez réessayer.';
        }
      }
    });
  }
}