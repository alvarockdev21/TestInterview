import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Bicycle } from './bicycle.model';

@Injectable({ providedIn: 'root' })
export class BicycleService {

 private apiUrl = 'https://localhost:7191/api/Bicycles/getBicycles';

  constructor(private http: HttpClient) {}

  getData(): Observable<Bicycle[]> {
    return this.http.get<Bicycle[]>(this.apiUrl);
  }
}
