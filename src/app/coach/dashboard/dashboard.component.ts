// src/app/coach/dashboard/dashboard.component.ts
import { Component, OnInit } from '@angular/core';
import { CoachService, ClientInfo } from '../../services/coach.service';
import { AuthService } from '../../services/auth.service';

@Component({
  selector: 'app-dashboard',
  templateUrl: './dashboard.component.html',
  styleUrls: ['./dashboard.component.css']
})
export class DashboardComponent implements OnInit {
  clients: ClientInfo[] = [];
  isLoading = true;
  showPlanForm = false;
  
  // Variables pour le formulaire de plan
  selectedClientId: number | null = null;
  planType: string = 'workout'; // 'workout' ou 'meal'
  planTitle: string = '';
  planDescription: string = '';

  constructor(
    private coachService: CoachService,
    private authService: AuthService
  ) {}

  ngOnInit(): void {
    this.loadClients();
  }

  loadClients(): void {
    this.coachService.getMyClients().subscribe({
      next: (clients) => {
        this.clients = clients;
        this.isLoading = false;
      },
      error: (error) => {
        console.error('Erreur:', error);
        this.isLoading = false;
      }
    });
  }

  togglePlanForm(clientId?: number): void {
    if (clientId) {
      this.selectedClientId = clientId;
    }
    this.showPlanForm = !this.showPlanForm;
  }

  createPlan(): void {
    if (!this.selectedClientId) {
      alert('Veuillez sélectionner un client');
      return;
    }

    if (this.planType === 'workout') {
      const workoutPlan = {
        userId: this.selectedClientId,
        title: this.planTitle,
        description: this.planDescription,
        exercises: '', // À compléter avec un vrai formulaire
        schedule: '',  // À compléter
        durationWeeks: 4,
        difficulty: 'Intermediate'
      };

      this.coachService.createWorkoutPlan(workoutPlan).subscribe({
        next: (response) => {
          alert(response.message);
          this.resetForm();
          this.loadClients(); // Recharger les données
        },
        error: (error) => {
          alert('Erreur: ' + error.error?.message);
        }
      });
    }
    // Même logique pour meal plan
  }

  resetForm(): void {
    this.selectedClientId = null;
    this.planTitle = '';
    this.planDescription = '';
    this.showPlanForm = false;
  }

  logout(): void {
    this.authService.logout();
    window.location.href = '/login';
  }
}