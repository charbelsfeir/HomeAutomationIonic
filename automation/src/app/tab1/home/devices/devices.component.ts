import { CommonModule } from '@angular/common';
import { Component, OnDestroy, OnInit } from '@angular/core';
import { Devices } from 'src/app/shared/models/device';
import { DeviceComponent } from './device/device.component';
import { DeviceService } from 'src/app/services/device.service';
import { Observable, tap } from 'rxjs';
import { Unsubscribe } from 'firebase/firestore';

@Component({
  selector: 'app-devices',
  templateUrl: './devices.component.html',
  styleUrls: ['./devices.component.scss'],
  standalone: true,
  imports: [CommonModule, DeviceComponent],
})
export class DevicesComponent implements OnInit, OnDestroy {
  private _unsubscribeDevices?: Unsubscribe;
  $devices = new Observable<Devices>();

  constructor(private readonly _deviceService: DeviceService) {}

  ngOnDestroy(): void {
    if (this._unsubscribeDevices) this._unsubscribeDevices();
  }

  ngOnInit() {
    this._unsubscribeDevices = this._deviceService.getDevices();
    this.$devices = this._deviceService.$devices;
  }
}
