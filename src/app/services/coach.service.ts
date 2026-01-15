import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { AuthService } from './auth.service';

export interface Client {
  id: number;
  firstName: string;
  lastName: string;
  email: string;
  phoneNumber: string;
  dateOfBirth: string;
  gender: string;
  height: number;
  weight: number;
  fitnessGoals: string;
  workoutPlans: number;
  mealPlans: number;
  lastWorkoutPlan: string;
  lastMealPlan: string;
}

export interface WorkoutPlan {
  id: number;
  title: string;
  description: string;
  difficulty: string;
  durationWeeks: number;
  createdAt: string;
  client: {
    id: number;
    name: string;
    email: string;
  };
}

export interface MealPlan {
  id: number;
  title: string;
  description: string;
  caloriesPerDay: number;
  createdAt: string;
  client: {
    id: number;
    name: string;
    email: string;
  };
}

export interface CoachStats {
  totalClients: number;
  activeWorkoutPlans: number;
  activeMealPlans: number;
  recentActivity: number;
}

export interface ClientInfo {
  id: number;
  firstName: string;
  lastName: string;
  email: string;
  phoneNumber: string;
  dateOfBirth: string;
  gender: string;
  height: number;
  weight: number;
  fitnessGoals: string;
  workoutPlans: number;
  mealPlans: number;
  lastWorkoutPlan: string;
  lastMealPlan: string;
}

export interface CoachProfileResponse {
  id: number;
  userId: number;
  specialization: string;
  yearsOfExperience: number;
  bio: string;
  hourlyRate: number;
  certifications: string;
  isAvailable: boolean;
  user: {
    firstName: string;
    lastName: string;
    email: string;
    phoneNumber: string;
    isApproved: boolean;
  };
}

export interface UpdateCoachProfileDto {
  specialization?: string;
  yearsOfExperience?: number;
  bio?: string;
  hourlyRate?: number;
  certifications?: string;
  isAvailable?: boolean;
}

export interface CreateWorkoutPlanDto {
  userId: number;
  title: string;
  description: string;
  exercises: string;
  schedule: string;
  durationWeeks: number;
  difficulty: string;
}

export interface CreateMealPlanDto {
  userId: number;
  title: string;
  description: string;
  monday: string;
  tuesday: string;
  wednesday: string;
  thursday: string;
  friday: string;
  saturday: string;
  sunday: string;
  caloriesPerDay: number;
  macronutrients: string;
  dietaryRestrictions?: string;
}

@Injectable({
  providedIn: 'root'
})
export class CoachService {
  private apiUrl = 'http://localhost:5242/api';

  constructor(
    private http: HttpClient,
    private authService: AuthService
  ) {}

  // Profil coach
  getCoachProfile(): Observable<CoachProfileResponse> {
    return this.http.get<CoachProfileResponse>(`${this.apiUrl}/coaches/profile`);
  }

  updateCoachProfile(profileData: UpdateCoachProfileDto): Observable<{message: string}> {
    return this.http.put<{message: string}>(`${this.apiUrl}/coaches/profile`, profileData);
  }

  // Clients
  getMyClients(): Observable<ClientInfo[]> {
    return this.http.get<ClientInfo[]>(`${this.apiUrl}/coaches/my-clients`);
  }

  getClientDetails(userId: number): Observable<any> {
    return this.http.get<any>(`${this.apiUrl}/coaches/client/${userId}`);
  }

  // Plans d'entraînement
  getWorkoutPlans(): Observable<WorkoutPlan[]> {
    return this.http.get<WorkoutPlan[]>(`${this.apiUrl}/coaches/workout-plans`);
  }

  createWorkoutPlan(planData: CreateWorkoutPlanDto): Observable<{message: string, planId: number}> {
    return this.http.post<{message: string, planId: number}>(`${this.apiUrl}/coaches/workout-plan`, planData);
  }

  updateWorkoutPlan(planId: number, planData: any): Observable<{message: string}> {
    return this.http.put<{message: string}>(`${this.apiUrl}/coaches/workout-plan/${planId}`, planData);
  }

  deleteWorkoutPlan(planId: number): Observable<{message: string}> {
    return this.http.delete<{message: string}>(`${this.apiUrl}/coaches/workout-plan/${planId}`);
  }

  // Plans nutritionnels
  getMealPlans(): Observable<MealPlan[]> {
    return this.http.get<MealPlan[]>(`${this.apiUrl}/coaches/meal-plans`);
  }

  createMealPlan(planData: CreateMealPlanDto): Observable<{message: string, planId: number}> {
    return this.http.post<{message: string, planId: number}>(`${this.apiUrl}/coaches/meal-plan`, planData);
  }

  // Statistiques
  getCoachStats(): Observable<CoachStats> {
    return this.http.get<CoachStats>(`${this.apiUrl}/coaches/stats`);
  }

  // Coachs disponibles (public - pas besoin d'authentification)
  getAvailableCoaches(): Observable<any[]> {
    return this.http.get<any[]>(`${this.apiUrl}/coaches/available`);
  }

  // Méthode utilitaire pour vérifier si l'utilisateur est un coach
  isCoach(): boolean {
    return this.authService.isCoach();
  }
}