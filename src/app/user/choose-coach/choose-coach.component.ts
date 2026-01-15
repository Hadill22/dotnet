import { Component, OnInit } from '@angular/core';
import { UserService, AvailableCoach } from '../../services/user.service';

@Component({
  selector: 'app-choose-coach',
  templateUrl: './choose-coach.component.html',
  styleUrls: ['./choose-coach.component.css']
})
export class ChooseCoachComponent implements OnInit {
  coaches: AvailableCoach[] = [];
  selectedCoachId: number | null = null;
  isLoading = true;

  constructor(private userService: UserService) {}

  ngOnInit(): void {
    this.loadAvailableCoaches();
  }

  loadAvailableCoaches(): void {
    this.userService.getAvailableCoaches().subscribe({
      next: (coaches) => {
        this.coaches = coaches;
        this.isLoading = false;
      },
      error: (error) => {
        console.error('Erreur:', error);
        this.isLoading = false;
      }
    });
  }

  selectCoach(coachId: number): void {
    this.selectedCoachId = coachId;
  }

  confirmChoice(): void {
    if (this.selectedCoachId) {
      this.userService.chooseCoach(this.selectedCoachId).subscribe({
        next: (response) => {
          alert(response.message);
          // Rediriger vers le profil
        },
        error: (error) => {
          alert('Erreur: ' + error.error?.message);
        }
      });
    }
  }
}