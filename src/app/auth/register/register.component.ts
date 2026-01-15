import { Component } from '@angular/core';
import { Router } from '@angular/router'; // IMPORTANT : Ajouter Router
import { AuthService } from '../../services/auth.service';

@Component({
  selector: 'app-register',
  templateUrl: './register.component.html'
})
export class RegisterComponent {
  firstName: string = '';
  lastName: string = '';
  email: string = '';
  password: string = '';
  confirmPassword: string = '';
  accountType: string = 'student';
  acceptTerms: boolean = false;
  isLoading: boolean = false; // Ajouter
  errorMessage: string = ''; // Ajouter

  // AJOUTER Router dans le constructor
  constructor(
    private authService: AuthService,
    private router: Router
  ) {}

  register() {
    // Reset des erreurs
    this.errorMessage = '';
    
    // Validations
    if (!this.firstName || !this.lastName || !this.email || !this.password || !this.confirmPassword) {
      this.errorMessage = 'Tous les champs sont obligatoires';
      return;
    }
    
    if (this.password !== this.confirmPassword) {
      this.errorMessage = 'Les mots de passe ne correspondent pas';
      return;
    }
    
    if (!this.acceptTerms) {
      this.errorMessage = 'Vous devez accepter les conditions';
      return;
    }

    this.isLoading = true;

    const registerData = {
      firstName: this.firstName,
      lastName: this.lastName,
      email: this.email,
      password: this.password,
      accountType: this.accountType
    };

    this.authService.register(registerData).subscribe({
      next: (response: any) => {
        console.log('Inscription réussie:', response);
        this.isLoading = false;
        
        // Redirection vers login
        alert('Compte créé avec succès ! Vous pouvez maintenant vous connecter.');
        this.router.navigate(['/auth/login']);
      },
      error: (error: any) => {
        console.error('Erreur d\'inscription:', error);
        this.isLoading = false;
        
        if (error.status === 400) {
          this.errorMessage = error.error?.message || 'Données invalides';
        } else if (error.status === 409) {
          this.errorMessage = 'Cet email est déjà utilisé';
        } else if (error.status === 0) {
          this.errorMessage = 'Impossible de contacter le serveur. Vérifiez que l\'API est démarrée.';
        } else {
          this.errorMessage = 'Une erreur est survenue. Veuillez réessayer.';
        }
      }
    });
  }
}