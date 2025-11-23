import { IonRouterOutlet } from '@ionic/angular/standalone';
import { Component, OnInit, signal } from '@angular/core';

@Component({
  selector: 'app-authentication',
  templateUrl: './authentication.component.html',
  standalone: true,
  styleUrls: ['./authentication.component.scss'],
  imports: [IonRouterOutlet],
})
export class AuthenticationComponent implements OnInit {
  constructor() {}

  ngOnInit() {}
}
