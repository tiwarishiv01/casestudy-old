import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../environments/environment';
import { Observable } from 'rxjs';

export interface Guest {
  id: number;
  name: string;
  email: string;
  phone: string;
  address: string;
  gender: string;
}

@Injectable({ providedIn: 'root' })
export class GuestService {
  private apiUrl = `${environment.apiUrl}/guest`;

  constructor(private http: HttpClient) {}

  getAll(): Observable<Guest[]> {
    return this.http.get<Guest[]>(this.apiUrl);
  }

  getByName(name: string): Observable<Guest> {
    return this.http.get<Guest>(`${this.apiUrl}/${name}`);
  }

  add(guest: Partial<Guest>): Observable<Guest> {
    return this.http.post<Guest>(this.apiUrl, guest);
  }

  update(id: number, guest: Partial<Guest>): Observable<Guest> {
    return this.http.put<Guest>(`${this.apiUrl}/${id}`, guest);
  }

  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${id}`);
  }
}
