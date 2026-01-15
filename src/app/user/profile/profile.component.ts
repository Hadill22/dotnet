import { Component, OnInit } from '@angular/core';
import { UserService, UserProfile, SubscriptionInfo } from '../../services/user.service';

@Component({
  selector: 'app-profile',
  templateUrl: './profile.component.html',
  styleUrls: ['./profile.component.css']
})
export class ProfileComponent implements OnInit {
  userProfile: UserProfile | null = null;
  subscription: SubscriptionInfo | null = null;
  isLoading = true;

  constructor(private userService: UserService) {}

  ngOnInit(): void {
    this.loadUserData();
  }

  loadUserData(): void {
    // Charger profil
    this.userService.getUserProfile().subscribe({
      next: (profile) => {
        this.userProfile = profile;
      },
      error: (error) => console.error('Profile error:', error)
    });

    // Charger abonnement
    this.userService.getMySubscription().subscribe({
      next: (sub) => {
        this.subscription = sub;
        this.isLoading = false;
      },
      error: (error) => {
        console.error('Subscription error:', error);
        this.isLoading = false;
      }
    });
  }

  getSubscriptionStatus(): string {
    if (!this.subscription) return 'Inconnu';
    return this.subscription.isActive ? 'Actif' : 'Expiré';
  }
}