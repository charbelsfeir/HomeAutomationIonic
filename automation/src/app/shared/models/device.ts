export interface IDevice {
  id: number;
  name: string;
  state: boolean;
  amps: number;
  alarm?: any;
  timer?: any;
}

export type Devices = IDevice[];
