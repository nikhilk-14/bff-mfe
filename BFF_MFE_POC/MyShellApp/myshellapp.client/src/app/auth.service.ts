import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import {  map, Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class AuthService {
  private userSession$: Observable<Session> | null = null;
  public userSession: Session = null;
  private httpClient: HttpClient;

  constructor(http: HttpClient) {
    this.httpClient = http;
  }

  public getSession(ignoreCache: boolean = false) {
    this.userSession$ = this.httpClient.get<Session>('bff/user');
    return this.userSession$;
  }

  public getLogoutUrl() {
    return this.getSession().pipe(
      map(s => s?.find(c => c.type === 'bff:logout_url')?.value)
    );
  }
}

export interface Claim {
  type: string;
  value: string;
}
export type Session = Claim[] | null;
