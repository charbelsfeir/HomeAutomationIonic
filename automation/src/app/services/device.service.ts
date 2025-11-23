import { Injectable } from '@angular/core';
import { AngularFirestore } from '@angular/fire/compat/firestore';
import { Devices, IDevice } from '../shared/models/device';
import { collectionData, Firestore } from '@angular/fire/firestore';
import { BehaviorSubject, from, map, Observable } from 'rxjs';
import {
  addDoc,
  collection,
  doc,
  getDocs,
  onSnapshot,
  query,
  setDoc,
  Unsubscribe,
  updateDoc,
} from 'firebase/firestore';

@Injectable({
  providedIn: 'root',
})
export class DeviceService {
  $devices = new BehaviorSubject<Devices>([]);

  constructor(private readonly _firestore: Firestore) {}

  initDevices(): void {
    const devices: Devices = [
      {
        id: 1,
        name: 'Water heater M',
        amps: 1,
        state: false,
      },
      {
        id: 2,
        name: 'Water heater E',
        amps: 1,
        state: true,
      },
    ];
    devices.forEach((device) => {
      setDoc(doc(this._firestore, `devices/${device.id}`), device);
      // from(addDoc(collection(this._firestore, `devices/${device.id}`), device));
    });
  }

  getDevices(): Unsubscribe {
    const _query = query(collection(this._firestore, 'devices'));
    return onSnapshot(_query, (snapshot) => {
      const devices: Devices = [];
      snapshot.forEach((doc) => {
        devices.push(<IDevice>doc.data());
      });

      this.$devices.next(devices);
    });
  }

  update(device: IDevice): void {
    const userRef = doc(this._firestore, `devices/${device.id}`);

    updateDoc(userRef, { ...device });
  }
}
