import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { AuthService } from 'src/app/services/auth.service';
import { IonButton } from '@ionic/angular/standalone';
import { Router } from '@angular/router';
import { DevicesComponent } from './devices/devices.component';

@Component({
  selector: 'app-home',
  templateUrl: './home.component.html',
  styleUrls: ['./home.component.scss'],
  standalone: true,
  imports: [IonButton, CommonModule, DevicesComponent],
})
export class HomeComponent implements OnInit {
  constructor(
    private readonly _authService: AuthService,
    private readonly _router: Router
  ) {}

  ngOnInit() {}

  logOut(): void {
    this._authService.logOut();
    location.reload();
  }
}
