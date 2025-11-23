import { CommonModule } from '@angular/common';
import { Component, Input, OnInit } from '@angular/core';
import { DeviceService } from 'src/app/services/device.service';
import { IDevice } from 'src/app/shared/models/device';

@Component({
  selector: 'app-device',
  templateUrl: './device.component.html',
  styleUrls: ['./device.component.scss'],
  standalone: true,
  imports: [CommonModule],
})
export class DeviceComponent implements OnInit {
  @Input() device!: IDevice;

  constructor(private readonly _deviceService: DeviceService) {}

  ngOnInit() {}

  imgByState(): string {
    return this.device.state ? 'assets/on.png' : 'assets/off.png';
  }

  changeState(): void {
    this.device = {
      ...this.device,
      state: !this.device.state,
    };
    this._deviceService.update(this.device);
  }
}
