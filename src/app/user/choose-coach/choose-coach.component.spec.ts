import { ComponentFixture, TestBed } from '@angular/core/testing';

import { ChooseCoachComponent } from './choose-coach.component';

describe('ChooseCoachComponent', () => {
  let component: ChooseCoachComponent;
  let fixture: ComponentFixture<ChooseCoachComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ ChooseCoachComponent ]
    })
    .compileComponents();

    fixture = TestBed.createComponent(ChooseCoachComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
